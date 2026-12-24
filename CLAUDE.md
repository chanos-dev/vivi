# Vivi

바이올린 연습용 Blazor WebAssembly PWA. 연습실에서 모바일 기기로 설치해서 쓰는 것을 기본 사용 환경으로 본다.
로드맵은 `docs/roadmap.md`, 결정 사항은 `docs/decisions.md`를 참고한다.

## 명령어

```bash
dotnet build Vivi.slnx                     # 전체 빌드 (경고도 에러로 처리)
dotnet test Vivi.slnx                      # 단위 테스트
dotnet watch --project src/Vivi            # 로컬 개발 서버 (핫 리로드)
dotnet publish src/Vivi -c Release -o out  # 배포 산출물 (out/wwwroot)
```

## 구조

```
src/Vivi/            Blazor WASM 앱 (UI, JS interop, 브라우저 API)
  Components/        재사용 컴포넌트
  Layout/            MainLayout, 하단 탭바(NavMenu)
  Pages/             라우트 페이지 (@page)
  Services/          앱 서비스 (설정, 저장소, 오디오 등)
  wwwroot/           정적 자산, PWA manifest, 서비스 워커, 공용 JS(`js/`), AudioWorklet(`audio/`)
  Routes.cs          링크용 라우트 상수
src/Vivi.Core/       순수 C# 도메인 (음, 주파수, 포지션, 퀴즈, 튜너 판정). 브라우저 의존성 금지
tests/Vivi.Core.Tests/  Vivi.Core 단위 테스트 (xUnit)
```

## 컨벤션

- MS Blazor 템플릿 구조를 따른다: 페이지는 `Pages/`, 레이아웃은 `Layout/`, 공용 컴포넌트는 `Components/`.
- **enum 이름은 `E` 접두사를 붙인다.**
  - 예: `EViolinString`, `ENoteLetter`, `EAccidental`.
  - 파일 이름도 같게 한다(`EViolinString.cs`).
  - 그 enum의 확장 메서드 클래스는 `E…Extensions`(예: `EViolinStringExtensions`)로 같은 파일에 둔다.
  - 속성 이름에는 접두사를 붙이지 않는다(예: `Pitch.Accidental`의 타입은 `EAccidental`).
- 링크 `href`에는 `Routes` 상수를 쓴다. 상대 경로여야 GitHub Pages의 `/vivi/` 하위 경로에서 동작한다. 앞에 `/`를 붙이지 않는다.
- 페이지 컴포넌트 이름이 도메인 타입과 겹치면 안 된다(예: 지판 지도 페이지는 `FingerboardMap`. 도메인의 `Fingerboard`와 구분).
- 의존성 주입은 `@inject`를 쓴다. 페이지 클래스 이름과 겹치지 않게 서비스 이름 그대로 주입한다(예: `@inject SettingsService SettingsService`).
- 테스트 가능한 로직(음 계산, 판정, 퀴즈 생성)은 `Vivi.Core`에 둔다. 앱 프로젝트는 UI와 interop만 담당한다.
- 패키지 버전은 `Directory.Packages.props`(Central Package Management)에서만 관리한다.
- JS interop:
  - 컴포넌트 전용 JS는 collocated 모듈(`Foo.razor.js`)로 둔다.
  - 고빈도 오디오 처리(음 높이 검출, 메트로놈 스케줄링)는 JS의 Web Audio/AudioWorklet에서 처리한다. C#에는 결과값만 넘긴다.

## 음악 도메인 규칙 (`Vivi.Core/Music`)

- **음 표기:** `Pitch`는 표기된 음(글자 + 임시표 + 옥타브)이다. C4 = MIDI 60, A4 = 69. C♯4와 D♭4는 다른 값이고 `IsEnharmonicWith`로 같은 소리인지 비교한다. 화면에는 C D E와 ♯/♭로 표기한다.
- **주파수:** 평균율이고 기준음은 `ConcertPitch`(A4, 기본 440 Hz, 사용자 설정)에서 온다. 음정 판정은 Hz가 아니라 센트(`CentsFrom`)로 한다.
- **현:** `EViolinString` G3, D4, A4, E5. 화면 문구(“A현”, “3포지션”, “D현 · 3포지션 · 4번”)는 `Vivi.Display.MusicText`에서 만든다.
- **포지션:** `Position` 1~7(`Position.MaxNumber`). 8포지션 이상은 포지션 번호로 운지를 외우지 않는 고급 영역이라 다루지 않는다. 반 포지션은 다루지 않는다(1포지션의 낮게 짚는 자리로 표현된다).
- **운지 규칙(`Fingerboard`):**
  - 1포지션 이상에서 p포지션 f번 손가락은 개방현에서 (p−1)+f 글자 위의 음을 짚는다. ♯·♭은 같은 손가락을 높게·낮게 짚는 것으로 본다.
  - 손 모양의 양 끝 자리는 이웃 글자로도 쓴다(모든 포지션): 낮은 1번 자리는 한 글자 아래의 ♯(G현 1포지션: A♭ = G♯), 높은 4번 자리는 한 글자 위의 ♭(G현 1포지션: D♯ = E♭). `GetFingerings`와 `GetPlacements`(지판 지도, 퀴즈 출제)가 같은 규칙을 쓴다.
  - 개방현은 `Finger` 0, `Position` null이다.
  - 운지 퀴즈는 `GetFingerings`가 돌려주는 어느 운지든 정답이다.
- **자리 소리(지판 지도):** 점을 누르면 그 음을 합성음으로 한 번 울리고(`wwwroot/js/tone.js`의 `playTone`), 정보 카드의 듣기 버튼으로 다시 듣는다.
  - 높이는 `ConcertPitch.FrequencyOf`. 배음을 섞은 파형을 쓴다(사인파는 작은 스피커에서 G현의 낮은 음이 안 들린다).
  - 지판 위의 현 이름(G D A E)을 누르면 개방현을 고른다(`ViolinNeck`의 `SelectedOpen` / `OpenSelected`). 카드에는 "G현 개방"으로 적는다.
  - "소리 켬/끔"(`AppSettings.FingerboardSound`)은 점을 누를 때의 소리만 끈다. 듣기 버튼은 꺼져 있어도 소리를 낸다.
- **조표(`KeySignature`):** `Fifths`가 양수면 ♯ 개수, 음수면 ♭ 개수(−7~7), 0이면 조표 없음. 화면에는 장조 이름으로 적는다(`MusicText.KeyName`).
  - `Fingerboard.GetKeyPlacements`가 조표에 맞는 손가락 자리를 준다. 음 이름은 조표의 표기 그대로다(C♯장조의 E♯도 바꾸지 않는다).
  - 지판 지도는 조표를 고르면 그 조의 음을 채운 점(손가락 번호)으로, 나머지를 빈 점으로 그린다(`NeckMarker.Build(position, key)`). 고른 조표는 `AppSettings.FingerboardKeyFifths`에 저장한다.
  - 조표 선택은 `<KeySignaturePicker />`: 도구 줄의 버튼 + `<dialog>`(작은 화면은 아래 시트, 720px 이상은 버튼 아래 창).
    창 안에는 ♯·♭이 붙는 순서 띠(`KeySignature.OrderOf`)를 보여 주고 고른 조표의 개수만큼 칠한다. 음 이름은 C D E 글자로 적는다.
- **오선보(`Vivi.Core/Notation/TrebleStaff`):** 자리(step)는 맨 아래 줄 E4 = 0부터 줄·칸마다 1씩. 짝수는 줄, 홀수는 칸, 덧줄은 `LedgerLineSteps`.
  화면은 `<Staff />` 컴포넌트가 그리고, 기호는 `Display/StaffGlyphs`(Bravura, OFL)의 SVG 패스를 쓴다. 새 기호도 Bravura에서 가져오고 출처 고지를 유지한다.

## 퀴즈 (`Vivi.Core/Quiz`)

- `QuizRange`: 현 + 포지션 범위 + 임시표 포함. `BuildPool()`이 출제할 음을 만든다(1포지션을 포함하면 개방현 포함, 범위 안 운지가 없는 표기는 제외).
  설정(`AppSettings.NoteReadingRange`, `FingeringRange`)에 저장되므로 쓰기 전에 `Normalize()`.
- `QuizRound`: 한 판 10문제. 섞어서 한 바퀴씩 뽑고 같은 음이 연달아 나오지 않는다. 정답 수, 연속 정답, 별(90/70/50%)을 센다.
  - 무한 모드(`QuizRound.Endless`)는 `Finish()`를 부를 때까지 계속 낸다(`Length`가 null). 결과와 별은 답한 문제 수(`Answers.Count`)가 기준이다.
  - 모드는 `<QuizModePicker />`로 고르고 `AppSettings.QuizEndless`에 저장한다(두 퀴즈 공용).
- `QuizJudge`: 음 읽기는 글자 + 임시표가 표기와 같아야 정답(옥타브 무시). 운지는 `Fingerboard.CanPlay`.
- 화면 공용 부품: `QuizRangeEditor`, `QuizModePicker`, `QuizProgress`, `QuizResult`, `FeedbackIcon`, `StarIcon`. 공용 스타일은 `app.css`의 `.quiz-*`.
- 답 상태는 `EAnswerState`(Unanswered/Correct/Wrong). 정답·오답은 색과 함께 아이콘과 문구로도 알린다.

## 튜너 (`Vivi.Core/Tuning`, `Pages/Tuner.razor`)

- **흐름:** 마이크 → `wwwroot/audio/pitch-detector.worklet.js`(AudioWorklet, MPM으로 기본 주파수 검출) → `Tuner.razor.js`(중앙값으로 고르고 80ms마다 Hz만 전달) → `Tuner.OnPitch` → `TunerReading`.
- `TunerReading`: 들린 Hz를 목표 음과 비교한 결과(목표 음, 센트, `ETunerState` InTune/Low/High).
  - 자동(`Nearest`)은 가장 가까운 평균율 음이 목표이고, 현 고정(`ForString`)은 그 현의 개방현이 목표다(많이 풀린 줄용).
- **흐름 그래프**는 .NET을 거치지 않고 `Tuner.razor.js`가 검출값을 모두 모아 화면 주사율에 맞춰 그린다(`attachTrace`, `setTarget`). 초당 12번인 .NET 렌더링으로 그리면 끊겨 보인다. 음 이름, 상태 문구, 미터 바늘은 .NET이 그린다.
- **정확 구간:** `TunerTolerance`(기본 ±10센트, 옵션 10 / 5 / 2). 설정 화면에서 고르고 `AppSettings.TunerToleranceCents`에 저장한다. 쓰기 전에 `Normalize`.
- **화면(시안 A4):** 큰 음 이름, 상태 문구(색 + 아이콘 + 문구), −50~+50센트 가로 미터, 최근 5초 흐름 그래프, Hz.
  - 작은 화면은 현 칩 한 줄(자동 / G D A E)과 기준음 듣기 버튼, 넓은 화면은 오른쪽에 현 목록(목표 Hz, 기준음 듣기).
- 마이크는 "튜너 시작"을 눌러야 켜고, 화면을 떠나거나 멈추면 끈다. 통화용 보정(울림 제거, 잡음 억제, 자동 음량)은 끈다.
- 합성음(`wwwroot/js/tone.js`)은 지판 지도의 자리 소리와 튜너의 기준음이 함께 쓴다.

## 디자인 / 스타일 컨벤션

브랜드 = 시안 5 **Doremi**: 경쾌함, 게임처럼 즐기는 연습, 성취감 (2026-11-18 확정. 이전의 Rosin+Etude 결정을 대체한다).
시안과 디자인 시스템 보드: https://claude.ai/artifact/7ZAQydgzUCMkVykC4KLzaF

- **CSS:** 직접 작성한 CSS만 쓰고 UI 라이브러리는 쓰지 않는다.
  - 전역 디자인 토큰과 공용 클래스(`.btn`, `.btn-primary`, `.chip`, `.num`, `.tone-g/d/a/e`)는 `wwwroot/css/app.css`에 둔다.
  - 컴포넌트 전용 스타일은 CSS isolation(`Foo.razor.css`)으로 쓴다. 자식 컴포넌트를 꾸밀 때는 `::deep`.
- **토큰만 사용:** 색상, 간격, 모서리, 테두리, 터치 영역에 hex나 px 값을 직접 쓰지 않는다. `--color-*`, `--string-*`, `--space-*`, `--radius-*`, `--border-width`, `--touch-target*` 토큰을 쓴다. 새 색은 `:root` 토큰으로 추가한다.
- **색상:**

  | 토큰 | 라이트 | 용도 |
  |---|---|---|
  | `--color-bg` / `--color-surface` | `#FFF8F0` / `#FFFFFF` | 페이지 배경 / 카드·탭바 |
  | `--color-text` | Ink `#2A2540` | 본문 |
  | `--color-accent` | Violet `#5B3FE0` | 링크, 활성 탭, 선택 상태 |
  | `--color-primary` | Ink `#2A2540` | 주요 버튼(`.btn-primary`, 아래 그림자로 눌리는 느낌) |
  | `--color-inverse-*` | Ink 바탕 | 연속 연습일, 오늘의 연습 같은 강조 카드 |
  | `--color-star` | `#FFD166` | 별·성취 장식 전용 |
  | `--color-success` / `--color-danger` | | 정확·통과 / 벗어남·실패. 색만으로 구분하지 않고 텍스트·아이콘을 함께 쓴다 |

- **현 색상(핵심 규칙):** G·D·A·E 현마다 고유 색이 있다. 지판 지도, 운지 퀴즈, 튜너의 현 선택 등 **현을 나타낼 때는 항상 이 색을 쓴다.**

  | 현 | 면(`--string-x`) | 면 위 텍스트(`-on`) | 흰 바탕 위 텍스트(`-text`) |
  |---|---|---|---|
  | G | `#8B6CFF` 보라 | `#1E1640` | `#3F27B5` |
  | D | `#2BB5A0` 청록 | `#0D2E29` | `#0D5C50` |
  | A | `#FF9A3C` 주황 | `#3A1D04` | `#9A4A0C` |
  | E | `#FF6B9A` 분홍 | `#3D0B1C` | `#A3214D` |

  - 현 색 면 위의 글자는 흰색이 아니라 `-on`(어두운 색)을 쓴다. 대비 때문이다.
  - 면 자체를 텍스트 색으로 쓰지 않는다. 텍스트에는 `-text`를 쓴다.
  - 홈의 기능 카드(`FeatureCard Tone="g"` 등)도 이 톤을 빌려 쓴다.
- **서체:**
  - `--font-heading` = Jua: 제목, 버튼, 카드 제목. 단일 굵기라 `font-weight`를 지정하지 않는다.
  - `--font-body` = 고운돋움: 본문과 설명.
  - `--font-latin` = Fredoka: 워드마크, 음 이름(A4), Hz, 센트, 손가락 번호, 레벨, 통계 숫자. `.num` 클래스를 쓴다.
  - Fredoka에는 ♯/♭ 글자가 없다. 음 이름은 문자열로 출력하지 말고 `<PitchLabel />`(임시표는 `<AccidentalMark />` SVG)로 그린다.
  - 폰트는 CDN에서 받지 않고 앱에 넣는다: `wwwroot/fonts/*.woff2`, `app.css` 맨 위의 `@font-face`. 네트워크 없이 쓰는 것이 기본 사용 환경이기 때문이다.
    - 필요한 글자만 추린 파일이다(Fredoka: 라틴 + wght 400~700 가변, Jua·고운돋움: 라틴 + 한글 전체 + 기본 문장부호). 만드는 방법은 `docs/fonts.md`.
    - 외부 URL의 폰트·스타일·스크립트를 추가하지 않는다. 라이선스 전문은 `docs/licenses/`.
- **워드마크:** `<Wordmark />` 컴포넌트를 쓴다. Fredoka Bold 소문자 `vivi`이고, 글자마다 G·D·A·E 색을 순서대로 입힌다. 텍스트로 쓸 때도 항상 소문자 `vivi`로 쓴다.
- **앱 아이콘:** Cream 바탕에 G현 보라 둥근 `v`(Fredoka Bold, 패스로 변환)와 A현 주황 마침표. 원본, 대안, 생성 방법은 `docs/brand/`에 있다.
- **형태:**
  - 크게 둥근 모서리: `--radius-md` 18px, `--radius-lg` 24px, 버튼과 칩은 `--radius-pill`.
  - 테두리는 2px(`--border-width`).
  - 주요 버튼은 아래쪽 그림자가 있고, 누르면 그만큼 내려간다.
  - 그라데이션과 이모지는 쓰지 않는다. 별·체크 같은 아이콘은 인라인 SVG(선 굵기 2.4, 둥근 끝)로 그린다.
  - 아이콘만 있는 버튼(스테퍼 −/+ 등)은 글자 대신 SVG(`<StepIcon />` 등)를 넣고 `.btn-icon`으로 가운데 정렬한다. 글꼴 글리프는 버튼 가운데에 맞지 않는다.
- **게임 요소:** 레벨, 별, 연속 연습일 같은 성취 표현을 적극적으로 쓴다. 다만 숫자는 과장 없이 실제 기록만 보여준다.
- **테마:** Cream 라이트 단일 테마다. 기기가 다크 모드여도 따라가지 않는다(`color-scheme: light`). `prefers-color-scheme: dark` 스타일을 추가하지 않는다.
- **사용성:**
  - 터치 영역은 최소 44px, 주요 동작은 56px. 텍스트 대비는 4.5:1 이상.
  - 가장 좁은 화면(320px)에서도 확인한다.
  - 넓은 화면(720px 이상 = `--content-max-width`, 태블릿·가로 모드)에서는 그림과 정보를 나란히 놓는다. 예: 지판 지도는 지판 왼쪽, 정보 카드 오른쪽.
  - 한글은 단어 단위로 줄바꿈한다(전역 `word-break: keep-all`).
  - 가로 스크롤 영역에는 넘길 수 있는 방향을 알려주는 표시(화살표)를 둔다. 예: `PositionPicker`.

## PWA / 브라우저 주의점

- AudioContext와 마이크는 반드시 사용자 입력(탭·클릭) 이벤트 안에서 시작한다(브라우저 자동재생 정책).
- iOS에서 Web Audio 소리는 무음 스위치를 켜면 나지 않는다. 소리를 내기 전에 `navigator.audioSession.type = 'playback'`으로 바꾼다(`wwwroot/js/tone.js`). 마이크를 함께 쓰는 튜너는 `'play-and-record'`를 쓰고, 그동안에는 `tone.js`가 값을 바꾸지 않는다. 메트로놈 등 소리를 내는 기능에 똑같이 적용한다.
- 마이크는 HTTPS(또는 localhost)에서만 동작한다. 실제 기기 테스트는 GitHub Pages 배포본으로 한다.
- 서비스 워커가 자산을 캐시하므로 배포 후 앱을 완전히 닫았다 열어야 새 버전이 반영된다.
- **로딩 화면:** `index.html`의 `.vivi-loader`(시안 D, 통통 튀는 워드마크)다.
  - Blazor가 `#app`을 렌더링하면 자동으로 사라진다.
  - 글자는 Fredoka Bold 글리프를 SVG 패스로 넣어 웹폰트 없이 그린다.
  - 진행률은 `--blazor-load-percentage`와 `--blazor-load-percentage-text` CSS 변수로만 표시한다(JS 없음).
  - `prefers-reduced-motion`이면 애니메이션을 멈춘다.
- **스크롤 구조:** `body`는 스크롤하지 않는다. `MainLayout`의 `.app-shell`이 화면을 채우고 `.app-main`만 스크롤하며, 탭바는 그 아래 칸이다(`position: fixed`를 쓰지 않는다. 모바일에서 스크롤·튕김 때 탭바가 밀리거나 사라진다).
  - 화면 아래에 계속 보여야 하는 것(지판 지도의 정보 카드)은 `.app-main` 안에서 `position: sticky; bottom`으로 붙인다. 가려지는 대상은 JS로 스크롤해 보이게 한다(`FingerboardMap.razor.js`).
  - 스크롤 위치를 다룰 때는 `window`가 아니라 `.app-main`을 기준으로 한다. 페이지를 옮기면 `@key`로 `.app-main`을 새로 만들어 맨 위에서 시작한다.
- `index.html`의 base 경로는 런타임 스크립트로 설정한다. 빌드 후 파일을 수정하면 서비스 워커의 무결성 해시가 깨진다.
