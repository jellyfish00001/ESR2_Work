using System;
using System.IO;
using PdfSharpCore.Fonts;

namespace ERS.Pdf
{
    /// <summary>
    /// PdfSharpCore 全域字型解析器（GlobalFontSettings.FontResolver 只能設定一次，故全站共用此單例）。
    /// PdfSharpCore 不支援 TTC，中文字型必須是單一 TTF。
    /// </summary>
    public sealed class PdfFontResolver : IFontResolver
    {
        public const string DejaVuFamily = "DejaVuSans";
        public const string CjkFamily = "KaiU";

        private const string DejaVuFace = DejaVuFamily + "#";
        private const string CjkFace = CjkFamily + "#";

        private static readonly object _lock = new object();
        private static bool _registered;

        private static readonly Lazy<byte[]> _cjkBytes = new Lazy<byte[]>(() =>
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Fonts", "kaiu.ttf");
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("CJK font file was not found.", path);
            }

            return File.ReadAllBytes(path);
        });

        private PdfFontResolver() { }

        public static void EnsureRegistered()
        {
            if (_registered)
            {
                return;
            }

            lock (_lock)
            {
                if (_registered)
                {
                    return;
                }

                GlobalFontSettings.FontResolver = new PdfFontResolver();
                _registered = true;
            }
        }

        public string DefaultFontName => DejaVuFamily;

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            if (string.Equals(familyName, CjkFamily, StringComparison.OrdinalIgnoreCase))
            {
                return new FontResolverInfo(CjkFace);
            }

            // 沿用發票功能原行為：未知字型一律回退 DejaVuSans
            return new FontResolverInfo(DejaVuFace);
        }

        public byte[] GetFont(string faceName)
        {
            switch (faceName)
            {
                case CjkFace:
                    return _cjkBytes.Value;
                case DejaVuFace:
                    return ERS.Common.DejaVuSansFont.FontBytes;
                default:
                    return null;
            }
        }
    }
}
