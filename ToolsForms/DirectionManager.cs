using System;
using System.Drawing;
using Tools.Enums;

namespace ToolsForms
{
    public static class DirectionManager
    {
        public static Direction GetDirection(Point from, Point to)
        {
            if (from.X < to.X)
            {
                if (from.Y < to.Y)
                    return Direction.RightUp;
                if (from.Y > to.Y)
                    return Direction.RightDown;
                return Direction.Right;
            }
            if (from.X > to.X)
            {
                if (from.Y < to.Y)
                    return Direction.LeftUp;
                if (from.Y > to.Y)
                    return Direction.LeftDown;
                return Direction.Left;
            }
            {
                if (from.Y < to.Y)
                    return Direction.Up;
                if (from.Y > to.Y)
                    return Direction.Down;
                throw new ArgumentException();
            }
        }

        public static Point GetPointByDirection(Point from, Direction direction)
        {
            switch (direction)
            {
                case Direction.Right:
                    return new Point(from.X + 1, from.Y);
                case Direction.RightDown:
                    return new Point(from.X + 1, from.Y - 1);
                case Direction.Down:
                    return new Point(from.X, from.Y - 1);
                case Direction.LeftDown:
                    return new Point(from.X - 1, from.Y - 1);
                case Direction.Left:
                    return new Point(from.X - 1, from.Y);
                case Direction.LeftUp:
                    return new Point(from.X - 1, from.Y + 1);
                case Direction.Up:
                    return new Point(from.X, from.Y + 1);
                case Direction.RightUp:
                    return new Point(from.X + 1, from.Y + 1);
                default:
                    throw new ArgumentException();
            }
        }
    }
}
