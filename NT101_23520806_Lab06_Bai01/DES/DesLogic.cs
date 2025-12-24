using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography; // Chỉ dùng RNGCryptoServiceProvider để sinh IV ngẫu nhiên

namespace Lab06_Encryption.Bai04
{
    public class DesLogic
    {
        #region DES Constants (Tables)
        // 1. Initial Permutation (IP)
        private static readonly int[] IP = {
            58, 50, 42, 34, 26, 18, 10, 2,
            60, 52, 44, 36, 28, 20, 12, 4,
            62, 54, 46, 38, 30, 22, 14, 6,
            64, 56, 48, 40, 32, 24, 16, 8,
            57, 49, 41, 33, 25, 17, 9, 1,
            59, 51, 43, 35, 27, 19, 11, 3,
            61, 53, 45, 37, 29, 21, 13, 5,
            63, 55, 47, 39, 31, 23, 15, 7
        };

        // 2. Final Permutation (IP-1)
        private static readonly int[] IP_INV = {
            40, 8, 48, 16, 56, 24, 64, 32,
            39, 7, 47, 15, 55, 23, 63, 31,
            38, 6, 46, 14, 54, 22, 62, 30,
            37, 5, 45, 13, 53, 21, 61, 29,
            36, 4, 44, 12, 52, 20, 60, 28,
            35, 3, 43, 11, 51, 19, 59, 27,
            34, 2, 42, 10, 50, 18, 58, 26,
            33, 1, 41, 9, 49, 17, 57, 25
        };

        // 3. Expansion P-box (E)
        private static readonly int[] E = {
            32, 1, 2, 3, 4, 5,
            4, 5, 6, 7, 8, 9,
            8, 9, 10, 11, 12, 13,
            12, 13, 14, 15, 16, 17,
            16, 17, 18, 19, 20, 21,
            20, 21, 22, 23, 24, 25,
            24, 25, 26, 27, 28, 29,
            28, 29, 30, 31, 32, 1
        };

        // 4. Permutation P (P)
        private static readonly int[] P = {
            16, 7, 20, 21,
            29, 12, 28, 17,
            1, 15, 23, 26,
            5, 18, 31, 10,
            2, 8, 24, 14,
            32, 27, 3, 9,
            19, 13, 30, 6,
            22, 11, 4, 25
        };

        // 5. S-Boxes (8 boxes, each 4x16)
        private static readonly int[,,] S_BOX = {
            { // S1
                {14, 4, 13, 1, 2, 15, 11, 8, 3, 10, 6, 12, 5, 9, 0, 7},
                {0, 15, 7, 4, 14, 2, 13, 1, 10, 6, 12, 11, 9, 5, 3, 8},
                {4, 1, 14, 8, 13, 6, 2, 11, 15, 12, 9, 7, 3, 10, 5, 0},
                {15, 12, 8, 2, 4, 9, 1, 7, 5, 11, 3, 14, 10, 0, 6, 13}
            },
            { // S2
                {15, 1, 8, 14, 6, 11, 3, 4, 9, 7, 2, 13, 12, 0, 5, 10},
                {3, 13, 4, 7, 15, 2, 8, 14, 12, 0, 1, 10, 6, 9, 11, 5},
                {0, 14, 7, 11, 10, 4, 13, 1, 5, 8, 12, 6, 9, 3, 2, 15},
                {13, 8, 10, 1, 3, 15, 4, 2, 11, 6, 7, 12, 0, 5, 14, 9}
            },
            { // S3
                {10, 0, 9, 14, 6, 3, 15, 5, 1, 13, 12, 7, 11, 4, 2, 8},
                {13, 7, 0, 9, 3, 4, 6, 10, 2, 8, 5, 14, 12, 11, 15, 1},
                {13, 6, 4, 9, 8, 15, 3, 0, 11, 1, 2, 12, 5, 10, 14, 7},
                {1, 10, 13, 0, 6, 9, 8, 7, 4, 15, 14, 3, 11, 5, 2, 12}
            },
            { // S4
                {7, 13, 14, 3, 0, 6, 9, 10, 1, 2, 8, 5, 11, 12, 4, 15},
                {13, 8, 11, 5, 6, 15, 0, 3, 4, 7, 2, 12, 1, 10, 14, 9},
                {10, 6, 9, 0, 12, 11, 7, 13, 15, 1, 3, 14, 5, 2, 8, 4},
                {3, 15, 0, 6, 10, 1, 13, 8, 9, 4, 5, 11, 12, 7, 2, 14}
            },
            { // S5
                {2, 12, 4, 1, 7, 10, 11, 6, 8, 5, 3, 15, 13, 0, 14, 9},
                {14, 11, 2, 12, 4, 7, 13, 1, 5, 0, 15, 10, 3, 9, 8, 6},
                {4, 2, 1, 11, 10, 13, 7, 8, 15, 9, 12, 5, 6, 3, 0, 14},
                {11, 8, 12, 7, 1, 14, 2, 13, 6, 15, 0, 9, 10, 4, 5, 3}
            },
            { // S6
                {12, 1, 10, 15, 9, 2, 6, 8, 0, 13, 3, 4, 14, 7, 5, 11},
                {10, 15, 4, 2, 7, 12, 9, 5, 6, 1, 13, 14, 0, 11, 3, 8},
                {9, 14, 15, 5, 2, 8, 12, 3, 7, 0, 4, 10, 1, 13, 11, 6},
                {4, 3, 2, 12, 9, 5, 15, 10, 11, 14, 1, 7, 6, 0, 8, 13}
            },
            { // S7
                {4, 11, 2, 14, 15, 0, 8, 13, 3, 12, 9, 7, 5, 10, 6, 1},
                {13, 0, 11, 7, 4, 9, 1, 10, 14, 3, 5, 12, 2, 15, 8, 6},
                {1, 4, 11, 13, 12, 3, 7, 14, 10, 15, 6, 8, 0, 5, 9, 2},
                {6, 11, 13, 8, 1, 4, 10, 7, 9, 5, 0, 15, 14, 2, 3, 12}
            },
            { // S8
                {13, 2, 8, 4, 6, 15, 11, 1, 10, 9, 3, 14, 5, 0, 12, 7},
                {1, 15, 13, 8, 10, 3, 7, 4, 12, 5, 6, 11, 0, 14, 9, 2},
                {7, 11, 4, 1, 9, 12, 14, 2, 0, 6, 10, 13, 15, 3, 5, 8},
                {2, 1, 14, 7, 4, 10, 8, 13, 15, 12, 9, 0, 3, 5, 6, 11}
            }
        };

        // Key Schedule Tables
        // PC-1 (64 -> 56 bits)
        private static readonly int[] PC1 = {
            57, 49, 41, 33, 25, 17, 9,
            1, 58, 50, 42, 34, 26, 18,
            10, 2, 59, 51, 43, 35, 27,
            19, 11, 3, 60, 52, 44, 36,
            63, 55, 47, 39, 31, 23, 15,
            7, 62, 54, 46, 38, 30, 22,
            14, 6, 61, 53, 45, 37, 29,
            21, 13, 5, 28, 20, 12, 4
        };

        // PC-2 (56 -> 48 bits)
        private static readonly int[] PC2 = {
            14, 17, 11, 24, 1, 5,
            3, 28, 15, 6, 21, 10,
            23, 19, 12, 4, 26, 8,
            16, 7, 27, 20, 13, 2,
            41, 52, 31, 37, 47, 55,
            30, 40, 51, 45, 33, 48,
            44, 49, 39, 56, 34, 53,
            46, 42, 50, 36, 29, 32
        };

        // Number of left shifts for each round
        private static readonly int[] SHIFTS = { 1, 1, 2, 2, 2, 2, 2, 2, 1, 2, 2, 2, 2, 2, 2, 1 };
        #endregion

        #region Helper Functions for Bit Manipulation
        // Chuyển byte array sang bit array (bool[])
        private static bool[] BytesToBits(byte[] bytes)
        {
            bool[] bits = new bool[bytes.Length * 8];
            for (int i = 0; i < bytes.Length; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    bits[i * 8 + j] = (bytes[i] & (1 << (7 - j))) != 0;
                }
            }
            return bits;
        }

        // Chuyển bit array sang byte array
        private static byte[] BitsToBytes(bool[] bits)
        {
            byte[] bytes = new byte[bits.Length / 8];
            for (int i = 0; i < bytes.Length; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (bits[i * 8 + j])
                    {
                        bytes[i] |= (byte)(1 << (7 - j));
                    }
                }
            }
            return bytes;
        }

        // Hoán vị bits theo bảng table (table chứa vị trí 1-based)
        private static bool[] Permute(bool[] input, int[] table)
        {
            bool[] output = new bool[table.Length];
            for (int i = 0; i < table.Length; i++)
            {
                output[i] = input[table[i] - 1]; // -1 vì table là 1-based
            }
            return output;
        }

        // Dịch trái vòng (Left Circular Shift)
        private static bool[] RotateLeft(bool[] input, int count)
        {
            bool[] output = new bool[input.Length];
            Array.Copy(input, count, output, 0, input.Length - count);
            Array.Copy(input, 0, output, input.Length - count, count);
            return output;
        }

        // XOR 2 mảng bits
        private static bool[] Xor(bool[] a, bool[] b)
        {
            bool[] result = new bool[a.Length];
            for (int i = 0; i < a.Length; i++) result[i] = a[i] ^ b[i];
            return result;
        }
        #endregion

        #region Core DES Functions
        // Tạo 16 khóa con (Subkeys)
        private static List<bool[]> GenerateSubKeys(byte[] keyBytes)
        {
            bool[] keyBits = BytesToBits(keyBytes);
            // PC-1: 64 bits -> 56 bits
            bool[] key56 = Permute(keyBits, PC1);

            // Chia đôi C và D
            bool[] C = new bool[28];
            bool[] D = new bool[28];
            Array.Copy(key56, 0, C, 0, 28);
            Array.Copy(key56, 28, D, 0, 28);

            List<bool[]> subKeys = new List<bool[]>();

            for (int i = 0; i < 16; i++)
            {
                C = RotateLeft(C, SHIFTS[i]);
                D = RotateLeft(D, SHIFTS[i]);

                // Ghép C và D
                bool[] CD = new bool[56];
                Array.Copy(C, 0, CD, 0, 28);
                Array.Copy(D, 0, CD, 28, 28);

                // PC-2: 56 bits -> 48 bits
                subKeys.Add(Permute(CD, PC2));
            }
            return subKeys;
        }

        // Hàm Feistel (f function)
        private static bool[] Feistel(bool[] R, bool[] K)
        {
            // Expansion: 32 -> 48
            bool[] er = Permute(R, E);
            // XOR với SubKey
            bool[] xor = Xor(er, K);

            // S-Box Substitution: 48 -> 32
            bool[] output = new bool[32];
            for (int i = 0; i < 8; i++) // 8 nhóm 6-bit
            {
                // Lấy 6 bit
                int row = (xor[i * 6] ? 2 : 0) + (xor[i * 6 + 5] ? 1 : 0);
                int col = (xor[i * 6 + 1] ? 8 : 0) + (xor[i * 6 + 2] ? 4 : 0) +
                          (xor[i * 6 + 3] ? 2 : 0) + (xor[i * 6 + 4] ? 1 : 0);

                int val = S_BOX[i, row, col]; // Giá trị 4-bit (0-15)

                // Chuyển val thành 4 bit
                for (int j = 0; j < 4; j++)
                {
                    output[i * 4 + j] = (val & (1 << (3 - j))) != 0;
                }
            }

            // Permutation P: 32 -> 32
            return Permute(output, P);
        }

        // Mã hóa 1 block 64-bit (8 bytes)
        private static byte[] ProcessBlock(byte[] blockBytes, List<bool[]> subKeys, bool isEncrypt)
        {
            bool[] block = BytesToBits(blockBytes);
            // Initial Permutation
            block = Permute(block, IP);

            // Chia L và R (32 bit mỗi bên)
            bool[] L = new bool[32];
            bool[] R = new bool[32];
            Array.Copy(block, 0, L, 0, 32);
            Array.Copy(block, 32, R, 0, 32);

            // 16 Vòng Feistel
            for (int i = 0; i < 16; i++)
            {
                bool[] prevL = L;
                bool[] prevR = R;

                // Nếu decrypt thì dùng key ngược lại
                bool[] key = isEncrypt ? subKeys[i] : subKeys[15 - i];

                L = prevR;
                R = Xor(prevL, Feistel(prevR, key));
            }

            // Đảo R L (Pre-output swap) -> R L
            bool[] RL = new bool[64];
            Array.Copy(R, 0, RL, 0, 32);
            Array.Copy(L, 0, RL, 32, 32);

            // Final Permutation
            RL = Permute(RL, IP_INV);

            return BitsToBytes(RL);
        }
        #endregion

        #region Padding & Mode Handling
        // PKCS#7 Padding
        private static byte[] AddPadding(byte[] input)
        {
            int paddingSize = 8 - (input.Length % 8);
            byte[] padded = new byte[input.Length + paddingSize];
            Array.Copy(input, padded, input.Length);
            for (int i = input.Length; i < padded.Length; i++)
            {
                padded[i] = (byte)paddingSize;
            }
            return padded;
        }

        private static byte[] RemovePadding(byte[] input)
        {
            if (input.Length == 0) return input;
            byte lastByte = input[input.Length - 1];
            int paddingSize = (int)lastByte;

            // Check hợp lệ
            if (paddingSize < 1 || paddingSize > 8 || paddingSize > input.Length)
                return input; // Padding lỗi hoặc không có, trả về nguyên gốc (hoặc throw exception)

            byte[] unpadded = new byte[input.Length - paddingSize];
            Array.Copy(input, unpadded, unpadded.Length);
            return unpadded;
        }

        public static byte[] GenerateRandomIV()
        {
            byte[] iv = new byte[8];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(iv);
            }
            return iv;
        }

        // Hàm chính: Encrypt
        public static byte[] Encrypt(byte[] plaintext, byte[] key, string mode, byte[] iv)
        {
            // 1. Padding
            byte[] paddedText = AddPadding(plaintext);

            // 2. Generate Subkeys
            var subKeys = GenerateSubKeys(key);

            List<byte> ciphertext = new List<byte>();
            byte[] previousBlock = iv != null ? (byte[])iv.Clone() : new byte[8];

            for (int i = 0; i < paddedText.Length; i += 8)
            {
                byte[] block = new byte[8];
                Array.Copy(paddedText, i, block, 0, 8);

                if (mode == "CBC")
                {
                    // XOR với IV hoặc ciphertext trước đó
                    for (int j = 0; j < 8; j++) block[j] ^= previousBlock[j];
                }

                // Encrypt Block
                byte[] encryptedBlock = ProcessBlock(block, subKeys, true);

                // Lưu kết quả
                ciphertext.AddRange(encryptedBlock);
                previousBlock = encryptedBlock; // Update cho CBC
            }

            return ciphertext.ToArray();
        }

        // Hàm chính: Decrypt
        public static byte[] Decrypt(byte[] ciphertext, byte[] key, string mode, byte[] iv)
        {
            var subKeys = GenerateSubKeys(key);
            List<byte> plaintext = new List<byte>();
            byte[] previousBlock = iv != null ? (byte[])iv.Clone() : new byte[8];

            for (int i = 0; i < ciphertext.Length; i += 8)
            {
                byte[] block = new byte[8];
                Array.Copy(ciphertext, i, block, 0, 8);

                // Decrypt Block
                byte[] decryptedBlock = ProcessBlock(block, subKeys, false);

                if (mode == "CBC")
                {
                    // XOR với IV hoặc ciphertext trước đó
                    for (int j = 0; j < 8; j++) decryptedBlock[j] ^= previousBlock[j];
                    previousBlock = block; // Lưu lại ciphertext gốc của block này cho vòng sau
                }

                plaintext.AddRange(decryptedBlock);
            }

            // Remove Padding
            return RemovePadding(plaintext.ToArray());
        }
        #endregion
    }
}