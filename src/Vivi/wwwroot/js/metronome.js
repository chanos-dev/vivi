// 메트로놈: 박을 Web Audio 시계에 맞춰 미리 예약해 울린다(lookahead 스케줄링).
// setInterval만으로 울리면 화면이 바쁠 때 박이 밀린다. 타이머는 "곧 올 박"을 예약만 하고, 울리는 시각은 오디오 시계가 정한다.
// 화면을 옮겨도 계속 울려야 하므로 상태를 페이지가 아니라 전역에 둔다(모듈을 다른 주소로 다시 받아도 같은 상태를 쓴다).
const state = (globalThis.viviMetronome ??= {
    context: null,
    timer: null,
    running: false,
    armed: false,
    listening: false,
    bpm: 80,
    pattern: [2, 0, 0, 0],
    beat: 0,
    nextTime: 0,
    pending: new Set(),
    display: null,
});

const tickMs = 25;          // 예약할 박이 있는지 확인하는 간격
const aheadSeconds = 0.1;   // 이만큼 앞의 박까지 미리 예약한다
const lateSeconds = 0.2;    // 이보다 늦었으면(화면이 가려져 타이머가 멈췄던 것) 밀린 박을 버리고 다시 맞춘다
const gestures = ['pointerdown', 'pointerup', 'touchend', 'click', 'keydown'];

// 박의 세기(0 보통, 1 중간, 2 강박)마다 소리 높이와 크기. 작은 스피커에서도 들리게 높은 음을 쓴다.
const sounds = [
    { hz: 880, peak: 0.45 },
    { hz: 1320, peak: 0.5 },
    { hz: 1760, peak: 0.6 },
];

function ensureContext() {
    if (!state.context) {
        // iOS에서 Web Audio는 기본적으로 벨소리(무음 스위치)를 따른다. 'playback'이면 무음 모드에서도 소리가 난다.
        // 튜너·롱톤 판정이 마이크를 쓰는 중('play-and-record')이면 바꾸지 않는다. 바꾸면 마이크 입력이 끊긴다.
        if (navigator.audioSession && navigator.audioSession.type !== 'play-and-record') navigator.audioSession.type = 'playback';
        state.context = new (window.AudioContext || window.webkitAudioContext)();
    }
    if (state.context.state !== 'running') state.context.resume();
    return state.context;
}

// 브라우저는 사용자 입력 안에서만 소리를 시작하게 한다. 메트로놈 화면이 열려 있거나 울리는 중이면 입력이 올 때 깨워 둔다.
function unlock() {
    if (state.armed || state.running) ensureContext();
}

function onVisible() {
    if (document.visibilityState === 'visible' && state.running) ensureContext();
}

function listen() {
    if (state.listening) return;
    state.listening = true;
    for (const type of gestures) {
        document.addEventListener(type, unlock, { capture: true, passive: true });
    }
    document.addEventListener('visibilitychange', onVisible);
}

function click(context, time, level) {
    const sound = sounds[level] ?? sounds[0];
    const oscillator = context.createOscillator();
    const gain = context.createGain();
    oscillator.type = 'triangle';
    oscillator.frequency.value = sound.hz;
    gain.gain.setValueAtTime(0, time);
    gain.gain.linearRampToValueAtTime(sound.peak, time + 0.002);
    gain.gain.exponentialRampToValueAtTime(0.001, time + 0.06);
    oscillator.connect(gain).connect(context.destination);
    oscillator.start(time);
    oscillator.stop(time + 0.08);
    oscillator.onended = () => gain.disconnect();
}

// 메트로놈 화면의 박 칸: 울리는 박의 칸에 data-on을 붙인다(-1이면 모두 끈다).
// .NET을 거치면 렌더링만큼 늦어 소리와 어긋나 보이므로 여기서 직접 표시한다. Blazor가 모르는 속성이라 다시 그려도 지워지지 않는다.
function mark(beat) {
    const cells = state.display?.children;
    if (!cells) return;
    for (let i = 0; i < cells.length; i++) cells[i].toggleAttribute('data-on', i === beat);
}

// 박 칸은 소리가 나는 시각에 맞춰 켠다.
function announce(context, time, beat) {
    const id = setTimeout(() => {
        state.pending.delete(id);
        if (state.running) mark(beat);
    }, Math.max(0, (time - context.currentTime) * 1000));
    state.pending.add(id);
}

function schedule() {
    const context = state.context;
    if (!state.running || !context) return;
    if (state.nextTime < context.currentTime - lateSeconds) state.nextTime = context.currentTime + 0.05;

    while (state.nextTime < context.currentTime + aheadSeconds) {
        const beat = state.beat % state.pattern.length;
        click(context, state.nextTime, state.pattern[beat]);
        announce(context, state.nextTime, beat);
        state.nextTime += 60 / state.bpm;
        state.beat = (beat + 1) % state.pattern.length;
    }
}

export function arm() {
    state.armed = true;
    listen();
}

export function disarm() {
    state.armed = false;
}

// 빠르기는 다음 박부터 바뀐다. 박 수가 달라지면 첫 박부터 다시 센다.
export function configure(bpm, pattern) {
    state.bpm = bpm;
    if (pattern.length !== state.pattern.length) state.beat = 0;
    state.pattern = pattern;
}

export function start(bpm, pattern) {
    try {
        listen();
        configure(bpm, pattern);
        const context = ensureContext();
        clearInterval(state.timer);
        state.beat = 0;
        state.nextTime = context.currentTime + 0.08;
        state.running = true;
        state.timer = setInterval(schedule, tickMs);
        schedule();
        return true;
    } catch {
        state.running = false;
        return false;
    }
}

export function stop() {
    state.running = false;
    clearInterval(state.timer);
    state.timer = null;
    for (const id of state.pending) clearTimeout(id);
    state.pending.clear();
    mark(-1);
}

export function isRunning() {
    return state.running;
}

// 메트로놈 화면이 열리면 박 칸을 담은 요소를 넘긴다. 화면을 떠나면 뗀다(소리는 계속 난다).
export function showBeats(container) {
    state.display = container;
}

export function hideBeats() {
    mark(-1);
    state.display = null;
}
