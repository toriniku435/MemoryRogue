using System.Text;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 文字列を先頭から順に確定させ、残りを記号で埋める「デコード」の見た目を作る。
    /// 空白は記号にしない（語の切れ目が最後まで見えるように）。
    /// </summary>
    public static class TextScrambleHelper
    {
        // 幅の見た目が大きく変わらないよう、全角でそろえる
        public const string DefaultCharacters = "■□◆◇＃＊％＆０１アイウエオカキクケコサシスセソ";

        public static string Decode(
            string message,
            float progress,
            StringBuilder builder,
            string characters = DefaultCharacters,
            MotionRandom random = null)
        {
            if (progress >= 1f) return message;
            random ??= MotionRandom.Shared;

            int revealed = (int)(message.Length * (progress < 0f ? 0f : progress));
            builder.Clear();
            builder.Append(message, 0, revealed);
            for (int i = revealed; i < message.Length; i++)
            {
                builder.Append(char.IsWhiteSpace(message[i])
                    ? message[i]
                    : characters[random.Range(0, characters.Length)]);
            }
            return builder.ToString();
        }

        // locked 文字目より後ろは step ごとに入れ替わる（空白も記号にする）
        public static string DecodeLocked(
            string text,
            int locked,
            int step,
            string characters,
            StringBuilder builder,
            MotionRandom random = null)
        {
            random ??= MotionRandom.Shared;
            builder.Clear();
            for (int i = 0; i < text.Length; i++)
            {
                if (i < locked)
                {
                    builder.Append(text[i]);
                    continue;
                }
                int index = (step * 7 + i * 13 + random.Range(0, characters.Length)) % characters.Length;
                builder.Append(characters[index]);
            }
            return builder.ToString();
        }
    }
}
