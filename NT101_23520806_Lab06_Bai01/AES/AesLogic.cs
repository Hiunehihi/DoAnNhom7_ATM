using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Lab06_Encryption.Bai05
{
    public class AesLogic
    {
        #region AES Constants (S-Box, Rcon)
        // S-Box chuẩn của AES
        private static readonly byte[] SBOX = {
            0x63, 0x7c, 0x77, 0x7b, 0xf2, 0x6b, 0x6f, 0xc5, 0x30, 0x01, 0x67, 0x2b, 0xfe, 0xd7, 0xab, 0x76,
            0xca, 0x82, 0xc9, 0x7d, 0xfa, 0x59, 0x47, 0xf0, 0xad, 0xd4, 0xa2, 0xaf, 0x9c, 0xa4, 0x72, 0xc0,
            0xb7, 0xfd, 0x93, 0x26, 0x36, 0x3f, 0xf7, 0xcc, 0x34, 0xa5, 0xe5, 0xf1, 0x71, 0xd8, 0x31, 0x15,
            0x04, 0xc7, 0x23, 0xc3, 0x18, 0x96, 0x05, 0x9a, 0x07, 0x12, 0x80, 0xe2, 0xeb, 0x27, 0xb2, 0x75,
            0x09, 0x83, 0x2c, 0x1a, 0x1b, 0x6e, 0x5a, 0xa0, 0x52, 0x3b, 0xd6, 0xb3, 0x29, 0xe3, 0x2f, 0x84,
            0x53, 0xd1, 0x00, 0xed, 0x20, 0xfc, 0xb1, 0x5b, 0x6a, 0xcb, 0xbe, 0x39, 0x4a, 0x4c, 0x58, 0xcf,
            0xd0, 0xef, 0xaa, 0xfb, 0x43, 0x4d, 0x33, 0x85, 0x45, 0xf9, 0x02, 0x7f, 0x50, 0x3c, 0x9f, 0xa8,
            0x51, 0xa3, 0x40, 0x8f, 0x92, 0x9d, 0x38, 0xf5, 0xbc, 0xb6, 0xda, 0x21, 0x10, 0xff, 0xf3, 0xd2,
            0xcd, 0x0c, 0x13, 0xec, 0x5f, 0x97, 0x44, 0x17, 0xc4, 0xa7, 0x7e, 0x3d, 0x64, 0x5d, 0x19, 0x73,
            0x60, 0x81, 0x4f, 0xdc, 0x22, 0x2a, 0x90, 0x88, 0x46, 0xee, 0xb8, 0x14, 0xde, 0x5e, 0x0b, 0xdb,
            0xe0, 0x32, 0x3a, 0x0a, 0x49, 0x06, 0x24, 0x5c, 0xc2, 0xd3, 0xac, 0x62, 0x91, 0x95, 0xe4, 0x79,
            0xe7, 0xc8, 0x37, 0x6d, 0x8d, 0xd5, 0x4e, 0xa9, 0x6c, 0x56, 0xf4, 0xea, 0x65, 0x7a, 0xae, 0x08,
            0xba, 0x78, 0x25, 0x2e, 0x1c, 0xa6, 0xb4, 0xc6, 0xe8, 0xdd, 0x74, 0x1f, 0x4b, 0xbd, 0x8b, 0x8a,
            0x70, 0x3e, 0xb5, 0x66, 0x48, 0x03, 0xf6, 0x0e, 0x61, 0x35, 0x57, 0xb9, 0x86, 0xc1, 0x1d, 0x9e,
            0xe1, 0xf8, 0x98, 0x11, 0x69, 0xd9, 0x8e, 0x94, 0x9b, 0x1e, 0x87, 0xe9, 0xce, 0x55, 0x28, 0xdf,
            0x8c, 0xa1, 0x89, 0x0d, 0xbf, 0xe6, 0x42, 0x68, 0x41, 0x99, 0x2d, 0x0f, 0xb0, 0x54, 0xbb, 0x16
        };

        // Inverse S-Box (dùng để giải mã)
        private static readonly byte[] INV_SBOX = {
            0x52, 0x09, 0x6a, 0xd5, 0x30, 0x36, 0xa5, 0x38, 0xbf, 0x40, 0xa3, 0x9e, 0x81, 0xf3, 0xd7, 0xfb,
            0x7c, 0xe3, 0x39, 0x82, 0x9b, 0x2f, 0xff, 0x87, 0x34, 0x8e, 0x43, 0x44, 0xc4, 0xde, 0xe9, 0xcb,
            0x54, 0x7b, 0x94, 0x32, 0xa6, 0xc2, 0x23, 0x3d, 0xee, 0x4c, 0x95, 0x0b, 0x42, 0xfa, 0xc3, 0x4e,
            0x08, 0x2e, 0xa1, 0x66, 0x28, 0xd9, 0x24, 0xb2, 0x76, 0x5b, 0xa2, 0x49, 0x6d, 0x8b, 0xd1, 0x25,
            0x72, 0xf8, 0xf6, 0x64, 0x86, 0x68, 0x98, 0x16, 0xd4, 0xa4, 0x5c, 0xcc, 0x5d, 0x65, 0xb6, 0x92,
            0x6c, 0x70, 0x48, 0x50, 0xfd, 0xed, 0xb9, 0xda, 0x5e, 0x15, 0x46, 0x57, 0xa7, 0x8d, 0x9d, 0x84,
            0x90, 0xd8, 0xab, 0x00, 0x8c, 0xbc, 0xd3, 0x0a, 0xf7, 0xe4, 0x58, 0x05, 0xb8, 0xb3, 0x45, 0x06,
            0xd0, 0x2c, 0x1e, 0x8f, 0xca, 0x3f, 0x0f, 0x02, 0xc1, 0xaf, 0xbd, 0x03, 0x01, 0x13, 0x8a, 0x6b,
            0x3a, 0x91, 0x11, 0x41, 0x4f, 0x67, 0xdc, 0xea, 0x97, 0xf2, 0xcf, 0xce, 0xf0, 0xb4, 0xe6, 0x73,
            0x96, 0xac, 0x74, 0x22, 0xe7, 0xad, 0x35, 0x85, 0xe2, 0xf9, 0x37, 0xe8, 0x1c, 0x75, 0xdf, 0x6e,
            0x47, 0xf1, 0x1a, 0x71, 0x1d, 0x29, 0xc5, 0x89, 0x6f, 0xb7, 0x62, 0x0e, 0xaa, 0x18, 0xbe, 0x1b,
            0xfc, 0x56, 0x3e, 0x4b, 0xc6, 0xd2, 0x79, 0x20, 0x9a, 0xdb, 0xc0, 0xfe, 0x78, 0xcd, 0x5a, 0xf4,
            0x1f, 0xdd, 0xa8, 0x33, 0x88, 0x07, 0xc7, 0x31, 0xb1, 0x12, 0x10, 0x59, 0x27, 0x80, 0xec, 0x5f,
            0x60, 0x51, 0x7f, 0xa9, 0x19, 0xb5, 0x4a, 0x0d, 0x2d, 0xe5, 0x7a, 0x9f, 0x93, 0xc9, 0x9c, 0xef,
            0xa0, 0xe0, 0x3b, 0x4d, 0xae, 0x2a, 0xf5, 0xb0, 0xc8, 0xeb, 0xbb, 0x3c, 0x83, 0x53, 0x99, 0x61,
            0x17, 0x2b, 0x04, 0x7e, 0xba, 0x77, 0xd6, 0x26, 0xe1, 0x69, 0x14, 0x63, 0x55, 0x21, 0x0c, 0x7d
        };

        // Round Constants
        private static readonly byte[] RCON = {
            0x00, 0x01, 0x02, 0x04, 0x08, 0x10, 0x20, 0x40, 0x80, 0x1b, 0x36
        };
        #endregion

        #region Helper Functions (GF Mul, Core Ops)
        // Nhân trong Galois Field GF(2^8)
        private static byte GMul(byte a, byte b)
        {
            byte p = 0;
            for (int i = 0; i < 8; i++)
            {
                if ((b & 1) != 0) p ^= a;
                bool hi_bit_set = (a & 0x80) != 0;
                a <<= 1;
                if (hi_bit_set) a ^= 0x1B; // x^8 + x^4 + x^3 + x + 1
                b >>= 1;
            }
            return p;
        }

        private static void SubBytes(byte[,] state)
        {
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    state[r, c] = SBOX[state[r, c]];
        }

        private static void InvSubBytes(byte[,] state)
        {
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    state[r, c] = INV_SBOX[state[r, c]];
        }

        private static void ShiftRows(byte[,] state)
        {
            byte temp;
            // Row 1: Shift left 1
            temp = state[1, 0]; state[1, 0] = state[1, 1]; state[1, 1] = state[1, 2]; state[1, 2] = state[1, 3]; state[1, 3] = temp;

            // Row 2: Shift left 2
            temp = state[2, 0]; state[2, 0] = state[2, 2]; state[2, 2] = temp;
            temp = state[2, 1]; state[2, 1] = state[2, 3]; state[2, 3] = temp;

            // Row 3: Shift left 3
            temp = state[3, 3]; state[3, 3] = state[3, 2]; state[3, 2] = state[3, 1]; state[3, 1] = state[3, 0]; state[3, 0] = temp;
        }

        private static void InvShiftRows(byte[,] state)
        {
            byte temp;
            // Row 1: Shift right 1
            temp = state[1, 3]; state[1, 3] = state[1, 2]; state[1, 2] = state[1, 1]; state[1, 1] = state[1, 0]; state[1, 0] = temp;

            // Row 2: Shift right 2
            temp = state[2, 0]; state[2, 0] = state[2, 2]; state[2, 2] = temp;
            temp = state[2, 1]; state[2, 1] = state[2, 3]; state[2, 3] = temp;

            // Row 3: Shift right 3
            temp = state[3, 0]; state[3, 0] = state[3, 1]; state[3, 1] = state[3, 2]; state[3, 2] = state[3, 3]; state[3, 3] = temp;
        }

        private static void MixColumns(byte[,] state)
        {
            for (int c = 0; c < 4; c++)
            {
                byte s0 = state[0, c], s1 = state[1, c], s2 = state[2, c], s3 = state[3, c];
                state[0, c] = (byte)(GMul(0x02, s0) ^ GMul(0x03, s1) ^ s2 ^ s3);
                state[1, c] = (byte)(s0 ^ GMul(0x02, s1) ^ GMul(0x03, s2) ^ s3);
                state[2, c] = (byte)(s0 ^ s1 ^ GMul(0x02, s2) ^ GMul(0x03, s3));
                state[3, c] = (byte)(GMul(0x03, s0) ^ s1 ^ s2 ^ GMul(0x02, s3));
            }
        }

        private static void InvMixColumns(byte[,] state)
        {
            for (int c = 0; c < 4; c++)
            {
                byte s0 = state[0, c], s1 = state[1, c], s2 = state[2, c], s3 = state[3, c];
                state[0, c] = (byte)(GMul(0x0e, s0) ^ GMul(0x0b, s1) ^ GMul(0x0d, s2) ^ GMul(0x09, s3));
                state[1, c] = (byte)(GMul(0x09, s0) ^ GMul(0x0e, s1) ^ GMul(0x0b, s2) ^ GMul(0x0d, s3));
                state[2, c] = (byte)(GMul(0x0d, s0) ^ GMul(0x09, s1) ^ GMul(0x0e, s2) ^ GMul(0x0b, s3));
                state[3, c] = (byte)(GMul(0x0b, s0) ^ GMul(0x0d, s1) ^ GMul(0x09, s2) ^ GMul(0x0e, s3));
            }
        }

        private static void AddRoundKey(byte[,] state, byte[] keySchedule, int round)
        {
            for (int c = 0; c < 4; c++)
            {
                for (int r = 0; r < 4; r++)
                {
                    state[r, c] ^= keySchedule[round * 16 + c * 4 + r];
                }
            }
        }
        #endregion

        #region Key Expansion
        private static byte[] KeyExpansion(byte[] key)
        {
            // AES-128: 16 byte key -> 176 byte expanded key (11 round keys)
            byte[] expandedKey = new byte[176];
            Array.Copy(key, 0, expandedKey, 0, 16);

            int bytesGenerated = 16;
            int rconIteration = 1;
            byte[] temp = new byte[4];

            while (bytesGenerated < 176)
            {
                // Read last 4 bytes
                for (int i = 0; i < 4; i++) temp[i] = expandedKey[bytesGenerated - 4 + i];

                if (bytesGenerated % 16 == 0)
                {
                    // RotWord
                    byte t = temp[0]; temp[0] = temp[1]; temp[1] = temp[2]; temp[2] = temp[3]; temp[3] = t;
                    // SubWord
                    for (int i = 0; i < 4; i++) temp[i] = SBOX[temp[i]];
                    // Rcon
                    temp[0] ^= RCON[rconIteration++];
                }

                for (int i = 0; i < 4; i++)
                {
                    expandedKey[bytesGenerated] = (byte)(expandedKey[bytesGenerated - 16] ^ temp[i]);
                    bytesGenerated++;
                }
            }
            return expandedKey;
        }
        #endregion

        #region Block Processing (Encrypt/Decrypt 16 bytes)
        // Mã hóa 1 block 16 bytes
        private static byte[] Cipher(byte[] input, byte[] expandedKey)
        {
            byte[,] state = new byte[4, 4];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    state[r, c] = input[c * 4 + r];

            AddRoundKey(state, expandedKey, 0);

            for (int round = 1; round < 10; round++)
            {
                SubBytes(state);
                ShiftRows(state);
                MixColumns(state);
                AddRoundKey(state, expandedKey, round);
            }

            SubBytes(state);
            ShiftRows(state);
            AddRoundKey(state, expandedKey, 10);

            byte[] output = new byte[16];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    output[c * 4 + r] = state[r, c];
            return output;
        }

        // Giải mã 1 block 16 bytes
        private static byte[] InvCipher(byte[] input, byte[] expandedKey)
        {
            byte[,] state = new byte[4, 4];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    state[r, c] = input[c * 4 + r];

            AddRoundKey(state, expandedKey, 10);

            for (int round = 9; round > 0; round--)
            {
                InvShiftRows(state);
                InvSubBytes(state);
                AddRoundKey(state, expandedKey, round);
                InvMixColumns(state);
            }

            InvShiftRows(state);
            InvSubBytes(state);
            AddRoundKey(state, expandedKey, 0);

            byte[] output = new byte[16];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    output[c * 4 + r] = state[r, c];
            return output;
        }
        #endregion

        #region Main API (ECB/CBC with Padding)

        // PKCS#7 Padding
        private static byte[] AddPadding(byte[] input)
        {
            int paddingSize = 16 - (input.Length % 16);
            byte[] padded = new byte[input.Length + paddingSize];
            Array.Copy(input, padded, input.Length);
            for (int i = input.Length; i < padded.Length; i++)
                padded[i] = (byte)paddingSize;
            return padded;
        }

        private static byte[] RemovePadding(byte[] input)
        {
            if (input.Length == 0) return input;
            byte lastByte = input[input.Length - 1];
            int paddingSize = (int)lastByte;
            if (paddingSize < 1 || paddingSize > 16 || paddingSize > input.Length) return input;

            byte[] unpadded = new byte[input.Length - paddingSize];
            Array.Copy(input, unpadded, unpadded.Length);
            return unpadded;
        }

        public static byte[] GenerateRandomIV()
        {
            byte[] iv = new byte[16];
            using (var rng = new RNGCryptoServiceProvider()) rng.GetBytes(iv);
            return iv;
        }

        public static byte[] Encrypt(byte[] plaintext, byte[] key, string mode, byte[] iv)
        {
            byte[] padded = AddPadding(plaintext);
            byte[] expandedKey = KeyExpansion(key);
            List<byte> ciphertext = new List<byte>();

            byte[] previousBlock = iv != null ? (byte[])iv.Clone() : new byte[16];

            for (int i = 0; i < padded.Length; i += 16)
            {
                byte[] block = new byte[16];
                Array.Copy(padded, i, block, 0, 16);

                if (mode == "CBC")
                {
                    for (int j = 0; j < 16; j++) block[j] ^= previousBlock[j];
                }

                byte[] encryptedBlock = Cipher(block, expandedKey);
                ciphertext.AddRange(encryptedBlock);
                previousBlock = encryptedBlock;
            }
            return ciphertext.ToArray();
        }

        public static byte[] Decrypt(byte[] ciphertext, byte[] key, string mode, byte[] iv)
        {
            byte[] expandedKey = KeyExpansion(key);
            List<byte> plaintext = new List<byte>();
            byte[] previousBlock = iv != null ? (byte[])iv.Clone() : new byte[16];

            for (int i = 0; i < ciphertext.Length; i += 16)
            {
                byte[] block = new byte[16];
                Array.Copy(ciphertext, i, block, 0, 16);

                byte[] decryptedBlock = InvCipher(block, expandedKey);

                if (mode == "CBC")
                {
                    for (int j = 0; j < 16; j++) decryptedBlock[j] ^= previousBlock[j];
                    previousBlock = block;
                }

                plaintext.AddRange(decryptedBlock);
            }
            return RemovePadding(plaintext.ToArray());
        }
        #endregion
    }
}