// 튜너: 마이크 소리를 AudioWorklet(음 높이 검출)에 넣고, 결과(Hz)만 추려서 .NET으로 넘긴다.
import { playTone, disposeSound } from '../js/tone.js';

const sendEveryMs = 80;     // .NET으로 보내는 간격. 화면을 초당 12번쯤 다시 그린다.
const medianOf = 3;         // 튀는 값을 거르려고 최근 값의 중앙값을 쓴다.
const dropAfterMisses = 4;  // 이만큼 연달아 못 찾으면 소리가 끊긴 것으로 본다(짧은 끊김은 넘긴다).

let stream = null;
let context = null;
let nodes = [];
let dotnet = null;
let recent = [];
let misses = 0;
let lastSent = 0;

// 흐름 그래프. 검출한 값을 모두(초당 약 47개) 모아 두고 화면 주사율에 맞춰 그린다.
// .NET을 거치면 초당 12번만 그려져 뚝뚝 끊겨 보인다.
const smoothing = 0.35;     // 검출값을 이만큼씩만 따라가 잔떨림을 줄인다(약 50ms).
const gapMs = 200;          // 이보다 오래 소리가 없었으면 선을 끊는다.
let trace = null;           // { line, dot, seconds, range, height, padding, frame }
let points = [];            // { at, cents, note, first }
let a4Hz = 440;
let fixedHz = null;

export { playTone };

/** 마이크를 켜고 듣기 시작한다. 'ok' 또는 실패 이유('insecure' | 'unsupported' | 'denied' | 'unavailable'). */
export async function start(dotnetRef) {
    stop();
    if (!window.isSecureContext) return 'insecure';
    if (!navigator.mediaDevices?.getUserMedia || !window.AudioWorkletNode) return 'unsupported';

    try {
        // iOS: 마이크를 쓰면서 기준음도 낼 수 있게 한다.
        if (navigator.audioSession) navigator.audioSession.type = 'play-and-record';
        // 통화용 보정(울림 제거, 잡음 억제, 자동 음량)은 악기 소리를 바꾸므로 끈다.
        stream = await navigator.mediaDevices.getUserMedia({
            audio: { echoCancellation: false, noiseSuppression: false, autoGainControl: false },
        });
    } catch (error) {
        stop();
        return error?.name === 'NotAllowedError' || error?.name === 'SecurityError' ? 'denied' : 'unavailable';
    }

    try {
        context = new (window.AudioContext || window.webkitAudioContext)();
        await context.audioWorklet.addModule(new URL('audio/pitch-detector.worklet.js', document.baseURI));
        if (context.state === 'suspended') await context.resume();

        const source = context.createMediaStreamSource(stream);
        const detector = new AudioWorkletNode(context, 'pitch-detector', { numberOfOutputs: 1 });
        // 출력까지 이어져야 브라우저가 계속 처리한다. 음량 0으로 이어 마이크 소리가 스피커로 나가지 않게 한다.
        const mute = context.createGain();
        mute.gain.value = 0;
        source.connect(detector).connect(mute).connect(context.destination);
        nodes = [source, detector, mute];

        dotnet = dotnetRef;
        detector.port.onmessage = event => onDetected(event.data.hz);
    } catch {
        stop();
        return 'unsupported';
    }

    return 'ok';
}

function onDetected(hz) {
    const now = performance.now();
    if (hz) {
        misses = 0;
        recent.push(hz);
        if (recent.length > medianOf) recent.shift();
        addPoint(median(recent), now);
    } else if (++misses >= dropAfterMisses) {
        recent = [];
    }

    if (now - lastSent < sendEveryMs || !dotnet) return;
    lastSent = now;

    dotnet.invokeMethodAsync('OnPitch', recent.length ? median(recent) : null).catch(() => { });
}

function median(values) {
    const sorted = [...values].sort((a, b) => a - b);
    return sorted[Math.floor(sorted.length / 2)];
}

/** 그래프가 편차를 잴 기준을 정한다. fixedTargetHz가 없으면 가장 가까운 음이 기준이다(자동). */
export function setTarget(concertA4Hz, fixedTargetHz) {
    a4Hz = concertA4Hz;
    fixedHz = fixedTargetHz ?? null;
    points = [];
}

/** 그래프 요소를 받아 그리기 시작한다. svg 안의 .trace-line 경로와 끝점(dot)을 움직인다. */
export function attachTrace(svg, dot, options) {
    detachTrace();
    trace = { line: svg.querySelector('.trace-line'), dot, ...options, frame: 0 };
    trace.frame = requestAnimationFrame(drawTrace);
}

function detachTrace() {
    if (trace) cancelAnimationFrame(trace.frame);
    trace = null;
    points = [];
}

// 그래프용 편차(센트). 판정은 .NET의 TunerReading이 하고, 여기서는 그리는 데만 쓴다.
function addPoint(hz, now) {
    let cents;
    let note = 0;
    if (fixedHz) {
        cents = 1200 * Math.log2(hz / fixedHz);
    } else {
        const semitones = 12 * Math.log2(hz / a4Hz);
        note = Math.round(semitones);
        cents = (semitones - note) * 100;
    }

    // 소리가 끊겼거나 목표 음이 바뀌면 새 선으로 시작한다(다른 음에 대한 편차와 잇지 않는다).
    const last = points[points.length - 1];
    const first = !last || now - last.at > gapMs || last.note !== note;
    if (!first) cents = last.cents + (cents - last.cents) * smoothing;
    points.push({ at: now, cents, note, first });
}

function drawTrace(now) {
    if (!trace) return;
    trace.frame = requestAnimationFrame(drawTrace);

    const { line, dot, seconds, range, height, padding } = trace;
    const span = seconds * 1000;
    while (points.length && points[0].at < now - span - gapMs) points.shift();

    const x = at => 100 - ((now - at) / span) * 100;
    const y = cents => height / 2 - (Math.max(-range, Math.min(range, cents)) / range) * (height / 2 - padding);
    const f = value => value.toFixed(2);

    // 점 사이의 가운데를 지나는 곡선으로 이어 꺾인 자리를 둥글게 한다.
    let d = '';
    for (let i = 0; i < points.length; i++) {
        const p = points[i];
        const next = points[i + 1];
        const px = x(p.at);
        const py = y(p.cents);
        // 왼쪽으로 밀려 나간 선은 남은 첫 점에서 다시 시작한다.
        if (p.first || i === 0) d += `M${f(px)} ${f(py)}`;
        if (next && !next.first) {
            d += `Q${f(px)} ${f(py)} ${f((px + x(next.at)) / 2)} ${f((py + y(next.cents)) / 2)}`;
        } else {
            d += `L${f(px)} ${f(py)}`;
        }
    }

    // 지금도 소리가 나고 있으면 오른쪽 끝까지 잇고 끝점을 보여 준다.
    const last = points[points.length - 1];
    const live = !!last && now - last.at < gapMs;
    if (live) {
        d += `L100 ${f(y(last.cents))}`;
        dot.style.top = `${f((y(last.cents) / height) * 100)}%`;
    }
    dot.hidden = !live;
    line.setAttribute('d', d);
}

export function stop() {
    detachTrace();
    dotnet = null;
    recent = [];
    misses = 0;
    for (const node of nodes) node.disconnect();
    nodes = [];
    stream?.getTracks().forEach(track => track.stop());
    stream = null;
    context?.close();
    context = null;
    if (navigator.audioSession) navigator.audioSession.type = 'auto';
}

export function dispose() {
    stop();
    disposeSound();
}
