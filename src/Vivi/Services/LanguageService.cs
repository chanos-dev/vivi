using Microsoft.JSInterop;
using Vivi.Display;

namespace Vivi.Services;

/// <summary>
/// 화면 언어를 정한다. 설정에서 고른 언어가 있으면 그것을, 없으면 기기 언어를 따른다.
/// 문구는 <see cref="UiText.Current"/>에서 꺼내 쓴다. 언어가 바뀌면 <see cref="Changed"/>로 알려 화면을 새로 그리게 한다.
/// </summary>
public sealed class LanguageService(IJSRuntime js, SettingsService settings)
{
    private EAppLanguage device = EAppLanguage.Korean;

    public event Action? Changed;

    /// <summary>지금 화면에 쓰는 언어.</summary>
    public EAppLanguage Current { get; private set; } = EAppLanguage.Korean;

    /// <summary>설정에서 고른 언어. null이면 기기 언어를 따른다.</summary>
    public EAppLanguage? Choice => settings.Current.Language;

    /// <summary>첫 렌더링 전에 부른다. 설정을 먼저 불러온 뒤여야 한다.</summary>
    public async Task InitializeAsync()
    {
        try
        {
            device = EAppLanguageExtensions.FromDevice(await js.GetValueAsync<string?>("navigator.language"));
        }
        catch (JSException)
        {
            // 기기 언어를 못 읽으면 한국어로 둔다.
        }

        await ApplyAsync();
    }

    public async Task SetAsync(EAppLanguage? choice)
    {
        await settings.UpdateAsync(s => s with { Language = choice });
        await ApplyAsync();
        Changed?.Invoke();
    }

    private async Task ApplyAsync()
    {
        Current = Choice ?? device;
        UiText.Current = new UiText(Current);
        try
        {
            await js.SetValueAsync("document.documentElement.lang", Current.HtmlLang());
        }
        catch (JSException)
        {
        }
    }
}
