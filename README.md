<div align="center">

<img src="docs/brand/app-icon.svg" width="112" height="112" alt="vivi 앱 아이콘">

# vivi

**한국어** · [English](README.en.md)

**바이올린 연습을 돕는 설치형 웹 앱**

지판의 음 자리 익히기, 오선보 읽기와 운지 퀴즈, 튜너, 롱톤 판정, 메트로놈, 음감 훈련을 한곳에 모았습니다.<br>
연습실에서 휴대폰이나 태블릿에 설치해, 네트워크 없이 씁니다.

[![Build & Deploy](https://github.com/chanos-dev/vivi/actions/workflows/deploy.yml/badge.svg)](https://github.com/chanos-dev/vivi/actions/workflows/deploy.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-512BD4)
![PWA](https://img.shields.io/badge/PWA-설치_가능-2563EB)

[**앱 열기**](https://chanos-dev.github.io/vivi/)

<br>

<img src="docs/screenshots/home.png" width="180" alt="홈 화면">
<img src="docs/screenshots/fingerboard.png" width="180" alt="지판 지도">
<img src="docs/screenshots/note-reading-quiz.png" width="180" alt="음 읽기 퀴즈">
<img src="docs/screenshots/tuner.png" width="180" alt="튜너">
<img src="docs/screenshots/long-tone.png" width="180" alt="롱톤 판정">
<img src="docs/screenshots/metronome.png" width="180" alt="메트로놈">
<img src="docs/screenshots/ear-training.png" width="180" alt="음감 훈련">

</div>

## 어떤 앱인가요

음악을 전혀 모르던 개발자가 취미로 바이올린을 시작하면서, 직접 쓰려고 만든 앱입니다.
전문 연주자를 위한 도구가 아니라, 처음 배우는 사람이 헷갈리는 것을 하나씩 익히기 위한 도구입니다.

바이올린은 지판에 표시가 없어서, 어느 자리가 어떤 음인지 손과 귀로 익혀야 합니다.
vivi는 그 과정을 돕습니다. 자리를 눈으로 보고, 퀴즈로 외우고, 소리를 듣고 맞혀 보고, 튜너로 실제 소리를 확인합니다.

## 기능

### 지판 지도

1~7포지션의 손가락 자리를 지판 위에 보여 줍니다.

- 자리를 누르면 음 이름, 현, 포지션, 손가락 번호, 주파수를 알려 주고 그 음을 들려줍니다.
- 조표를 고르면 그 조에 속한 음만 채워서 보여 줍니다.
- 같은 자리를 다른 이름으로 부르는 경우(F♯과 G♭)도 함께 보여 줍니다.

### 음 읽기 퀴즈

오선보에 그려진 음을 보고 음 이름을 맞힙니다. 악보를 보자마자 음 이름이 떠오르게 하는 연습입니다.

### 운지 퀴즈

오선보의 음을 보고 어느 현, 몇 포지션, 몇 번 손가락으로 짚는지 맞힙니다. 한 음을 짚는 방법이 여럿이면 어느 것이든 정답입니다.

두 퀴즈 모두 이렇게 조절할 수 있습니다(롱톤 판정과 음감 훈련도 같은 범위와 방식을 씁니다).

- **출제 범위:** 현, 포지션 범위, 임시표(♯·♭) 포함 여부
- **방식:** 10문제 한 판, 또는 그만둘 때까지 이어지는 무한 모드
- **결과:** 정답 수, 연속 정답, 별(정답률 50 · 70 · 90%)

### 튜너

마이크로 들은 소리가 어떤 음인지, 얼마나 높거나 낮은지 보여 줍니다.

- 음 이름과 센트 편차를 미터로 보여 주고, "정확해요", "12센트 낮아요"처럼 문구로도 알려 줍니다.
- 최근 5초의 음정 흐름을 그래프로 그려서, 음이 흔들리는지 볼 수 있습니다.
- G·D·A·E 현의 기준음을 들을 수 있습니다.
- 정확하다고 보는 구간을 ±10, ±5, ±2센트 중에서 고를 수 있습니다.
- 브라우저에서 마이크를 계속 허용해 두면, 튜너에 들어갈 때 시작 버튼을 누르지 않아도 바로 켜집니다.

### 롱톤 판정

오선보에 나온 음을 직접 짚어서 켜는 연습입니다. 정확한 음을 3초 동안 흔들림 없이 유지하면 통과하고 다음 음이 나옵니다.

- 같은 음을 여러 자리에서 낼 수 있어서, 어느 현의 몇 포지션에서 켤지도 함께 알려 줍니다.
- 음이 정확 구간을 벗어나면 0부터 다시 셉니다.
- 다른 음을 켜면 지금 들리는 음과 고칠 방향("반음 높아요")을 알려 줍니다.
- 막히면 운지를 보거나 건너뛸 수 있습니다.
- 한 판이 끝나면 통과한 수, 걸린 시간, 오래 걸린 음을 보여 줍니다.

### 메트로놈

빠르기와 박자를 정하면 박을 소리와 화면의 칸으로 알려 줍니다.

- 빠르기는 40~208 BPM입니다. 숫자를 눌러 직접 입력하거나, 버튼을 박에 맞춰 두드려서 맞출 수 있습니다.
- 박자는 1/4, 2/4, 3/4, 4/4, 6/8 중에서 고릅니다. 첫 박을 더 높은 소리로 낼 수 있습니다.
- 다른 화면으로 옮겨도 계속 울립니다. 퀴즈나 롱톤 판정을 하면서 함께 쓸 수 있습니다.

### 음감 훈련

짚은 자리의 소리를 듣고 음 이름을 맞히는 연습입니다. 예를 들어 A현 3포지션 1번을 짚은 소리를 들려주면 D를 고릅니다.

- 퀴즈처럼 현과 포지션 범위를 고르면, 그 범위에 있는 음만 문제와 답 버튼으로 나옵니다.
- 문제 음은 몇 번이든 다시 들을 수 있고, 그 현의 개방현 소리(기준음)와 비교할 수 있습니다.
- 답하면 그 음을 오선보와 운지(현 · 포지션 · 손가락)로 보여 줍니다. 틀리면 정답 음과 고른 음을 번갈아 들어 볼 수 있습니다.

### 설정

- **기준음:** A4의 주파수를 바꿀 수 있습니다. 합주나 반주에 맞춰 442 Hz 등으로 바꾸면 튜너, 롱톤 판정, 지판 지도와 음감 훈련의 소리에 모두 반영됩니다.
- **정확 구간:** 튜너와 롱톤 판정이 정확하다고 보는 범위(±10, ±5, ±2센트)를 고릅니다.
- **언어:** 한국어와 영어를 지원합니다. 처음에는 기기 언어를 따르고, 설정에서 직접 고를 수 있습니다.

## 라이선스 고지

앱에 포함된 다른 사람의 저작물은 모두 SIL Open Font License 1.1을 따릅니다.

- **화면 서체 Vivi Sans:** [Pretendard](https://github.com/orioncactus/pretendard)(© Kil Hyung-jin)에서 필요한 글자만 추린 서체입니다. 원본의 예약된 이름을 쓰지 않도록 이름을 바꿨습니다. 라이선스 전문: [`docs/licenses/Pretendard-OFL.txt`](docs/licenses/Pretendard-OFL.txt)
- **오선보 기호(높은음자리표, 음표, 임시표):** [Bravura](https://github.com/steinbergmedia/bravura)(© Steinberg Media Technologies GmbH)의 글리프 윤곽을 SVG 패스로 옮겨 씁니다. 라이선스 전문: [`docs/licenses/Bravura-OFL.txt`](docs/licenses/Bravura-OFL.txt)
