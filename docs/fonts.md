# 서체 파일

앱은 서체를 CDN에서 받지 않고 `src/Vivi/wwwroot/fonts/ViviSans.woff2` 하나를 쓴다. 서비스 워커가 설치할 때 함께 캐시하므로 네트워크 없이도 같은 서체로 보인다.

| 파일 | 원본 | 넣은 글자 |
|---|---|---|
| `ViviSans.woff2` | Pretendard 가변 서체(굵기 45~930) | 기본 라틴, 라틴-1, 문장부호, 화살표, 한글 자모, 자주 쓰는 한글 2,350자(KS X 1001), 앱 소스에 나오는 그 밖의 글자 |

원본은 [orioncactus/pretendard](https://github.com/orioncactus/pretendard)의 `packages/pretendard/dist/public/variable/PretendardVariable.ttf`이고 SIL OFL 1.1이다(`docs/licenses/Pretendard-OFL.txt`).
"Pretendard"는 예약된 이름(Reserved Font Name)이라, 글자를 추린 파일은 안의 이름과 CSS의 `font-family`를 "Vivi Sans"로 쓴다.

## 다시 만들기

`fonttools`와 `brotli`가 필요하다(`pip install fonttools brotli`).

```bash
python tools/subset-font.py PretendardVariable.ttf src src/Vivi/wwwroot/fonts/ViviSans.woff2
```

스크립트는 `src` 아래의 `.razor`, `.cs`, `.html`, `.css`, `.js` 파일을 읽어, 2,350자에 없는 글자가 화면 문구에 있으면 함께 넣는다.
그래서 **화면 문구에 드문 한글을 새로 썼다면 다시 만들어야 한다.** 없는 글자는 기기 기본 서체로 보인다.

♯와 ♭은 서체에 없다. 음 이름의 임시표는 `<AccidentalMark />`가 SVG로 그린다.
