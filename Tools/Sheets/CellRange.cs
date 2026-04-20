using System;
using System.Text;

namespace Tools.Sheets
{
    public class CellRange
    {
        const int lettersCount = 26;
        const int asciShift = 64;

        public string Column { get; set; }
        public int Row { get; set; }
        public int ColumnNumber
        {
            get
            {
                int result = 0;
                if (Column!=null)
                {
                for (int i = 0; i < Column.Length; i++)
                {
                    int columnPosition = Column[i]- asciShift;
                    result += columnPosition * (int)(Math.Pow( lettersCount , (Column.Length-1-i)));
                }
                }
                return result;
            }
            set
            {
                string result = String.Empty;
                int calc = value;
                while (calc != 0)
                {
                    int rest = calc % lettersCount;
                    if (rest == 0)
                    {
                        rest = lettersCount;
                        calc--;
                    }
                    result = (char)(rest + asciShift) + result;
                    calc /= lettersCount;
                }
                Column = result;
            }
        }

        public string RawRange { get; set; }

        public CellRange()
        {
        }

        public CellRange(string range) : this()
        {
            bool error = false;

            string letters = String.Empty;
            string numbers = String.Empty;
            for (int i = 0; i < range.Length; i++)
            {
                if (Char.IsLetter(range[i]))
                {
                    if (numbers != String.Empty)
                    {
                        error = true;
                        break;
                    }

                    letters += range[i];
                }
                else
                {
                    if (!Char.IsNumber(range[i]))
                    {
                        error = true;
                        break;
                    }

                    numbers += range[i];
                }
            }

            if (error)
            {
                RawRange = range;
            }
            else
            {
                Column = letters;
                if (numbers != String.Empty)
                    Row = Int32.Parse(numbers);
            }
        }

        public string Display()
        {
            if (RawRange != null)
                return RawRange;

            StringBuilder result = new StringBuilder();
            result.Append(Column);
            if (Row != 0)
                result.Append(Row.ToString());
            return result.ToString();
        }
    }
}
