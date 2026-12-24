// 롱톤 판정: 마이크 입력(js/pitch-input.js)을 켜고 끈다. 판정은 .NET(Vivi.Core의 LongToneHold)이 한다.
import { disposeSound } from '../js/tone.js';
import { startPitchInput, stopPitchInput } from '../js/pitch-input.js';

/** 마이크를 켜고 듣기 시작한다. 'ok' 또는 실패 이유('insecure' | 'unsupported' | 'denied' | 'unavailable'). */
export function start(dotnetRef) {
    return startPitchInput(dotnetRef);
}

export function stop() {
    stopPitchInput();
}

export function dispose() {
    stop();
    disposeSound();
}
