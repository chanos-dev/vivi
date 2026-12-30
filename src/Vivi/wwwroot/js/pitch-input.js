// 마이크 입력: 마이크 소리를 AudioWorklet(음 높이 검출)에 넣고, 결과(Hz)만 추려서 .NET으로 넘긴다.
// 튜너와 롱톤 판정이 함께 쓴다. 한 번에 한 화면만 듣는다.

const sendEveryMs = 80;     // .NET으로 보내는 간격. 화면을 초당 12번쯤 다시 그린다.
const medianOf = 3;         // 튀는 값을 거르려고 최근 값의 중앙값을 쓴다.
const dropAfterMisses = 4;  // 이만큼 연달아 못 찾으면 소리가 끊긴 것으로 본다(짧은 끊김은 넘긴다).

let stream = null;
let context = null;
let nodes = [];
let dotnet = null;
let onPoint = null;
let recent = [];
let misses = 0;
let lastSent = 0;

const resumeWaitMs = 1500;  // 사용자 입력 없이 켤 때 브라우저가 소리 처리를 막으면 이만큼만 기다린다.

/**
 * 마이크 권한이 이미 허용돼 있는지. 허용돼 있으면 묻는 창 없이 바로 켤 수 있다.
 * 권한 상태를 알려 주지 않는 브라우저는 false(시작 버튼을 누르게 한다).
 */
export async function isMicGranted() {
    try {
        return (await navigator.permissions.query({ name: 'microphone' })).state === 'granted';
    } catch {
        return false;
    }
}

/**
 * 마이크를 켜고 듣기 시작한다. 'ok' 또는 실패 이유('insecure' | 'unsupported' | 'denied' | 'unavailable' | 'blocked').
 * 'blocked': 사용자 입력 없이 켜려다 브라우저가 막았다. 버튼을 눌러 다시 부르면 된다.
 * dotnetRef의 OnPitch(hz | null)를 80ms마다 부른다. pointHandler(hz, now)는 검출값마다(초당 약 47번) 부른다.
 */
export async function startPitchInput(dotnetRef, pointHandler) {
    stopPitchInput();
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
        stopPitchInput();
        return error?.name === 'NotAllowedError' || error?.name === 'SecurityError' ? 'denied' : 'unavailable';
    }

    try {
        context = new (window.AudioContext || window.webkitAudioContext)();
        await context.audioWorklet.addModule(new URL('audio/pitch-detector.worklet.js', document.baseURI));
        if (context.state !== 'running') {
            // 사용자 입력 없이 부르면 resume()이 끝나지 않는 브라우저가 있다. 오래 기다리지 않는다.
            await Promise.race([context.resume(), new Promise(resolve => setTimeout(resolve, resumeWaitMs))]);
            if (context.state !== 'running') {
                stopPitchInput();
                return 'blocked';
            }
        }

        const source = context.createMediaStreamSource(stream);
        const detector = new AudioWorkletNode(context, 'pitch-detector', { numberOfOutputs: 1 });
        // 출력까지 이어져야 브라우저가 계속 처리한다. 음량 0으로 이어 마이크 소리가 스피커로 나가지 않게 한다.
        const mute = context.createGain();
        mute.gain.value = 0;
        source.connect(detector).connect(mute).connect(context.destination);
        nodes = [source, detector, mute];

        dotnet = dotnetRef;
        onPoint = pointHandler ?? null;
        detector.port.onmessage = event => onDetected(event.data.hz);
    } catch {
        stopPitchInput();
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
        onPoint?.(median(recent), now);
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

export function stopPitchInput() {
    dotnet = null;
    onPoint = null;
    recent = [];
    misses = 0;
    for (const node of nodes) node.disconnect();
    nodes = [];
    stream?.getTracks().forEach(track => track.stop());
    stream = null;
    context?.close();
    context = null;
    // 메트로놈이 울리는 중이면 무음 스위치를 따르지 않게 'playback'으로 돌린다.
    if (navigator.audioSession) navigator.audioSession.type = globalThis.viviMetronome?.running ? 'playback' : 'auto';
}
