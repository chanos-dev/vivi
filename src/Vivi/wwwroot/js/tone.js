// 합성음: 지판 지도의 자리 소리, 튜너의 기준음, 음감 훈련의 문제 음이 함께 쓴다.
// 배음을 섞은 주기 파형 하나를 짧게 울린다. 사인파만 쓰면 낮은 음(G현)이 작은 스피커에서 잘 들리지 않는다.
const partials = [0, 1, 0.6, 0.4, 0.28, 0.2, 0.14, 0.1, 0.07];
const toneSeconds = 1.5;
const peak = 0.2;
const gestures = ['pointerup', 'touchend', 'click', 'keydown'];

let context = null;
let wave = null;
let current = null;
let soundEnabled = false;

function ensureContext() {
    if (!context) {
        // iOS에서 Web Audio는 기본적으로 벨소리(무음 스위치)를 따른다. 'playback'으로 바꾸면 음악 앱처럼 무음 모드에서도 소리가 난다.
        // 지원하지 않는 브라우저에는 navigator.audioSession이 없다.
        // 튜너가 마이크를 쓰는 중('play-and-record')이면 바꾸지 않는다. 바꾸면 마이크 입력이 끊긴다.
        if (navigator.audioSession && navigator.audioSession.type !== 'play-and-record') navigator.audioSession.type = 'playback';
        context = new (window.AudioContext || window.webkitAudioContext)();
        wave = context.createPeriodicWave(new Float32Array(partials.length), new Float32Array(partials));
    }
    if (context.state === 'suspended') context.resume();
    return context;
}

// 브라우저는 사용자 입력 안에서만 소리를 시작하게 한다. 소리가 켜져 있으면 입력이 올 때 미리 깨워 둔다.
function unlock() {
    if (soundEnabled || context) ensureContext();
}

function silence() {
    if (!current || !context) return;
    const now = context.currentTime;
    current.gain.gain.cancelScheduledValues(now);
    current.gain.gain.setTargetAtTime(0, now, 0.015);
    current.oscillator.stop(now + 0.12);
    current = null;
}

export function initSound(enabled) {
    soundEnabled = enabled;
    for (const type of gestures) {
        document.addEventListener(type, unlock, { capture: true, passive: true });
    }
}

export function setSoundEnabled(enabled) {
    soundEnabled = enabled;
    if (!enabled) silence();
}

export function playTone(hz) {
    const ctx = ensureContext();
    silence();

    const now = ctx.currentTime;
    const oscillator = ctx.createOscillator();
    const gain = ctx.createGain();
    oscillator.setPeriodicWave(wave);
    oscillator.frequency.value = hz;
    gain.gain.setValueAtTime(0, now);
    gain.gain.linearRampToValueAtTime(peak, now + 0.03);
    gain.gain.setTargetAtTime(0, now + 0.25, toneSeconds / 5);
    oscillator.connect(gain).connect(ctx.destination);
    oscillator.start(now);
    oscillator.stop(now + toneSeconds);

    const playing = { oscillator, gain };
    oscillator.onended = () => {
        gain.disconnect();
        if (current === playing) current = null;
    };
    current = playing;
}

export function disposeSound() {
    for (const type of gestures) {
        document.removeEventListener(type, unlock, { capture: true });
    }
    current = null;
    wave = null;
    context?.close();
    context = null;
}
