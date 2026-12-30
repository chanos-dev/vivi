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
  Display/           화면 문구(`UiText`, `MusicText`)와 악보 기호
  Services/          앱 서비스 (설정, 저장소, 언어, 오디오 등)
  wwwroot/           정적 자산, PWA manifest, 서비스 워커, 공용 JS(`js/`), AudioWorklet(`audio/`)
  Routes.cs          링크용 라우트 상수
src/Vivi.Core/       순수 C# 도메인 (음, 주파수, 포지션, 퀴즈, 음감 훈련, 튜너 판정, 롱톤 판정, 메트로놈의 빠르기·박자). 브라우저 의존성 금지
tests/Vivi.Core.Tests/  Vivi.Core 단위 테스트 (xUnit)
tools/               개발용 스크립트 (서체 추리기)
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
  - 모듈을 불러오다 실패하면 다음 시도에는 주소 뒤에 `?retry=N`을 붙인다(브라우저가 실패한 모듈 주소를 기억해 같은 주소로는 다시 받지 않는다). `Tuner`, `BowCheck`의 `GetModuleAsync` 참고.
  - 고빈도 오디오 처리(음 높이 검출, 메트로놈 스케줄링)는 JS의 Web Audio/AudioWorklet에서 처리한다. C#에는 결과값만 넘긴다.

## 언어 (`Display/UiText`, `Services/LanguageService`)

- 화면 언어는 한국어와 영어(`EAppLanguage`). 기본은 기기 언어(`navigator.language`가 `ko`로 시작하면 한국어, 아니면 영어)를 따르고, 설정에서 고르면 `AppSettings.Language`에 저장한다(null = 기기 설정).
- **화면 문구는 razor나 코드에 직접 적지 않고 `Display/UiText`에 둔다.** 문구마다 두 언어를 나란히 적는다(`L("한국어", "English")`).
  - 컴포넌트는 `@T.Tuner`처럼 쓴다(`_Imports.razor`의 `@inherits ViviComponentBase`가 `T`를 준다). 그 밖의 코드(`MusicText`, 정적 메서드)는 `UiText.Current`.
  - 숫자가 들어가거나 어순이 다른 문구는 메서드로 만든다: `T.CentsOff(12, low: true)` → "12센트 낮아요" / "12 cents flat". razor에서 숫자와 단위를 따로 이어 붙이지 않는다.
  - `aria-label`과 `<PageTitle>`도 같은 표에서 가져온다.
- 영어는 직역하지 않고 튜너·메트로놈·현악기 연습 앱이 쓰는 말을 따른다: in tune / flat / sharp, cents, reference pitch, tap tempo, time signature, open string, 1st position, 1st finger. 화면 이름은 Fingerboard Map, Note Reading Quiz, Fingering Quiz, Tuner, Long Tones, Metronome, Ear Training.
- 언어를 바꾸면 `LanguageService`가 `UiText.Current`와 `<html lang>`을 바꾸고, `MainLayout`이 `@key`로 화면 전체를 다시 그린다.
- 영어 문구는 한국어보다 길다. 문구를 추가하면 영어로 320px에서 줄바꿈과 넘침을 확인한다. 언어에 따라 스타일을 달리해야 하면 `:lang(en)`을 쓴다.
- 앱이 뜨기 전의 문구(`index.html`의 오류 안내)는 두 언어를 함께 적고 `.only-ko` / `.only-en`으로 하나만 보여 준다. `manifest.webmanifest`는 언어를 나누지 않는다.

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
  - 지판 지도는 조표를 고르면 그 조의 음을 채운 점(먹색, 손가락 번호)으로, 나머지를 빈 점으로 그린다(`NeckMarker.Build(position, key)`). 고른 조표는 `AppSettings.FingerboardKeyFifths`에 저장한다.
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
- 음감 훈련(아래)도 `QuizRange`, `QuizRound`, 공용 부품을 그대로 쓴다.
- 화면 공용 부품: `QuizRangeEditor`, `QuizModePicker`, `QuizProgress`, `QuizResult`, `FeedbackIcon`, `StarIcon`. 공용 스타일은 `app.css`의 `.quiz-*`.
- 답 상태는 `EAnswerState`(Unanswered/Correct/Wrong). 정답·오답은 색과 함께 아이콘과 문구로도 알린다.

## 튜너 (`Vivi.Core/Tuning`, `Pages/Tuner.razor`)

- **흐름:** 마이크 → `wwwroot/audio/pitch-detector.worklet.js`(AudioWorklet, MPM으로 기본 주파수 검출) → `wwwroot/js/pitch-input.js`(중앙값으로 고르고 80ms마다 Hz만 전달. 롱톤 판정과 공용) → `Tuner.OnPitch` → `TunerReading`.
  - 검출 기준(`pitch-detector.worklet.js`): 잡음은 소리 크기가 아니라 뚜렷함(`MIN_CLARITY` 0.88)으로 거른다. 크기 기준(`MIN_RMS`)은 낮게 둔다. 자동 음량 보정을 끄고 쓰기 때문에 기기마다 들어오는 크기가 크게 다르다(아이패드는 살짝 그은 소리가 예전 기준에 걸려 잡혔다 끊겼다 했다).
    음을 잡고 있는 동안에는 뚜렷함 기준을 `KEEP_CLARITY` 0.8로 낮춰 놓치지 않게 한다.
- `TunerReading`: 들린 Hz를 목표 음과 비교한 결과(목표 음, 센트, `ETunerState` InTune/Low/High).
  - 화면은 자동(`Nearest`, 가장 가까운 평균율 음이 목표)만 쓴다. 현을 골라 고정하는 기능은 뺐다(2026-12-24). `ForString`은 Core에만 남아 있다.
- **흐름 그래프**는 .NET을 거치지 않고 `Tuner.razor.js`가 검출값을 모두 모아 화면 주사율에 맞춰 그린다(`attachTrace`). 초당 12번인 .NET 렌더링으로 그리면 끊겨 보인다. 음 이름, 상태 문구, 미터 바늘은 .NET이 그린다.
- **단위 표기(튜너·롱톤 판정 공통):** 판정 문구와 미터 눈금은 센트로 적는다(같은 Hz 차이도 음 높이에 따라 어긋난 정도가 다르다). Hz는 "449.0 Hz · 목표 443.0 Hz"처럼 참고로만 적는다.
  - 화면의 정수 센트는 `TunerReading.DisplayCentsOf`: 구간 밖인 값을 구간 안의 숫자로 적지 않는다(±2센트일 때 2.4센트 → "3센트").
  - 눈금(±50센트)을 넘으면 막대 대신 끝에 바깥을 가리키는 화살표를 그린다.
- **정확 구간:** `TunerTolerance`(기본 ±10센트, 옵션 10 / 5 / 2). 설정 화면에서 고르고 `AppSettings.TunerToleranceCents`에 저장한다. 쓰기 전에 `Normalize`.
- **화면(시안 A4):** 큰 음 이름, 상태 문구(색 + 아이콘 + 문구), −50~+50센트 가로 미터, 최근 5초 흐름 그래프, Hz.
  - 작은 화면은 가장 가까운 현의 기준음 듣기 버튼, 넓은 화면은 미터 카드가 한 줄을 다 쓰고 그 아래에 현별 기준음을 한 줄로 놓는다(목표 Hz, 누르면 기준음. 콘텐츠 폭이 720px이라 나란히 놓으면 양쪽 다 좁다).
- 마이크는 "튜너 시작"을 눌러야 켠다. 단, 마이크 권한이 이미 허용돼 있으면(`isMicGranted`, Permissions API) 튜너에 들어오면서 바로 켠다. 권한 상태를 모르거나 브라우저가 막으면(`'blocked'`) 시작 버튼을 그대로 보여 준다. "멈추기"를 누른 뒤에는 다시 자동으로 켜지 않는다. 화면을 떠나거나 멈추면 끈다. 통화용 보정(울림 제거, 잡음 억제, 자동 음량)은 끈다.
- 합성음(`wwwroot/js/tone.js`)은 지판 지도의 자리 소리, 튜너의 기준음, 음감 훈련의 문제 음이 함께 쓴다.

## 롱톤 판정 (`Vivi.Core/Practice`, `Pages/BowCheck.razor`)

- **방식:** 퀴즈처럼 범위(`AppSettings.LongToneRange`) 안의 음을 무작위로 오선보에 보여 준다. 그 음을 짚어 정확 구간 안에서 3초 동안 끊김 없이 켜면 통과하고 다음 음으로 간다.
  - 같은 음을 여러 자리에서 짚을 수 있으므로(E5 = E현 개방 = A현 1포지션 4번) 문제마다 운지 하나를 골라 "A현 · 1포지션에서 켜세요"처럼 현과 포지션을 함께 제시한다(`LongToneSession.CurrentFingering`, `MusicText.FingeringPlace`). 소리로는 어느 자리인지 알 수 없으므로 안내일 뿐 판정에는 쓰지 않는다. 손가락 번호는 "운지 보기"에서 보여 준다.
  - 틀림은 없다. 통과와 건너뜀만 있고 별은 주지 않는다. 결과에는 통과 수, 건너뜀, 평균 걸린 시간, 다시 센 횟수, 오래 걸린 음을 보여 준다.
  - 모드(10문제 / 무한)는 퀴즈와 같은 `AppSettings.QuizEndless`, 정확 구간은 튜너와 같은 `AppSettings.TunerToleranceCents`를 쓴다.
- `LongToneReading`: 들린 Hz를 목표 음과 비교한다. 옥타브까지 같아야 목표 음이다. 다른 음이면 몇 반음 떨어졌는지(`SemitonesOff`)와 들린 음 이름을 준다.
- `LongToneHold`: 유지 시간을 센다. 정확 구간을 벗어나거나 소리가 끊기면 0부터 다시 센다.
  - 0.2초(`DefaultGrace`) 이하의 벗어남은 봐준다(검출값이 한순간 튀는 것).
  - 0.5초 넘게 세다가 끊긴 것만 "다시 센 횟수"에 넣는다.
- `LongToneSession`: 한 판. 문제는 `QuizRound`와 같은 규칙으로 뽑고, 문제마다 `LongToneAttempt`(통과 여부, 걸린 시간, 다시 센 횟수)를 모은다.
- **화면:** 오선보, 상태 문구(색 + 아이콘 + 문구), 들리는 음, 센트 미터(`<CentsMeter />`, 튜너와 공용), 들리는 Hz와 목표 Hz, 1초마다 한 칸씩 차는 유지 시간 칸.
  - 문제 화면에는 음 이름을 보여 주지 않는다(악보 읽기를 겸한다). 통과하면 음 이름과 운지를 보여 주고 2.5초 뒤 자동으로 넘어간다.
  - 막혔을 때를 위해 "운지 보기"와 "건너뛰기"를 둔다.
  - 문제를 푸는 동안에는 화면 제목의 설명 줄을 뺀다. 320×568에서도 유지 시간 칸까지 스크롤 없이 보여야 한다.
- 마이크 입력은 `wwwroot/js/pitch-input.js`(튜너와 공용)가 맡는다. 시작 버튼을 눌러야 켜고, 판이 끝나거나 화면을 떠나면 끈다.

## 메트로놈 (`Vivi.Core/Rhythm`, `Services/MetronomeService`, `Pages/Metronome.razor`)

- **다른 화면에서도 계속 울린다.** 그래서 상태를 페이지가 아니라 앱 전역 서비스(`MetronomeService`, singleton)와 `wwwroot/js/metronome.js`(전역 상태 `globalThis.viviMetronome`)가 갖는다. 페이지를 떠날 때 멈추지 않는다.
  - 울리는 동안 탭바의 메트로놈 탭에 강조색 점을 찍는다(`NavMenu`의 `.playing-dot` + 화면 읽기용 "재생 중").
- **울리기:** `metronome.js`가 Web Audio 시계에 맞춰 박을 미리 예약한다(25ms마다 확인, 0.1초 앞까지 예약). `setInterval`로 직접 울리지 않는다.
  - 박의 세기(`EBeatAccent` 보통 / 중간 / 강박)마다 소리 높이가 다르다(880 / 1320 / 1760 Hz).
  - 화면의 박 칸도 `metronome.js`가 소리 나는 시각에 맞춰 켠다(`showBeats`, 칸에 `data-on`). .NET 렌더링을 거치면 소리와 어긋나 보인다.
  - 메트로놈 화면 전용 JS 모듈은 두지 않는다. 공용 모듈을 `import`하는 collocated 모듈은 공용 모듈을 한 번 못 받으면 다시 받지 못한다.
- `Tempo`: 40~208 BPM(기본 80), 빠르기말(`ETempoMarking`, 화면 문구는 `MusicText.TempoName`). BPM은 1분에 울리는 박의 수다.
- `TimeSignature`: 1/4 · 2/4 · 3/4 · 4/4 · 6/8. 한 마디에 `Beats`번 울린다(6/8은 8분음표마다 여섯 번, 4번째 박은 중간 세기). 첫 박 강조를 끄면 모든 박이 같다. 1/4은 강박이 없어(`HasAccent`) 켜도 모든 박이 같고, 화면의 스위치를 끈다.
- `TapTempo`: 두드려서 빠르기 맞추기. 최근 간격 4개의 평균, 2초 넘게 쉬면 새로 잰다. 화면은 재는 동안 버튼 색을 바꾸고 "3번 두드림 · 96 BPM"을 보여 주며, 2초 뒤 원래대로 돌아와 측정이 끝났음을 알린다.
- 설정은 `AppSettings.MetronomeBpm` / `MetronomeSignature` / `MetronomeAccent`. 막대를 끄는 동안에는 저장하지 않고 손을 뗄 때 저장한다.
- **화면:** 박 칸, 큰 BPM 숫자(눌러서 직접 입력하는 칸)와 빠르기말, −/+와 막대, 두드려서 맞추기, 박자 칩, 첫 박 강조 스위치, 시작/멈추기.
  - 작은 화면은 시작 버튼을 본문 아래에 붙인다(`position: sticky`). 넓은 화면은 박 칸과 숫자 왼쪽, 조작 오른쪽.
- 마이크를 쓰는 화면(튜너, 롱톤 판정)이 마이크를 끌 때, 메트로놈이 울리는 중이면 오디오 세션을 `'playback'`으로 돌린다(`pitch-input.js`).

## 음감 훈련 (`Vivi.Core/Quiz`의 `EarRound` · `EarChoice`, `Pages/EarTraining.razor`)

- **방식:** 범위(`AppSettings.EarTrainingRange`) 안에서 짚을 수 있는 음 하나를 소리로만 들려주고 음 이름을 고른다. 도 수·음정 이름 같은 이론은 쓰지 않는다.
  - 틀(범위 편집, 10문제 / 무한, 진행, 결과와 별)은 다른 퀴즈와 같다. 모드는 `AppSettings.QuizEndless`를 함께 쓴다.
- `EarChoice`: 답 하나 = 옥타브를 뺀 한 소리. 같은 소리의 다른 표기(C♯ / D♭)는 한 칸으로 묶는다(귀로 구분할 수 없다). 내추럴 이름이 있으면 그것만 적는다.
  - 답 버튼은 출제 범위에 있는 소리만 나온다(`EarChoice.From(pool)`, 최대 12개). 범위가 난이도다. 답이 둘 미만이면 시작할 수 없다.
- `EarRound`: `QuizRound`를 감싸고 문제마다 운지 하나를 고른다(`CurrentFingering`). 기준음(`Reference` = 그 현의 개방현)과 정답 화면의 운지 안내에 쓴다.
- **화면:** 문제에서는 "문제 음 듣기"(몇 번이든)와 "기준음 듣기 · A현 개방"만 보여 준다. 음 이름과 오선보는 숨긴다.
  - 답하면 맞았는지(색 + 아이콘 + 문구), 오선보, 운지를 보여 준다. 틀리면 "정답 G"와 "고른 C"를 번갈아 들을 수 있다(`EarChoice.SoundNear`: 고른 이름을 문제 음에 가장 가까운 옥타브로 울린다).
  - 맞혀도 자동으로 넘기지 않는다(오선보와 운지를 볼 시간). "다음"은 작은 화면에서 본문 아래에 붙인다(`position: sticky`).
  - 기준음 듣기는 시작 화면에서 끌 수 있다(`AppSettings.EarReference`, 기본 켬).
- **소리:** 합성음(`wwwroot/js/tone.js`의 `playTone`)이고 높이는 `ConcertPitch.FrequencyOf`. 마이크는 쓰지 않는다.
  - 화면 전용 JS 모듈 없이 `./js/tone.js`를 직접 불러온다(실패하면 `?retry=N`). 메트로놈과 같은 이유다.

## 디자인 / 스타일 컨벤션

브랜드 = **Plain(차분한 안)**: 색을 줄이고 정보의 위계로 정리한다 (2026-12-24 확정. 이전의 Doremi 결정을 대체한다).
KRDS(정부 디지털 서비스 UI/UX 가이드)의 원칙(빠르고 간단하게, 쉽게 이해되게, 색만으로 뜻을 전하지 않기)과 국내 앱의 익숙한 패턴(회색 배경 위 흰 카드, 목록 줄, 아래 시트)을 따른다.
시안 보드: https://claude.ai/artifact/ULpvskrrNH92jDFzcu6Vda ("전체 화면 다시 짜기 · 차분한 안", "로고 시안 4종")

- **CSS:** 직접 작성한 CSS만 쓰고 UI 라이브러리는 쓰지 않는다.
  - 전역 디자인 토큰과 공용 클래스는 `wwwroot/css/app.css`에 둔다: `.btn`, `.btn-primary`, `.btn-icon`, `.chip`, `.segmented`, `.card`, `.group-title`, `.num`, `.string-dot-g/d/a/e`.
  - 컴포넌트 전용 스타일은 CSS isolation(`Foo.razor.css`)으로 쓴다. 자식 컴포넌트를 꾸밀 때는 `::deep`.
- **토큰만 사용:** 색상, 간격, 모서리, 테두리, 터치 영역에 hex나 px 값을 직접 쓰지 않는다. `--color-*`, `--string-*`, `--space-*`, `--radius-*`, `--border-width`, `--touch-target*` 토큰을 쓴다. 새 색은 `:root` 토큰으로 추가한다.
- **색상:** 화면의 대부분은 회색 배경과 흰 면이다. 강조색은 하나뿐이고, 누를 수 있는 것과 선택된 것에만 쓴다.

  | 토큰 | 값 | 용도 |
  |---|---|---|
  | `--color-bg` / `--color-surface` | `#F4F5F7` / `#FFFFFF` | 페이지 배경 / 카드·시트·탭바 |
  | `--color-fill` | `#ECEEF1` | 보조 버튼, 구획 선택의 바탕, 아이콘 바탕 |
  | `--color-text` / `--color-text-muted` | `#1B1D1F` / `#5A6470` | 본문·제목 / 설명 |
  | `--color-text-hint` | `#8A949E` | 장식·아이콘 전용. 본문 글자에는 쓰지 않는다(대비 부족) |
  | `--color-ink` | `#333D4B` | 글자가 아닌 진한 면: 지판의 점, 그래프 선, 조표 순서 띠 |
  | `--color-accent` (+ `-soft`, `-strong`) | 파랑 `#2563EB` | 주요 버튼, 선택 상태, 활성 탭, 고른 점 |
  | `--color-success` / `--color-danger` | `#0A7D4F` / `#C9321F` | 정확·정답 / 벗어남·오답. 색만으로 구분하지 않고 아이콘·문구를 함께 쓴다 |
  | `--color-star` | 강조색 | 별. 빈 별은 `--color-star-empty` |

- **현 색상(핵심 규칙):** G·D·A·E 현마다 고유 색이 있지만 **작은 점과 줄에만 쓴다.** 면으로 넓게 칠하지 않는다.

  | 현 | 점·줄(`--string-x`) | 흰 바탕 위 글자(`-text`) |
  |---|---|---|
  | G | `#6C63D9` | `#4A42B8` |
  | D | `#1F9E8A` | `#0F6E60` |
  | A | `#D9822B` | `#9A5410` |
  | E | `#D9577E` | `#A8325A` |

  - 현을 나타내는 곳(현 선택 버튼, 운지 문구, 지판의 현 이름)에는 글자 앞에 8px 점(`.string-dot-g` 등)을 둔다. 버튼이 선택되면 테두리·글자는 강조색이고 점만 현 색으로 남는다.
  - 지판의 줄은 현 색, 점은 `--color-ink`(채운 점)와 흰색(빈 점), 고른 점만 강조색이다.
  - 면 자체를 글자색으로 쓰지 않는다. 글자에는 `-text`를 쓴다.
- **서체:** `--font-body` = **Vivi Sans** 하나만 쓴다(Pretendard에서 필요한 글자만 추린 가변 서체, 굵기 100~900).
  - 위계는 굵기와 크기로 만든다: 화면 제목 22px/700, 카드 제목 15~19px/700, 본문 16px/400~600, 설명 13~14px, 묶음 제목 13px/700.
  - 숫자(Hz, 센트, 손가락 번호, 통계)는 `.num`으로 자리 폭을 맞춘다(`tabular-nums`).
  - 서체 파일에 ♯/♭ 글자가 없다. 음 이름은 문자열로 출력하지 말고 `<PitchLabel />`(임시표는 `<AccidentalMark />` SVG)로 그린다.
  - 폰트는 CDN에서 받지 않고 앱에 넣는다: `wwwroot/fonts/ViviSans.woff2`, `app.css` 맨 위의 `@font-face`. 네트워크 없이 쓰는 것이 기본 사용 환경이기 때문이다.
    - 한글은 자주 쓰는 2,350자와 앱 소스에 나오는 글자만 들어 있다. 화면 문구를 바꿨으면 `tools/subset-font.py`로 다시 만든다(`docs/fonts.md`).
    - 외부 URL의 폰트·스타일·스크립트를 추가하지 않는다. 라이선스 전문은 `docs/licenses/`.
- **워드마크:** `<Wordmark />` 컴포넌트를 쓴다. 굵은 선으로 그린 소문자 `vivi`(SVG, 글꼴 없음)이고 i의 점만 강조색이다. 텍스트로 쓸 때도 항상 소문자 `vivi`로 쓴다.
- **앱 아이콘(로고 D안 "바늘"):** 파우더 블루(`#C4D3EA`) 바탕에 강조색 `v`, 그 가운데 위에 주황 점(`#D9822B`, A현 색). 튜너 바늘이 정확한 자리에 온 모양이다. 원본과 생성 방법은 `docs/brand/`에 있다.
  - 웹 앱은 아이콘을 한 장만 줄 수 있다. 아이폰·아이패드는 홈 화면 아이콘 스타일이 다크이면 그 한 장의 밝은 바탕을 검정으로 바꾸고 그림의 색은 그대로 둔다. 그래서 `v`와 점에는 검정 위에서도 보이는 색을 쓴다(먹색 `v`는 다크에서 묻혔다).
  - 아이콘만 두 색이다. 앱 안의 워드마크는 그대로 먹색 글자에 강조색 점이다.
- **형태:**
  - 모서리: `--radius-sm` 8px(버튼, 칩, 입력), `--radius-md` 12px(카드), `--radius-lg` 16px(시트, 창). `--radius-pill`은 원·스위치·진행 막대에만 쓴다.
  - 카드는 테두리 없이 흰 면으로 구분한다(회색 배경 위). 테두리(`--border-width` 1px)는 칩·입력과 목록 줄 사이 구분선에 쓴다.
  - 버튼은 평평하다: 주요 버튼(`.btn-primary`)은 강조색 면, 보조 버튼(`.btn`)은 회색 면. 그림자는 화면 위에 뜬 것(`--shadow-float`)과 구획 선택의 고른 칸에만 쓴다.
  - 둘 중 하나를 고르는 것은 구획 선택(`.segmented` 안에 `.chip`), 여럿 중 고르는 것은 칩 줄이다.
  - 그라데이션과 이모지는 쓰지 않는다. 아이콘은 인라인 SVG(선 굵기 2, 둥근 끝)로 그린다.
  - 아이콘만 있는 버튼(스테퍼 −/+ 등)은 글자 대신 SVG(`<StepIcon />` 등)를 넣고 `.btn-icon`으로 가운데 정렬한다. 글꼴 글리프는 버튼 가운데에 맞지 않는다.
- **화면 구성:**
  - 화면 제목은 `<PageHeader />`. 탭바에 없는 화면(지판 지도, 퀴즈 등)은 `Back`을 줘서 홈으로 가는 화살표를 둔다.
  - 홈은 목록형이다: 묶음 제목(`.group-title`) + 흰 카드 안의 줄(`<FeatureCard />`: 아이콘, 제목, 설명, 화살표). 아직 없는 기능은 `Soon`으로 "준비 중" 배지를 단다.
  - 설정처럼 값을 고르는 화면은 묶음마다 흰 카드 하나: 제목, 설명 문장, 조작부.
- **성취 표현:** 별과 연속 정답은 남기되 장식을 줄인다. 숫자는 과장 없이 실제 기록만 보여준다.
- **테마:** 라이트 단일 테마다. 기기가 다크 모드여도 따라가지 않는다(`color-scheme: light`). `prefers-color-scheme: dark` 스타일을 추가하지 않는다.
- **사용성:**
  - 터치 영역은 최소 44px, 주요 동작은 52px(`--touch-target-lg`). 텍스트 대비는 4.5:1 이상.
  - 가장 좁은 화면(320px)에서도 확인한다.
  - 넓은 화면(720px 이상 = `--content-max-width`, 태블릿·가로 모드)에서는 그림과 정보를 나란히 놓는다. 예: 지판 지도는 지판 왼쪽, 정보 카드 오른쪽.
  - 한글은 단어 단위로 줄바꿈한다(전역 `word-break: keep-all`).
  - 가로 스크롤 영역에는 넘길 수 있는 방향을 알려주는 표시(화살표)를 둔다. 예: `PositionPicker`.

## PWA / 브라우저 주의점

- AudioContext와 마이크는 반드시 사용자 입력(탭·클릭) 이벤트 안에서 시작한다(브라우저 자동재생 정책).
- iOS에서 Web Audio 소리는 무음 스위치를 켜면 나지 않는다. 소리를 내기 전에 `navigator.audioSession.type = 'playback'`으로 바꾼다(`wwwroot/js/tone.js`). 마이크를 함께 쓰는 튜너는 `'play-and-record'`를 쓰고, 그동안에는 `tone.js`가 값을 바꾸지 않는다. 메트로놈 등 소리를 내는 기능에 똑같이 적용한다.
- 마이크는 HTTPS(또는 localhost)에서만 동작한다. 실제 기기 테스트는 GitHub Pages 배포본으로 한다.
- 서비스 워커가 자산을 캐시하므로 배포 후 앱을 완전히 닫았다 열어야 새 버전이 반영된다.
- **로딩 화면:** `index.html`의 `.vivi-loader`(흰 바탕에 워드마크와 얇은 진행 막대)다.
  - Blazor가 `#app`을 렌더링하면 자동으로 사라진다.
  - 워드마크는 선으로 그린 SVG라 웹폰트 없이 보인다.
  - 진행률은 `--blazor-load-percentage`와 `--blazor-load-percentage-text` CSS 변수로만 표시한다(JS 없음).
  - `prefers-reduced-motion`이면 애니메이션을 멈춘다.
- **스크롤 구조:** `body`는 스크롤하지 않는다. `MainLayout`의 `.app-shell`이 화면을 채우고 `.app-main`만 스크롤하며, 탭바는 그 아래 칸이다(`position: fixed`를 쓰지 않는다. 모바일에서 스크롤·튕김 때 탭바가 밀리거나 사라진다).
  - 화면 아래에 계속 보여야 하는 것(지판 지도의 정보 카드)은 `.app-main` 안에서 `position: sticky; bottom`으로 붙인다. 가려지는 대상은 JS로 스크롤해 보이게 한다(`FingerboardMap.razor.js`).
  - 스크롤 위치를 다룰 때는 `window`가 아니라 `.app-main`을 기준으로 한다. 페이지를 옮기면 `@key`로 `.app-main`을 새로 만들어 맨 위에서 시작한다.
- `index.html`의 base 경로는 런타임 스크립트로 설정한다. 빌드 후 파일을 수정하면 서비스 워커의 무결성 해시가 깨진다.
