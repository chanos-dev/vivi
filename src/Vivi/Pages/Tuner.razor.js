// 튜너: 마이크 입력(js/pitch-input.js)을 켜고, 흐름 그래프를 화면 주사율에 맞춰 그린다.
import { playTone, disposeSound } from '../js/tone.js';
import { startPitchInput, stopPitchInput, isMicGranted } from '../js/pitch-input.js';

// 흐름 그래프. 검출한 값을 모두(초당 약 47개) 모아 두고 화면 주사율에 맞춰 그린다.
// .NET을 거치면 초당 12번만 그려져 뚝뚝 끊겨 보인다.
const smoothing = 0.35;     // 검출값을 이만큼씩만 따라가 잔떨림을 줄인다(약 50ms).
const gapMs = 200;          // 이보다 오래 소리가 없었으면 선을 끊는다.
let trace = null;           // { line, dot, seconds, range, height, padding, a4Hz, frame }
let points = [];            // { at, cents, note, first }

export { playTone, isMicGranted };

/** 마이크를 켜고 듣기 시작한다. 'ok' 또는 실패 이유('insecure' | 'unsupported' | 'denied' | 'unavailable' | 'blocked'). */
export function start(dotnetRef) {
    detachTrace();
    return startPitchInput(dotnetRef, addPoint);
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
    if (!trace) return;
    // 가장 가까운 음에서 벗어난 정도.
    const semitones = 12 * Math.log2(hz / (trace?.a4Hz ?? 440));
    const note = Math.round(semitones);
    let cents = (semitones - note) * 100;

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
    stopPitchInput();
}

export function dispose() {
    stop();
    disposeSound();
}
