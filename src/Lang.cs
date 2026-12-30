using System.Collections.Generic;

namespace PocketCalc
{
    public enum Language { English, Chinese, Turkish }

    // The window's own texts; the English text is the key. Item names are the game's.
    public static class Lang
    {
        public static Language Current = Language.English;

        // English -> { Chinese, Turkish }
        static readonly Dictionary<string, string[]> texts = new Dictionary<string, string[]>
        {
            ["Calculator"] = new[] { "计算器", "Hesap makinesi" },
            ["Clear (Del)"] = new[] { "清除 (Del)", "Temizle (Del)" },
            ["Back"] = new[] { "退格", "Sil" },
            ["Cannot divide by zero"] = new[] { "不能除以零", "Sıfıra bölünemez" },
            ["Invalid expression"] = new[] { "表达式无效", "Geçersiz işlem" },
            ["Result too large"] = new[] { "结果过大", "Sonuç çok büyük" },
        };

        public static string T(string english)
        {
            int idx = (int)Current - 1;
            return idx >= 0 && texts.TryGetValue(english, out var t) && idx < t.Length ? t[idx] : english;
        }

        public static string F(string english, params object[] args) => string.Format(System.Globalization.CultureInfo.InvariantCulture, T(english), args);

        public static IEnumerable<KeyValuePair<string, string[]>> All => texts;
    }
}
