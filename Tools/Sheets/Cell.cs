using System;

namespace Tools.Sheets
{
    public abstract class Cell
    {
        public abstract object GetValue();
        public abstract Cell Copy();

        public static Cell EmptyString => new CellBase<string>(String.Empty);

        public override bool Equals(object obj)
        {
            if (!(obj is Cell) || obj.GetType() != this.GetType())
                return false;
            return ((Cell)obj).GetValue() == this.GetValue();
        }
    }

    public class CellBase<T> : Cell
    {
        T Value { get; set; }

        public CellBase(T value)
        {
            Value = value;
        }

        //public CellBase(JValue value)
        //{
        //    Value = (T)(value.Value);
        //}

        public override Cell Copy()
        {
            return new CellBase<T>(Value);
        }

        public override object GetValue()
        {
            return Value;
        }
    }
}
