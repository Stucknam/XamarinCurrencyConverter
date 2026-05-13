using System;
using System.Collections.Generic;
using System.Text;

namespace CurrencyConverter.Application
{
    public static class Win1251
    {
        private static readonly char[] Table = new char[]
        {
        '\u0402','\u0403','\u201A','\u0453','\u201E','\u2026','\u2020','\u2021',
        '\u20AC','\u2030','\u0409','\u2039','\u040A','\u040C','\u040B','\u040F',
        '\u0452','\u2018','\u2019','\u201C','\u201D','\u2022','\u2013','\u2014',
        '\u0000','\u2122','\u0459','\u203A','\u045A','\u045C','\u045B','\u045F'
        };

        public static string Decode(byte[] bytes)
        {
            var chars = new char[bytes.Length];

            for (int i = 0; i < bytes.Length; i++)
            {
                byte b = bytes[i];

                if (b >= 0xC0)
                {
                    // А–Я
                    chars[i] = (char)(0x0410 + (b - 0xC0));
                }
                else if (b >= 0x80 && b <= 0xBF)
                {
                    chars[i] = Table[b - 0x80];
                }
                else
                {
                    chars[i] = (char)b;
                }
            }

            return new string(chars);
        }
    }


}
