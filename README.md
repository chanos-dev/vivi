# Vivi 🎻

바이올린 연습 도우미: 포지션별 음 위치, 오선보 음 읽기와 운지 퀴즈, 튜너, 메트로놈, 음감 훈련, 롱톤(지속음) 판정 기능을 제공하는 Blazor WebAssembly PWA입니다.

## 실행

```bash
dotnet watch --project src/Vivi
```

## 배포

`main` 브랜치에 푸시하면 GitHub Actions가 테스트, 퍼블리시, GitHub Pages 배포를 수행합니다.
저장소 Settings → Pages → Source를 **GitHub Actions**로 설정해야 합니다.

모바일 브라우저로 접속한 뒤 **홈 화면에 추가**(또는 **앱 설치**)로 설치합니다.

## 라이선스 고지

오선보 기호(높은음자리표, 음표, 임시표)는 [Bravura](https://github.com/steinbergmedia/bravura) 폰트(© Steinberg Media Technologies GmbH, SIL Open Font License 1.1)의 글리프 윤곽을 SVG 패스로 옮겨 씁니다. 라이선스 전문: [`docs/licenses/Bravura-OFL.txt`](docs/licenses/Bravura-OFL.txt)

화면 서체는 앱에 함께 들어 있으며(`src/Vivi/wwwroot/fonts`, 필요한 글자만 추린 woff2), 모두 SIL Open Font License 1.1입니다.

- [Fredoka](https://github.com/hafontia/Fredoka-One) © The Fredoka Project Authors: [`docs/licenses/Fredoka-OFL.txt`](docs/licenses/Fredoka-OFL.txt)
- [Jua](https://fonts.google.com/specimen/Jua) © The Jua Project Authors: [`docs/licenses/Jua-OFL.txt`](docs/licenses/Jua-OFL.txt)
- [고운돋움](https://github.com/yangheeryu/Gowun-Dodum) © The Gowun Dodum Project Authors: [`docs/licenses/GowunDodum-OFL.txt`](docs/licenses/GowunDodum-OFL.txt)
