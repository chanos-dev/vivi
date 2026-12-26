using Microsoft.JSInterop;
using Vivi.Core.Rhythm;

namespace Vivi.Services;

/// <summary>
/// 메트로놈. 화면을 옮겨도 계속 울려야 하므로 페이지가 아니라 앱 전역 서비스가 상태를 갖는다.
/// 박을 맞춰 울리는 일은 <c>wwwroot/js/metronome.js</c>(Web Audio)가 하고, 여기서는 켜고 끄기와 설정만 넘긴다.
/// </summary>
public sealed class MetronomeService(IJSRuntime js, SettingsService settings)
{
    private IJSObjectReference? module;
    private int moduleRetries;

    public bool IsRunning { get; private set; }

    public int Bpm { get; private set; } = Tempo.Clamp(settings.Current.MetronomeBpm);

    public TimeSignature Signature { get; private set; } = TimeSignature.FromKey(settings.Current.MetronomeSignature);

    public bool AccentFirst { get; private set; } = settings.Current.MetronomeAccent;

    /// <summary>켜짐·꺼짐이나 설정이 바뀌었다. 탭바의 재생 중 표시와 메트로놈 화면이 듣는다.</summary>
    public event Action? Changed;

    /// <summary>
    /// 메트로놈 화면이 열릴 때 부른다. 스크립트를 미리 받아 화면을 누르는 순간 소리를 낼 준비를 하게 하고
    /// (브라우저는 사용자 입력 안에서만 소리를 시작하게 한다), 울리는 박을 표시할 박 칸을 넘긴다.
    /// </summary>
    /// <returns>스크립트를 받지 못했으면 false. 다음 렌더링이나 시작을 누를 때 다시 시도한다.</returns>
    public async Task<bool> AttachAsync(Microsoft.AspNetCore.Components.ElementReference beats)
    {
        try
        {
            var metronome = await GetModuleAsync();
            await metronome.InvokeVoidAsync("arm");
            await metronome.InvokeVoidAsync("showBeats", beats);
            return true;
        }
        catch (JSException)
        {
            return false;
        }
    }

    /// <summary>메트로놈 화면을 떠날 때 부른다. 울리는 중이면 계속 울린다.</summary>
    public async Task DetachAsync()
    {
        if (module is null)
        {
            return;
        }

        try
        {
            await module.InvokeVoidAsync("disarm");
            await module.InvokeVoidAsync("hideBeats");
        }
        catch (JSException)
        {
        }
    }

    /// <summary>울리기 시작한다. 소리를 시작하지 못하면 false.</summary>
    public async Task<bool> StartAsync()
    {
        try
        {
            IsRunning = await (await GetModuleAsync()).InvokeAsync<bool>("start", Bpm, Levels());
        }
        catch (JSException)
        {
            IsRunning = false;
        }

        Changed?.Invoke();
        return IsRunning;
    }

    public async Task StopAsync()
    {
        IsRunning = false;
        Changed?.Invoke();
        if (module is null)
        {
            return;
        }

        try
        {
            await module.InvokeVoidAsync("stop");
        }
        catch (JSException)
        {
        }
    }

    /// <param name="save">false면 저장하지 않는다(막대를 끄는 동안). 손을 떼면 true로 한 번 더 부른다.</param>
    public async Task SetBpmAsync(int bpm, bool save = true)
    {
        Bpm = Tempo.Clamp(bpm);
        await ApplyAsync();
        if (save && settings.Current.MetronomeBpm != Bpm)
        {
            await settings.UpdateAsync(s => s with { MetronomeBpm = Bpm });
        }

        Changed?.Invoke();
    }

    public async Task SetSignatureAsync(TimeSignature signature)
    {
        Signature = TimeSignature.FromKey(signature.Key);
        await ApplyAsync();
        await settings.UpdateAsync(s => s with { MetronomeSignature = Signature.Key });
        Changed?.Invoke();
    }

    public async Task SetAccentFirstAsync(bool accentFirst)
    {
        AccentFirst = accentFirst;
        await ApplyAsync();
        await settings.UpdateAsync(s => s with { MetronomeAccent = accentFirst });
        Changed?.Invoke();
    }

    /// <summary>박마다 세기를 숫자로(0 보통, 1 중간, 2 강박). JS가 이 값으로 소리 높이를 고른다.</summary>
    private int[] Levels() => Signature.Pattern(AccentFirst).Select(a => (int)a).ToArray();

    private async Task ApplyAsync()
    {
        if (module is null)
        {
            return;
        }

        try
        {
            await module.InvokeVoidAsync("configure", Bpm, Levels());
        }
        catch (JSException)
        {
        }
    }

    private async Task<IJSObjectReference> GetModuleAsync()
    {
        if (module is not null)
        {
            return module;
        }

        // 브라우저는 한 번 실패한 모듈 주소를 기억해 같은 주소로는 다시 받지 않는다. 다시 시도할 때는 주소 뒤에 값을 붙인다.
        var path = "./js/metronome.js" + (moduleRetries > 0 ? $"?retry={moduleRetries}" : null);
        try
        {
            return module = await js.InvokeAsync<IJSObjectReference>("import", path);
        }
        catch (JSException)
        {
            moduleRetries++;
            throw;
        }
    }
}
