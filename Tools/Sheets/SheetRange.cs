using System;
using System.Text;

namespace Tools.Sheets
{
    public class SheetRange
    {
        public string Sheet { get; set; }
        public CellRange CellRangeStart { get; set; }
        public CellRange CellRangeEnd { get; set; }

        public SheetRange()
        {
        }

        public SheetRange(string range) : this()
        {
            string cellRange = null;

            if (range.Contains("!"))
            {
                Sheet = range.SubstringToEx("!");
                cellRange = range.SubstringFromEx("!");
            }
            else
            {
                if (range.Contains(":") || (range.Contains("[") && range.Contains("]")))
                {
                    cellRange = range;
                }
                else
                {
                    if (range.Length > 3)
                        Sheet = range;
                    else
                        cellRange = range;
                }
            }

            if (Sheet != null)
                Sheet = Sheet.Replace("'", String.Empty);

            if (cellRange != null)
            {
                if (cellRange.Contains(":"))
                {
                    CellRangeStart = new CellRange(cellRange.SubstringToEx(":"));
                    CellRangeEnd = new CellRange(cellRange.SubstringFromEx(":"));
                }
                else
                {
                    CellRangeStart = new CellRange(cellRange);
                }
            }
        }

        public string Display()
        {
            StringBuilder result = new StringBuilder();
            if (Sheet != null)
                result.Append($"'{Sheet}'");
            if (Sheet != null && CellRangeStart != null)
                result.Append("!");
            if (CellRangeStart != null)
            {
                result.Append($"{CellRangeStart.Display()}");
                if (CellRangeEnd != null)
                    result.Append($":{CellRangeEnd.Display()}");
            }
            return result.ToString();
        }
    }
}
