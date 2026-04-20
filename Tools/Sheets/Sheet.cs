using System;
using System.Collections.Generic;
using System.Linq;

namespace Tools.Sheets
{
    public class Sheet
    {
        public readonly Dictionary<(int row, int column), Cell> Cells = new Dictionary<(int, int), Cell>();
        public readonly SheetRange Range;
        public readonly SheetMajorDimension MajorDimension;

        public int RowsCount => Cells.Where(c => c.Value?.GetValue() != null).Max(c => c.Key.row);
        public int ColumnsCount => Cells.Where(c => c.Value?.GetValue() != null).Max(c => c.Key.column);

        public Sheet(SheetRange range, SheetMajorDimension majorDimension, IList<IList<object>> values)
        {
            Range = range;
            MajorDimension = majorDimension;

            int columnStart = 1;
            int rowStart = 1;

            if (Range != null && Range.CellRangeStart != null && Range.CellRangeStart.ColumnNumber != 0 && Range.CellRangeStart.Row != 0)
            {
                columnStart = Range.CellRangeStart.ColumnNumber;
                rowStart = Range.CellRangeStart.Row;
            }

            for (int row = 0; row < Range.CellRangeEnd.Row; row++)
            {
                if (row < values.Count)
                {
                    for (int column = 0; column < Range.CellRangeEnd.ColumnNumber; column++)
                    {
                        Cell cell = null;
                        if (column < values[row].Count)
                        {
                            object value = values[row][column];
                            if (value is string stringValue)
                            {
                                cell = new CellBase<string>(stringValue);
                            }
                            else if (value is long longValue)
                            {
                                cell = new CellBase<long>(longValue);
                            }
                            else if (value is double doubleValue)
                            {
                                cell = new CellBase<double>(doubleValue);
                            }
                            else if (value is bool boolValue)
                            {
                                cell = new CellBase<bool>(boolValue);
                            }
                            else
                                throw new ArgumentException();
                        }

                        Put(rowStart + row, columnStart + column, cell);
                    }
                }
            }
        }

        private void Put(int row, int column, Cell cell)
        {
            Cells[(row, column)] = cell;
        }
    }
}
