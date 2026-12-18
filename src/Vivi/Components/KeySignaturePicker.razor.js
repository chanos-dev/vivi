// 조표 선택 창(<dialog>)을 열고 닫는다. 넓은 화면에서는 버튼 바로 아래에 놓이도록 위치를 CSS 변수로 넘긴다.
const gap = 8;

export function init(dialog) {
    // 창 바깥(배경)을 누르면 닫는다. 내용은 .sheet가 덮고 있어 dialog 자체가 눌리면 배경이다.
    dialog.addEventListener('click', event => {
        if (event.target === dialog) dialog.close();
    });
}

export function open(dialog, button) {
    if (dialog.open) return;
    const rect = button.getBoundingClientRect();
    dialog.style.setProperty('--anchor-top', `${rect.bottom + gap}px`);
    dialog.style.setProperty('--anchor-right', `${Math.max(gap, window.innerWidth - rect.right)}px`);
    dialog.showModal();
}

export function close(dialog) {
    if (dialog.open) dialog.close();
}
