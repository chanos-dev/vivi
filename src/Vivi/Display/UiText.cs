using System.Globalization;
using Vivi.Core.Music;
using Vivi.Core.Rhythm;
using Vivi.Services;

namespace Vivi.Display;

/// <summary>
/// 화면 문구 표. 문구마다 한국어와 영어를 나란히 적는다.
/// 숫자가 들어가 어순이 달라지는 문구("12센트 낮아요" / "12 cents flat")는 메서드로 둔다.
/// 컴포넌트는 <c>@T.…</c>(<see cref="Components.ViviComponentBase"/>)로, 그 밖의 코드는 <see cref="Current"/>로 쓴다.
/// </summary>
/// <remarks>
/// 영어 용어는 튜너·메트로놈·현악기 연습 앱이 흔히 쓰는 말을 따른다:
/// in tune / flat / sharp, cents, reference pitch, tap tempo, time signature, open string, 1st position.
/// </remarks>
public sealed class UiText(EAppLanguage language)
{
    private readonly bool en = language == EAppLanguage.English;

    /// <summary>지금 화면에 쓰는 문구. <see cref="LanguageService"/>가 바꾼다.</summary>
    public static UiText Current { get; set; } = new(EAppLanguage.Korean);

    public EAppLanguage Language => language;

    private string L(string ko, string english) => en ? english : ko;

    private static string Num(double value, string format = "0.#") => value.ToString(format, CultureInfo.InvariantCulture);

    /// <summary>영어 서수. 1st, 2nd, 3rd, 4th, 11th, 21st.</summary>
    public static string Ordinal(int n)
    {
        var suffix = (n % 100) is 11 or 12 or 13
            ? "th"
            : (n % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" };
        return $"{n}{suffix}";
    }

    private static string Plural(int n, string one, string many) => n == 1 ? $"{n} {one}" : $"{n} {many}";

    // ---- 공통 ----
    public string PageTitle(string page) => $"{page} · vivi";
    public string Home => L("홈", "Home");
    public string Settings => L("설정", "Settings");
    public string MainMenu => L("주요 메뉴", "Main menu");
    public string Playing => L("재생 중", "Playing");
    public string BackHome => L("홈으로", "Back to home");
    public string Close => L("닫기", "Close");
    public string Next => L("다음", "Next");
    public string Start => L("시작", "Start");
    public string Stop => L("멈추기", "Stop");
    public string Play => L("듣기", "Play");
    public string PlayAgain => L("다시 듣기", "Play again");
    public string Soon => L("준비 중", "Coming soon");
    public string SoonTitle => L("준비 중이에요", "Coming soon");
    public string RoadmapPhase(int phase) => L($"로드맵 {phase}단계", $"Roadmap phase {phase}");
    public string NotFoundTitle => L("페이지 없음", "Page not found");
    public string NotFoundHeading => L("페이지를 찾을 수 없어요", "We can't find that page");
    public string GoHome => L("홈으로 돌아가기", "Go back home");

    // ---- 홈 ----
    public string GroupNotes => L("지판 · 악보", "Fingerboard · Notation");
    public string GroupPitch => L("음정 · 리듬", "Intonation · Rhythm");
    public string Fingerboard => L("지판 지도", "Fingerboard Map");
    public string FingerboardDesc => L("포지션별 음 위치 보기", "See where the notes are in each position");
    public string NoteReading => L("음 읽기 퀴즈", "Note Reading Quiz");
    public string NoteReadingDesc => L("오선보의 음 이름 맞히기", "Name the note on the staff");
    public string FingeringQuiz => L("운지 퀴즈", "Fingering Quiz");
    public string FingeringQuizDesc => L("현 · 포지션 · 손가락 번호 맞히기", "Pick the string, position and finger");
    public string Tuner => L("튜너", "Tuner");
    public string TunerDesc => L("실시간 음 높이와 센트 편차", "Live pitch and how many cents off");
    public string LongTone => L("롱톤 판정", "Long Tones");
    public string LongToneDesc => L("보여 준 음을 짚어 3초간 정확히 켜기", "Hold the shown note in tune for 3 seconds");
    public string Metronome => L("메트로놈", "Metronome");
    public string MetronomeDesc => L("빠르기 · 박자 · 첫 박 강조", "Tempo · time signature · accent");
    public string EarTraining => L("음감 훈련", "Ear Training");
    public string EarTrainingDesc => L("짚은 자리의 소리 듣고 음 이름 맞히기", "Hear a fingered note and name it");

    // ---- 음악 용어 ----
    public string PositionName(int number) => L($"{number}포지션", $"{Ordinal(number)} position");
    public string StringName(EViolinString violinString) => L($"{violinString}현", $"{violinString} string");
    public string FingerName(int finger) => L($"{finger}번", $"{Ordinal(finger)} finger");
    public string OpenString(EViolinString violinString) => L($"{violinString}현 개방", $"Open {violinString} string");
    public string Open => L("개방", "Open");
    public string MajorSuffix => L("장조", " major");
    public string NoKeySignature => L("조표 없음", "No sharps or flats");
    public string Sharps(int count) => L($"샤프 {count}개", Plural(count, "sharp", "sharps"));
    public string Flats(int count) => L($"플랫 {count}개", Plural(count, "flat", "flats"));
    public string AccidentalName(EAccidental accidental) => accidental switch
    {
        EAccidental.Sharp => L("샵", "Sharp"),
        EAccidental.Flat => L("플랫", "Flat"),
        _ => L("내추럴", "Natural"),
    };

    public string TempoName(ETempoMarking marking) => marking switch
    {
        ETempoMarking.Largo => L("Largo · 아주 느리게", "Largo · very slow"),
        ETempoMarking.Larghetto => L("Larghetto · 느리게", "Larghetto · rather slow"),
        ETempoMarking.Adagio => L("Adagio · 느리고 차분하게", "Adagio · slow and calm"),
        ETempoMarking.Andante => L("Andante · 느긋한 걸음 빠르기", "Andante · walking pace"),
        ETempoMarking.Moderato => L("Moderato · 보통 빠르기", "Moderato · moderate"),
        ETempoMarking.Allegro => L("Allegro · 빠르게", "Allegro · fast"),
        _ => L("Presto · 아주 빠르게", "Presto · very fast"),
    };

    // ---- 단위 ----
    public string CentsSuffix => L("센트", " cents");
    public string CentsOff(int cents, bool low) => en
        ? $"{Plural(cents, "cent", "cents")} {(low ? "flat" : "sharp")}"
        : $"{cents}센트 {(low ? "낮아요" : "높아요")}";
    public string ScaleLow => L("낮음 −50센트", "Flat −50 cents");
    public string ScaleHigh => L("+50센트 높음", "+50 cents Sharp");
    public string Target => L("목표", "target");
    public string SecondsShort(int seconds) => L($"{seconds}초", $"{seconds} s");
    public string SecondsValue(double seconds) => L($"{Num(seconds, "0.0")}초", $"{Num(seconds, "0.0")} s");
    public string Times(int count) => L($"{count}번", $"{count}");

    // ---- 마이크 ----
    public string MicTitle => L("마이크로 소리를 들어요", "Listens through the microphone");
    public string MicBody1 => L("시작을 누르면 마이크를 켜요.", "Tap start to turn on the microphone.");
    public string MicBody2 => L("소리는 기기 안에서만 쓰고 저장하지 않아요.", "Sound stays on this device and is never saved.");
    public string MicStarting => L("마이크를 켜는 중…", "Turning on the microphone…");
    public string Waiting => L("소리를 기다리는 중이에요", "Listening…");
    public string MicDenied => L(
        "마이크 사용이 허용되지 않았어요. 브라우저나 기기 설정에서 마이크를 허용한 뒤 다시 눌러 주세요.",
        "Microphone access was not allowed. Allow the microphone in your browser or device settings, then tap again.");
    public string MicInsecure => L(
        "이 주소에서는 마이크를 쓸 수 없어요. 마이크는 HTTPS 주소에서만 동작해요.",
        "The microphone can't be used at this address. It only works over HTTPS.");
    public string MicUnavailable => L(
        "마이크를 찾지 못했어요. 마이크가 연결되어 있는지 확인해 주세요.",
        "No microphone was found. Check that one is connected.");
    public string MicLoad => L(
        "필요한 파일을 불러오지 못했어요. 잠시 뒤에 다시 눌러 주세요.",
        "A required file could not be loaded. Tap again in a moment.");
    public string MicBlocked => L("소리 입력을 시작하지 못했어요. 다시 눌러 주세요.", "Audio input could not start. Tap again.");
    public string TunerUnsupported => L("이 브라우저에서는 튜너를 쓸 수 없어요.", "The tuner doesn't work in this browser.");
    public string LongToneUnsupported => L("이 브라우저에서는 롱톤 판정을 쓸 수 없어요.", "Long tones don't work in this browser.");

    // ---- 튜너 ----
    public string TunerSubtitle(double a4Hz, int tolerance) => L(
        $"기준음 A4 = {Num(a4Hz)} Hz · 정확 구간 {tolerance}센트 이내",
        $"A4 = {Num(a4Hz)} Hz · in tune within {tolerance} cents");
    public string StartTuner => L("튜너 시작", "Start tuner");
    public string PitchSection => L("음정", "Pitch");
    public string InTune => L("정확해요", "In tune");
    public string SecondsAgo(int seconds) => L($"{seconds}초 전", $"{seconds} s ago");
    public string Now => L("지금", "now");
    public string ReferenceTones => L("기준음 듣기", "Reference tones");
    public string ReferenceToneOf(EViolinString violinString) => L($"{violinString}현 기준음", $"{violinString} string");
    public string PlayReferenceOf(EViolinString violinString) => L($"{violinString}현 기준음 듣기", $"Play the {violinString} string reference tone");

    // ---- 퀴즈 공통 ----
    public string StartRound(int count) => L($"{count}문제 시작", $"Start {count} questions");
    public string StartEndless => L("무한 모드 시작", "Start endless mode");
    public string Quit => L("그만하기", "Quit");
    public string FinishAndResults => L("끝내고 결과 보기", "Finish and see results");
    public string SeeResults => L("결과 보기", "See results");
    public string Check => L("확인", "Check");
    public string CorrectBang => L("정답!", "Correct!");
    public string AnswerIs => L("정답은", "The answer is");
    public string QuestionNote => L("문제 음표", "Question note");
    public string StaffNote(Pitch pitch) => L($"오선보 음표: {pitch}", $"Note on the staff: {pitch}");
    public string Staff => L("오선보", "Staff");
    public string WhatNote => L("이 음의 이름은?", "What is this note?");
    public string Accidental => L("임시표", "Accidental");
    public string NoteName => L("음 이름", "Note name");
    public string QuestionCount => L("문제 수", "Questions");
    public string QuestionsSuffix => L("문제", " questions");
    public string Questions(int count) => L($"{count}문제", Plural(count, "question", "questions"));
    public string Endless => L("무한", "Endless");
    public string EndlessHint => L("끝내기를 누를 때까지 계속 나와요.", "Questions keep coming until you finish.");
    public string RoundHint => L("한 판을 풀면 별로 결과를 알려드려요.", "Finish a round to see your result in stars.");
    public string ProgressOf(int total, int number) => L($"{total}문제 중 {number}번째", $"Question {number} of {total}");
    public string Progress => L("진행", "Progress");
    public string EndlessProgress(int number) => L($"무한 모드 {number}번째", $"Endless mode, question {number}");
    public string StreakOf(int streak) => L($"연속 정답 {streak}개", $"{streak} correct in a row");
    public string CorrectLabel => L("정답", "Correct");
    public string PassedLabel => L("통과", "Passed");
    public string RangeSection => L("출제 범위", "Question range");
    public string StringLabel => L("현", "String");
    public string StringsLabel => L("현", "Strings");
    public string StringsToInclude => L("출제할 현", "Strings to include");
    public string PositionLabel => L("포지션", "Position");
    public string From => L("부터", "From");
    public string To => L("까지", "To");
    public string LowerStartPosition => L("시작 포지션 낮추기", "Lower the starting position");
    public string RaiseStartPosition => L("시작 포지션 높이기", "Raise the starting position");
    public string LowerEndPosition => L("끝 포지션 낮추기", "Lower the ending position");
    public string RaiseEndPosition => L("끝 포지션 높이기", "Raise the ending position");
    public string OpenStringHint => L("1포지션을 포함하면 개방현도 나와요.", "Open strings are included when the range has 1st position.");
    public string IncludeAccidentals => L("임시표 포함", "Include accidentals");
    public string PossibleNotesBefore => L("나올 수 있는 음 ", "");
    public string PossibleNotesAfter => L("개", " possible notes");
    public string StarsOf(int stars) => L($"별 3개 중 {stars}개", $"{stars} of 3 stars");
    public string CorrectWord => L("정답", "correct");
    public string Accuracy => L("정답률", "Accuracy");
    public string BestStreak => L("최고 연속", "Best streak");
    public string NotesToReview => L("다시 볼 음", "Notes to review");
    public string TryAgain => L("다시 하기", "Try again");
    public string ChangeRange => L("범위 바꾸기", "Change range");
    public string Headline(int stars) => stars switch
    {
        3 => L("완벽해요!", "Perfect!"),
        2 => L("잘했어요!", "Well done!"),
        1 => L("좋아요, 조금만 더!", "Good, almost there!"),
        _ => L("한 번 더 해 볼까요?", "Want to try once more?"),
    };

    // ---- 운지 퀴즈 ----
    public string FingeringSetupHint => L(
        "같은 음을 내는 운지가 여러 개면 어느 것이든 정답이에요.",
        "If a note can be fingered more than one way, any of them is correct.");
    public string NotQuiteThisIs => L("아쉬워요. 이 음은", "Not quite. It's");
    public string WhereToPlay => L("어디서 짚을까요?", "Where do you play it?");
    public string PossibleFingerings => L("가능한 운지", "Possible fingerings");
    public string YouCanPlayItLikeThis => L("이렇게 짚을 수 있어요", "You can play it like this");
    public string MyAnswerBadge => L("내 답", "Yours");
    public string MyAnswer(string fingering) => L($"고른 답: {fingering}", $"Your answer: {fingering}");
    public string FingerLabel => L("손가락", "Finger");

    // ---- 지판 지도 ----
    public string FingerboardSubtitle => L("포지션을 고르고 손가락 자리를 눌러 보세요", "Pick a position and tap a finger spot");
    public string DotLabels => L("점 표시", "Dot labels");
    public string DotNumbers => L("번호", "Fingers");
    public string DotNames => L("음 이름", "Notes");
    public string SoundToggle => L("자리를 누르면 소리 내기", "Play a sound when a spot is tapped");
    public string SoundOn => L("소리 켬", "Sound on");
    public string SoundOff => L("소리 끔", "Sound off");
    public string LegendVariants => L("낮게·높게 짚는 자리", "Low and high placements");
    public string LegendOutOfKey(string keyName) => L($"{keyName}에 없는 자리", $"Not in {keyName}");
    public string SpotInfo => L("누른 자리 정보", "Selected spot");
    public string FingeringsForSpot => L("이 자리를 짚는 운지", "Fingerings for this spot");
    public string FingerboardHint => L(
        "손가락 자리나 현 이름을 누르면 음 이름과 주파수를 보여드려요.",
        "Tap a finger spot or a string name to see the note and its frequency.");
    public string ReachHigh => L(" (높게)", " (high)");
    public string ReachLow => L(" (낮게)", " (low)");
    public string OpenStringAria(EViolinString violinString, Pitch pitch) => L($"{violinString}현 개방현 {pitch}", $"Open {violinString} string, {pitch}");
    public string FingerPitch(int finger, Pitch pitch) => L($"{finger}번 손가락 {pitch}", $"{Ordinal(finger)} finger {pitch}");
    public string ChoosePosition => L("포지션 선택", "Choose a position");
    public string MoreLowerPositions => L("낮은 포지션 더 보기", "Show lower positions");
    public string MoreHigherPositions => L("높은 포지션 더 보기", "Show higher positions");

    // ---- 조표 ----
    public string KeyLabel => L("조표", "Key");
    public string KeyAria(string description) => L($"조표: {description}", $"Key signature: {description}");
    public string KeyOrderNote => L("번호 순서대로 붙어요", "Added in numbered order");
    public string KeyOrderPrefix(EAccidental kind) => kind == EAccidental.Sharp ? L("샤프", "Order of sharps") : L("플랫", "Order of flats");
    public string KeyOrderSuffix(EAccidental kind) => en ? string.Empty : kind == EAccidental.Sharp ? "가 붙는 순서" : "이 붙는 순서";
    public string KeyExplain(EAccidental kind, int count, string letters) => en
        ? $"{(kind == EAccidental.Sharp ? "sharps" : "flats")} on the first {count} ({letters})"
        : $"앞에서 {count}개({letters})에 {(kind == EAccidental.Sharp ? "샤프" : "플랫")}";
    public string CountSuffix => L("개", "");

    // ---- 설정 ----
    public string ReferencePitch => L("기준음 (A4)", "Reference pitch (A4)");
    public string ReferencePitchHint => L(
        "튜너, 롱톤 판정, 음감 훈련이 이 값을 기준으로 동작합니다.",
        "The tuner, long tones and ear training all use this pitch.");
    public string LowerHz => L("1 Hz 낮추기", "Lower by 1 Hz");
    public string RaiseHz => L("1 Hz 높이기", "Raise by 1 Hz");
    public string ToleranceTitle => L("튜너 정확 구간", "In-tune range");
    public string ToleranceHint => L(
        "목표 음에서 이만큼 벗어나도 정확으로 봐요. 숫자가 작을수록 엄격해요.",
        "A note this close to the target counts as in tune. Smaller is stricter.");
    public string LanguageTitle => L("언어", "Language");
    public string LanguageHint => L("기기 언어를 따르거나 직접 고를 수 있어요.", "Follow the device language or pick one.");
    public string LanguageDevice => L("기기 설정", "Device");

    // ---- 메트로놈 ----
    public string BeatsAndTempo => L("박과 빠르기", "Beats and tempo");
    public string SignatureAria(string signature, int beats) => L($"{signature} 박자, 한 마디에 {beats}박", $"{signature} time, {Plural(beats, "beat", "beats")} per bar");
    public string TempoInput => L("빠르기 (BPM). 눌러서 직접 입력", "Tempo (BPM). Tap to type a value");
    public string TempoControls => L("빠르기 조절", "Tempo controls");
    public string Slower => L("1 BPM 느리게", "Slower by 1 BPM");
    public string Faster => L("1 BPM 빠르게", "Faster by 1 BPM");
    public string TempoBpm => L("빠르기 (BPM)", "Tempo (BPM)");
    public string TapTempo => L("두드려서 빠르기 맞추기", "Tap tempo");
    public string KeepTapping => L("박에 맞춰 계속 두드리세요", "Keep tapping on the beat");
    public string Taps(int taps, int bpm) => L($"{taps}번 두드림 · {bpm} BPM", $"{Plural(taps, "tap", "taps")} · {bpm} BPM");
    public string SignatureAndAccent => L("박자와 강박", "Time signature and accent");
    public string TimeSignature => L("박자", "Time signature");
    public string AccentTitle => L("첫 박 강조", "Accent first beat");
    public string AccentHintOn => L("첫 박을 더 높은 소리로 내요", "The first beat sounds higher");
    public string AccentHintNone => L("1/4은 모든 박이 같은 소리예요", "In 1/4 every beat sounds the same");
    public string SoundFailed => L("소리를 시작하지 못했어요. 다시 눌러 주세요.", "The sound could not start. Tap again.");
    public string KeepsPlaying => L("다른 화면으로 옮겨도 계속 울려요.", "It keeps playing on other screens.");

    // ---- 롱톤 판정 ----
    public string LongToneSubtitle => L("보여 준 음을 짚어 3초 동안 정확히 켜기", "Hold the shown note in tune for 3 seconds");
    public string LongToneRoundHint => L(
        "한 판을 마치면 통과한 수와 오래 걸린 음을 알려드려요.",
        "After a round you'll see how many you passed and which notes took longest.");
    public string HoldTime => L("유지 시간", "Hold time");
    public string ToleranceLabel => L("정확 구간", "In-tune range");
    public string LongToneSetupHint => L(
        "정확 구간을 벗어나면 0부터 다시 세요. 마이크 소리는 기기 안에서만 쓰고 저장하지 않아요.",
        "Leaving the in-tune range restarts the count. Microphone sound stays on this device and is never saved.");
    public string FinishedCount(int count) => L($"{count}문제를 마쳤어요", $"{Plural(count, "question", "questions")} done");
    public string Skipped => L("건너뜀", "Skipped");
    public string AverageTime => L("평균 걸린 시간", "Average time");
    public string Restarts => L("다시 센 횟수", "Restarts");
    public string SlowestNotes => L("오래 걸린 음", "Notes that took longest");
    public string AttemptSummary(double seconds, int restarts) => L(
        $"{SecondsValue(seconds)} · 다시 {restarts}번",
        $"{SecondsValue(seconds)} · {Plural(restarts, "restart", "restarts")}");
    public string OnceMore => L("한 번 더", "Once more");
    public string PlayAt(Fingering fingering) => fingering.IsOpenString
        ? L($"{fingering.String}현 개방에서 켜세요", $"Play the open {fingering.String} string")
        : L(
            $"{fingering.String}현 · {PositionName(fingering.Position!.Value.Number)}에서 켜세요",
            $"Play on the {fingering.String} string · {PositionName(fingering.Position!.Value.Number)}");
    public string Judgement => L("판정", "Status");
    public string PlayThisNote => L("이 음을 켜 보세요", "Play this note");
    public string InTuneKeepHolding => L("정확해요. 그대로 유지하세요", "In tune. Keep holding");
    public string HoldFor(int seconds) => L($"{seconds}초 유지", $"Hold for {seconds} s");
    public string CountingAgain => L("벗어나서 다시 세요", "Drifted, counting again");
    public string TimeTaken => L("걸린 시간", "Time");
    public string FingeringSection => L("운지", "Fingering");
    public string HowToFinger => L("이렇게 짚어요", "How to finger it");
    public string NextNote => L("다음 음", "Next note");
    public string ShowFingering => L("운지 보기", "Show fingering");
    public string HideFingering => L("운지 숨기기", "Hide fingering");
    public string Skip => L("건너뛰기", "Skip");

    /// <summary>목표와 다른 음이 들릴 때의 안내. 음수면 들리는 음이 목표보다 낮다.</summary>
    public string OffBy(int semitonesOff)
    {
        var low = semitonesOff < 0;
        var distance = Math.Abs(semitonesOff) switch
        {
            1 => L("반음", "A half step"),
            2 => L("온음", "A whole step"),
            12 => L("한 옥타브", "An octave"),
            _ => null,
        };

        if (distance is null)
        {
            return low
                ? L("목표보다 많이 낮은 음이에요", "Much too low")
                : L("목표보다 많이 높은 음이에요", "Much too high");
        }

        return low
            ? L($"{distance} 낮아요. 조금 올려 보세요", $"{distance} too low. Move up a little")
            : L($"{distance} 높아요. 조금 낮춰 보세요", $"{distance} too high. Move down a little");
    }

    // ---- 음감 훈련 ----
    public string EarSubtitle => L("짚은 자리의 소리를 듣고 음 이름 맞히기", "Hear a fingered note and name it");
    public string ReferenceTone => L("기준음 듣기", "Reference tone");
    public string ReferenceToneHint => L(
        "문제 음을 짚는 현의 개방현 소리를 들어 비교할 수 있어요.",
        "Compare with the open string the note is played on.");
    public string NeedTwoNotes => L(
        "고를 음이 둘 이상 있어야 해요. 범위를 넓혀 주세요.",
        "You need at least two notes to choose from. Widen the range.");
    public string AnswerSection => L("정답", "Answer");
    public string QuestionSection => L("문제", "Question");
    public string CorrectDot => L("맞았어요.", "Correct.");
    public string NotQuiteAnswerIs => L("아쉬워요. 정답은", "Not quite. It's");
    public string AnswerWord => L("정답", "Answer");
    public string ChosenWord => L("고른", "Yours");
    public string PlayQuestion => L("문제 음 듣기", "Play the note");
    public string PlayQuestionHint => L("몇 번이든 다시 들을 수 있어요", "Listen as many times as you like");
    public string WhichNote => L("어떤 음인가요?", "Which note is it?");
    public string YourAnswer => L("고른 답", "Your answer");
}
