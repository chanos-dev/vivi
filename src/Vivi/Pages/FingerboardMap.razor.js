// 고른 자리(.marker.selected)가 화면 밖이거나 아래에 붙은 정보 카드(.detail)에 가려지면 스크롤 영역(.app-main)을 움직여 보이게 한다.
const gap = 12;

export function revealSelected(map) {
    const marker = map.querySelector('.marker.selected');
    const detail = map.querySelector('.detail');
    const scroller = map.closest('.app-main');
    if (!marker || !detail || !scroller) return;

    const markerRect = marker.getBoundingClientRect();
    const detailRect = detail.getBoundingClientRect();
    const scrollerRect = scroller.getBoundingClientRect();

    // 정보 카드가 지판 옆에 있으면(넓은 화면) 가리지 않으므로 화면 아래 끝만 본다.
    const covers = detailRect.left < markerRect.right && detailRect.right > markerRect.left;
    const bottomLimit = covers ? Math.min(detailRect.top, scrollerRect.bottom) : scrollerRect.bottom;

    let top = 0;
    if (markerRect.bottom > bottomLimit - gap) {
        top = markerRect.bottom - bottomLimit + gap;
    } else if (markerRect.top < scrollerRect.top + gap) {
        top = markerRect.top - scrollerRect.top - gap;
    }

    if (top !== 0) {
        const reduce = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
        scroller.scrollBy({ top, behavior: reduce ? 'auto' : 'smooth' });
    }
}

// 자리 소리(합성음)는 튜너의 기준음과 함께 쓰는 공용 모듈에 있다.
export { initSound, setSoundEnabled, playTone, disposeSound } from '../js/tone.js';
