using System;
using System.Globalization;
using Tools.Enums;

namespace Tools
{
    public static class DoubleOperations
    {
        public static string Display(this double value, DecimalSeparator decimalSeparator)
        {
            return value.ToString("F", CultureInfo.CreateSpecificCulture(decimalSeparator == DecimalSeparator.Dot ? "en-CA" : "fr-FR"));
        }

        public static bool Equals(double d1, double d2)
        {
            return (Math.Abs(d1 - d2) < 0.0000001);
        }

        //public static int CompareTo(this double? d1, double? d2)
        //{
        //    return ((double)d1).CompareTo((double)d2);
        //    //if (DoubleOperations.Equals(d1, d2))
        //    //    return 0;
        //    //if (d1 < d2)
        //    //    return -1;
        //    //return 1;
        //}

        public static double Parse(string s, ThousandSeparator thousandSeparator, DecimalSeparator decimalSeparator)
        {
            string character;
            switch (thousandSeparator)
            {
                case ThousandSeparator.None:
                    character = String.Empty;
                    break;
                case ThousandSeparator.Dot:
                    character = ".";
                    break;
                case ThousandSeparator.Comma:
                    character = ",";
                    break;
                case ThousandSeparator.Apostrophe:
                    character = "'";
                    break;
                case ThousandSeparator.Space:
                    character = " ";
                    break;
                default:
                    throw new ArgumentException();
            }
            string text = s;
            if (!String.IsNullOrEmpty(character))
                text = text.Replace(character, String.Empty);
            if (decimalSeparator == DecimalSeparator.Dot)
                text = text.Replace(".", ",");
            return DoubleOperations.Parse(text);
        }

        public static double Parse(string s)
        {
            return Double.Parse(s, CultureInfo.CreateSpecificCulture("fr-FR"));
        }
    }
}
