using System;
using System.Drawing;

namespace ToolsForms
{
    public abstract class ItemImageAttribute : Attribute
    {
        public abstract Image Image { get; }

        public ItemImageAttribute()
        {
        }
    }
}
