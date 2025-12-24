using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab06_Encryption.Bai03
{
    public class VigenereLogic
    {
        // Tần suất chuẩn tiếng Anh (A-Z)
        private static readonly double[] ENGLISH_FREQ = {
            0.08167, 0.01492, 0.02782, 0.04253, 0.12702, 0.02228, 0.02015,  // A-G
            0.06094, 0.06966, 0.00153, 0.00772, 0.04025, 0.02406, 0.06749,  // H-N
            0.07507, 0.01929, 0.00095, 0.05987, 0.06327, 0.09056, 0.02758,  // O-U
            0.00978, 0.02360, 0.00150, 0.01974, 0.00074                     // V-Z
        };

        // Lọc ký tự rác, chỉ giữ lại A-Z
        private static string CleanText(string input)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in input)
            {
                if (char.IsLetter(c)) sb.Append(char.ToUpper(c));
            }
            return sb.ToString();
        }

        // Tính chỉ số trùng khớp (Index of Coincidence - IC)
        // Công thức: IC = Sum(fi * (fi - 1)) / (N * (N - 1))
        private static double CalculateIC(string text)
        {
            int n = text.Length;
            if (n <= 1) return 0;

            int[] counts = new int[26];
            foreach (char c in text)
            {
                counts[c - 'A']++;
            }

            double sum = 0;
            for (int i = 0; i < 26; i++)
            {
                sum += counts[i] * (counts[i] - 1);
            }

            return sum / (n * (n - 1));
        }

        // Bước 1: Tìm độ dài khóa (Key Length) tốt nhất
        public static int FindKeyLength(string ciphertext)
        {
            string cleanText = CleanText(ciphertext);
            int bestLength = 1;
            double bestDiff = double.MaxValue;

            // Thử độ dài từ 1 đến 20 (giả định khóa không quá dài)
            for (int len = 1; len <= 20; len++)
            {
                double averageIC = 0;

                // Chia text thành các cột (Caesar subsets)
                for (int i = 0; i < len; i++)
                {
                    StringBuilder substring = new StringBuilder();
                    for (int j = i; j < cleanText.Length; j += len)
                    {
                        substring.Append(cleanText[j]);
                    }
                    averageIC += CalculateIC(substring.ToString());
                }

                averageIC /= len;

                // IC của tiếng Anh chuẩn là khoảng 0.065
                // IC của random text là khoảng 0.038
                // Ta tìm len nào có IC gần 0.065 nhất
                double diff = Math.Abs(averageIC - 0.065);
                if (diff < bestDiff)
                {
                    bestDiff = diff;
                    bestLength = len;
                }
            }
            return bestLength;
        }

        // Bước 2: Tìm khóa dựa trên độ dài đã biết
        public static string FindKey(string ciphertext, int keyLength)
        {
            string cleanText = CleanText(ciphertext);
            char[] key = new char[keyLength];

            for (int i = 0; i < keyLength; i++)
            {
                // Trích xuất chuỗi con thứ i (Column i)
                StringBuilder subText = new StringBuilder();
                for (int j = i; j < cleanText.Length; j += keyLength)
                {
                    subText.Append(cleanText[j]);
                }

                // Tìm ký tự Caesar shift tốt nhất cho cột này (Chi-squared statistic)
                key[i] = SolveCaesarShift(subText.ToString());
            }

            return new string(key);
        }

        // Helper: Giải mã Caesar cho 1 chuỗi con để tìm ký tự khóa đơn lẻ
        private static char SolveCaesarShift(string text)
        {
            int bestShift = 0;
            double minChiSquared = double.MaxValue;

            int n = text.Length;

            // Thử mọi dịch chuyển g (0-25)
            for (int shift = 0; shift < 26; shift++)
            {
                // Đếm tần suất sau khi dịch ngược
                int[] observed = new int[26];
                foreach (char c in text)
                {
                    int originalPos = c - 'A';
                    int decryptedPos = (originalPos - shift + 26) % 26;
                    observed[decryptedPos]++;
                }

                // Tính Chi-squared: Sum((Obs - Exp)^2 / Exp)
                double chiSquared = 0;
                for (int k = 0; k < 26; k++)
                {
                    double expected = ENGLISH_FREQ[k] * n;
                    double diff = observed[k] - expected;
                    chiSquared += (diff * diff) / expected;
                }

                if (chiSquared < minChiSquared)
                {
                    minChiSquared = chiSquared;
                    bestShift = shift;
                }
            }

            return (char)('A' + bestShift);
        }

        // Hàm giải mã cuối cùng
        public static string Decrypt(string ciphertext, string key)
        {
            StringBuilder plaintext = new StringBuilder();
            int keyIndex = 0;

            // Key thường được lặp lại, ta cần chuẩn hóa key về chữ hoa
            string upperKey = key.ToUpper();

            foreach (char c in ciphertext)
            {
                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';
                    int cIndex = char.ToUpper(c) - 'A';
                    int kIndex = upperKey[keyIndex % upperKey.Length] - 'A';

                    int pIndex = (cIndex - kIndex + 26) % 26;
                    plaintext.Append((char)(pIndex + offset));

                    keyIndex++;
                }
                else
                {
                    plaintext.Append(c);
                }
            }
            return plaintext.ToString();
        }
    }
}