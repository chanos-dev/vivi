# Pretendard 가변 서체에서 앱이 쓰는 글자만 추려 woff2로 만든다.
# 사용: python subset.py PretendardVariable.ttf <앱 소스 폴더> <출력 woff2>
import sys, pathlib
from fontTools import subset
from fontTools.ttLib import TTFont
src, app, out = sys.argv[1:4]
cps = set(range(0x20, 0x7F)) | set(range(0xA0, 0x100)) | set(range(0x2010, 0x2028)) | set(range(0x2030, 0x203C))
cps |= {0x20A9, 0x2190, 0x2191, 0x2192, 0x2193, 0x2212, 0x00D7, 0x221E} | set(range(0x3131, 0x318F))
# 자주 쓰는 한글 2,350자(KS X 1001)
for cp in range(0xAC00, 0xD7A4):
    try:
        if len(chr(cp).encode('euc_kr')) == 2:  # 2바이트로 적히는 것만 KS X 1001의 완성형 글자다
            cps.add(cp)
    except UnicodeEncodeError:
        pass
# 앱 소스에 실제로 나오는 글자는 빠짐없이 넣는다.
extra = 0
for p in pathlib.Path(app).rglob('*'):
    if p.suffix in ('.razor', '.cs', '.html', '.css', '.js', '.webmanifest') and 'bin' not in p.parts and 'obj' not in p.parts:
        for ch in p.read_text(encoding='utf-8', errors='ignore'):
            if ord(ch) > 0x7F and ord(ch) not in cps:
                cps.add(ord(ch)); extra += 1
opts = subset.Options(); opts.flavor = 'woff2'; opts.layout_features = ['*']; opts.name_IDs = ['*']; opts.notdef_outline = True
font = TTFont(src)
s = subset.Subsetter(opts); s.populate(unicodes=sorted(cps)); s.subset(font)
# 원본 이름(Pretendard)은 예약되어 있어 추린 파일에는 다른 이름을 쓴다(OFL의 Reserved Font Name).
for rec in font['name'].names:
    if rec.nameID in (1, 3, 4, 6, 16, 25):
        rec.string = rec.toUnicode().replace('Pretendard Variable', 'Vivi Sans').replace('PretendardVariable', 'ViviSans').replace('Pretendard', 'Vivi Sans')
font.flavor = 'woff2'; font.save(out)
print('glyph codepoints', len(cps), 'extra from source', extra)
