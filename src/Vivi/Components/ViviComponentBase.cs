using Microsoft.AspNetCore.Components;
using Vivi.Display;

namespace Vivi.Components;

/// <summary>
/// 모든 컴포넌트의 바탕(<c>_Imports.razor</c>의 <c>@inherits</c>). 화면 문구를 <c>@T.…</c>로 꺼내 쓰게 한다.
/// </summary>
public abstract class ViviComponentBase : ComponentBase
{
    /// <summary>지금 언어의 화면 문구.</summary>
    protected static UiText T => UiText.Current;
}
