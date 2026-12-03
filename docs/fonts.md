# 서체 파일

앱은 서체를 CDN에서 받지 않고 `src/Vivi/wwwroot/fonts/`의 woff2 파일을 쓴다. 서비스 워커가 설치할 때 함께 캐시하므로 네트워크 없이도 같은 서체로 보인다.

| 파일 | 원본 | 넣은 글자 |
|---|---|---|
| `Fredoka.woff2` | Fredoka 가변 서체(너비 100 고정, 굵기 400~700) | 기본 라틴, 라틴-1, 문장부호 |
| `Jua.woff2` | Jua Regular | 기본 라틴, 라틴-1, 문장부호, 한글(서체가 가진 2,367자) |
| `GowunDodum.woff2` | 고운돋움 Regular | 기본 라틴, 라틴-1, 문장부호, 한글 11,172자 |

원본은 [google/fonts](https://github.com/google/fonts)의 `ofl/fredoka`, `ofl/jua`, `ofl/gowundodum`이고 모두 SIL OFL 1.1이다(`docs/licenses/`).

## 다시 만들기

`fonttools`와 `brotli`가 필요하다(`pip install fonttools brotli`).

```bash
KO="U+0020-007E,U+00A0-00FF,U+2010-2027,U+2030-203B,U+20A9,U+2190-2193,U+2212,U+00D7,U+3000-3003,U+3008-3011,U+3131-318E,U+AC00-D7A3,U+FF01-FF5E"
pyftsubset Jua-Regular.ttf --unicodes="$KO" --flavor=woff2 --layout-features='*' --output-file=Jua.woff2
pyftsubset GowunDodum-Regular.ttf --unicodes="$KO" --flavor=woff2 --layout-features='*' --output-file=GowunDodum.woff2

fonttools varLib.instancer "Fredoka[wdth,wght].ttf" wdth=100 -o Fredoka-wght.ttf
pyftsubset Fredoka-wght.ttf --unicodes="U+0020-007E,U+00A0-00FF,U+2010-2027,U+2212,U+00D7" \
    --flavor=woff2 --layout-features='*' --output-file=Fredoka.woff2
```

화면에 새 기호를 쓰게 되면 위 범위에 들어 있는지 확인한다. 없는 글자는 기기 기본 서체로 보인다.
