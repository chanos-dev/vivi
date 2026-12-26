// 음 높이 검출 AudioWorklet. 마이크 소리를 모아 MPM(McLeod Pitch Method)으로 기본 주파수를 찾고 결과만 보낸다.
// 보내는 값: { hz, clarity } (소리가 없거나 음이 뚜렷하지 않으면 hz는 null).

const WINDOW = 2048;        // 분석 구간(샘플). 48 kHz에서 약 43 ms, G현(196 Hz)의 8주기.
const HOP = 1024;           // 분석 간격(샘플). 48 kHz에서 초당 약 47번.
const MIN_HZ = 120;         // 줄이 풀린 G현까지.
const MAX_HZ = 4200;        // E현 7포지션 위까지.
const PEAK_RATIO = 0.9;     // 가장 큰 봉우리의 이 비율을 넘는 첫 봉우리를 기본 주기로 본다(옥타브 오류 방지).
const MIN_CLARITY = 0.88;   // 이보다 흐린 소리(잡음, 말소리의 자음)는 음으로 보지 않는다.
const KEEP_CLARITY = 0.8;   // 음을 잡고 있는 동안에는 이만큼만 뚜렷해도 놓지 않는다(살짝 그은 소리가 잡혔다 끊겼다 하지 않게).
// 이보다 작은 소리는 무시한다. 마이크의 자동 음량 보정을 끄고 쓰기 때문에 기기마다 들어오는 크기가 크게 다르다
// (아이패드는 아이폰보다 훨씬 작게 들어온다). 잡음은 크기가 아니라 뚜렷함(MIN_CLARITY)으로 거르므로 낮게 둔다.
const MIN_RMS = 0.001;

/**
 * samples(길이 WINDOW)의 기본 주파수를 찾는다. 못 찾으면 hz는 null.
 * tracking: 바로 앞 구간에서 음을 찾았으면 true. 뚜렷함 기준을 KEEP_CLARITY로 낮춘다.
 */
export function detectPitch(samples, sampleRate, nsdf, tracking = false) {
    const n = samples.length;
    let energy = 0;
    for (let i = 0; i < n; i++) energy += samples[i] * samples[i];
    if (Math.sqrt(energy / n) < MIN_RMS) return { hz: null, clarity: 0 };

    const minTau = Math.max(2, Math.floor(sampleRate / MAX_HZ));
    const maxTau = Math.min(n - 2, Math.ceil(sampleRate / MIN_HZ));

    // 정규화 제곱 차 함수(NSDF): 1에 가까울수록 tau만큼 밀었을 때 파형이 잘 겹친다.
    for (let tau = 0; tau <= maxTau; tau++) {
        let acf = 0;
        let m = 0;
        for (let i = 0; i < n - tau; i++) {
            const a = samples[i];
            const b = samples[i + tau];
            acf += a * b;
            m += a * a + b * b;
        }
        nsdf[tau] = m > 0 ? (2 * acf) / m : 0;
    }

    // 양수 구간마다 가장 높은 점(봉우리)을 모은다. 처음의 tau = 0 근처 구간은 건너뛴다.
    let tau = 1;
    while (tau <= maxTau && nsdf[tau] > 0) tau++;
    const peaks = [];
    let best = -1;
    let highest = 0;
    for (; tau < maxTau; tau++) {
        if (nsdf[tau] > 0) {
            if (nsdf[tau] > nsdf[tau - 1] && nsdf[tau] >= nsdf[tau + 1] && (best < 0 || nsdf[tau] > nsdf[best])) best = tau;
        } else if (best >= 0) {
            peaks.push(best);
            highest = Math.max(highest, nsdf[best]);
            best = -1;
        }
    }
    if (best >= 0) {
        peaks.push(best);
        highest = Math.max(highest, nsdf[best]);
    }

    const pick = peaks.find(p => p >= minTau && nsdf[p] >= PEAK_RATIO * highest);
    if (pick === undefined) return { hz: null, clarity: 0 };

    // 봉우리 양옆 세 점으로 포물선을 맞춰 샘플 사이의 정확한 위치를 구한다.
    const a = nsdf[pick - 1];
    const b = nsdf[pick];
    const c = nsdf[pick + 1];
    const denominator = a - 2 * b + c;
    const shift = denominator !== 0 ? (0.5 * (a - c)) / denominator : 0;
    const clarity = b - 0.25 * (a - c) * shift;
    if (clarity < (tracking ? KEEP_CLARITY : MIN_CLARITY)) return { hz: null, clarity };

    return { hz: sampleRate / (pick + shift), clarity };
}

if (typeof AudioWorkletProcessor !== 'undefined') {
    class PitchDetector extends AudioWorkletProcessor {
        constructor() {
            super();
            this.ring = new Float32Array(WINDOW);
            this.frame = new Float32Array(WINDOW);
            this.nsdf = new Float32Array(WINDOW);
            this.writeAt = 0;
            this.sinceLast = 0;
            this.tracking = false;
        }

        process(inputs) {
            const channel = inputs[0]?.[0];
            if (!channel) return true;

            for (let i = 0; i < channel.length; i++) {
                this.ring[this.writeAt] = channel[i];
                this.writeAt = (this.writeAt + 1) % WINDOW;
            }

            this.sinceLast += channel.length;
            if (this.sinceLast >= HOP) {
                this.sinceLast = 0;
                // 링 버퍼를 시간 순서로 편다.
                const tail = WINDOW - this.writeAt;
                this.frame.set(this.ring.subarray(this.writeAt), 0);
                this.frame.set(this.ring.subarray(0, this.writeAt), tail);
                const result = detectPitch(this.frame, sampleRate, this.nsdf, this.tracking);
                this.tracking = result.hz !== null;
                this.port.postMessage(result);
            }

            return true;
        }
    }

    registerProcessor('pitch-detector', PitchDetector);
}
