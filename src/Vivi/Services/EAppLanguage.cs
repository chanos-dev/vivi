namespace Vivi.Services;

/// <summary>화면 문구의 언어.</summary>
public enum EAppLanguage
{
    Korean,
    English,
}

public static class EAppLanguageExtensions
{
    /// <summary>HTML의 lang 값. 화면 읽기 프로그램이 이 값으로 읽는 언어를 고른다.</summary>
    public static string HtmlLang(this EAppLanguage language) => language == EAppLanguage.English ? "en" : "ko";

    /// <summary>기기 언어(<c>navigator.language</c>, 예: "ko-KR", "en-US")에 맞는 언어. 한국어가 아니면 영어다.</summary>
    public static EAppLanguage FromDevice(string? tag) =>
        tag is not null && tag.StartsWith("ko", StringComparison.OrdinalIgnoreCase) ? EAppLanguage.Korean : EAppLanguage.English;
}
