using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using Tools.Enums;

namespace ToolsForms
{
    public static class ImageOperations
    {
        public static Bitmap AdjustColors(this Image image, float brightness, float contrast = 1.0F)
        {
            float t = (1.0F - contrast) / 2.0F;
            float c = brightness;
            ColorMatrix cm = new ColorMatrix(new float[][]
            {
                new float[] {c, 0, 0, 0, 0},
                new float[] {0, c, 0, 0, 0},
                new float[] {0, 0, c, 0, 0},
                new float[] {0, 0, 0, 1, 0},
                new float[] {t, t, t, 0, 1}
            });

            ImageAttributes attributes = new ImageAttributes();
            attributes.SetColorMatrix(cm);

            Point[] points =
            {
                new Point(0, 0),
                new Point(image.Width, 0),
                new Point(0, image.Height)
            };
            Rectangle rect = new Rectangle(0, 0, image.Width, image.Height);

            Bitmap result = new Bitmap(image.Width, image.Height);
            using (Graphics gr = Graphics.FromImage(result))
            {
                gr.DrawImage(image, points, rect, GraphicsUnit.Pixel, attributes);
            }

            return result;
        }

        public static Bitmap InvertColors(this Image image)
        {
            Bitmap result = new Bitmap(image);
            for (int y = 0; (y <= (result.Height - 1)); y++)
            {
                for (int x = 0; (x <= (result.Width - 1)); x++)
                {
                    Color pixelColor = result.GetPixel(x, y);
                    pixelColor = Color.FromArgb(255, (255 - pixelColor.R), (255 - pixelColor.G), (255 - pixelColor.B));
                    result.SetPixel(x, y, pixelColor);
                }
            }
            return result;
        }

        public static Bitmap ReplaceColors(this Image image, Color fromColor, Color toColor)
        {
            Bitmap result = new Bitmap(image);
            for (int y = 0; (y <= (result.Height - 1)); y++)
            {
                for (int x = 0; (x <= (result.Width - 1)); x++)
                {
                    Color pixelColor = result.GetPixel(x, y);
                    if (pixelColor.ToArgb() == fromColor.ToArgb())
                        result.SetPixel(x, y, toColor);
                }
            }
            return result;
        }

        //nie zatrzymuje oryginalnych kolorów
        //public static Bitmap CutImage(this Image image, Rectangle cuttedSection)
        //{
        //Bitmap cuttedImage = new Bitmap(cuttedSection.Width, cuttedSection.Height);
        //Graphics g = Graphics.FromImage(cuttedImage);
        //g.DrawImage(image, 0, 0, cuttedSection, GraphicsUnit.Pixel);

        //    return cuttedImage;
        //}
        public static Bitmap CutImage(this Bitmap image, Rectangle cuttedSection)
        {
            return image.Clone(cuttedSection, image.PixelFormat);
        }

        public static Bitmap ResizeImage(this Image image, int width, int height, int? horizontalResolution = null, int? verticalResolution = null)
        {
            Bitmap destImage = new Bitmap(width, height);

            destImage.SetResolution(horizontalResolution ?? image.HorizontalResolution, verticalResolution ?? image.VerticalResolution);

            using (Graphics graphics = Graphics.FromImage(destImage))
            {
                //graphics.CompositingMode = CompositingMode.SourceCopy;
                //graphics.CompositingQuality = CompositingQuality.HighQuality;
                //graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                //graphics.SmoothingMode = SmoothingMode.HighQuality;
                //graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                graphics.InterpolationMode = InterpolationMode.NearestNeighbor;

                //using (ImageAttributes wrapMode = new ImageAttributes())
                {
                    //wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(image, new Rectangle(0, 0, width, height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel /*, wrapMode*/);
                }
            }

            return destImage;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="image"></param>
        /// <param name="colors"></param>
        /// <param name="horizontalVertical"></param>
        /// <param name="firstLastSection"></param>
        /// <param name="lineBeginEndAnyAll"></param>
        /// <param name="sectionStartEnd">relative to image beginning</param>
        /// <param name="searchRange"></param>
        /// <returns></returns>
        public static int FindLineColorPosition(this Bitmap image, IEnumerable<Color> colors, HorizontalVertical horizontalVertical, FirstLast firstLastSection, BeginEnd lineBeginEndAnyAll, StartEnd sectionStartEnd, (int, int)? searchRange = null, bool notContains = false)
        {
            IEnumerable<int> colorsArgb = colors.Select(c => c.ToArgb());

            int result = -1;

            int lineMax = horizontalVertical == HorizontalVertical.Horizontal ? image.Height : image.Width;
            int linesCountMax = horizontalVertical == HorizontalVertical.Horizontal ? image.Width : image.Height;

            int startPosition = -1;
            int endPosition = -1;
            if (searchRange != null)
            {
                int rangeBorderBottom;
                int rangeBorderTop;
                if (searchRange.Value.Item1 == -1 || searchRange.Value.Item2 == -1)
                {
                    if (searchRange.Value.Item1 == -1 && searchRange.Value.Item2 == -1)
                        throw new ArgumentException();

                    rangeBorderBottom = (searchRange.Value.Item1 != -1 ? searchRange.Value.Item1 : searchRange.Value.Item2);
                    rangeBorderTop = lineMax - 1;
                }
                else
                {
                    rangeBorderBottom = (searchRange.Value.Item1 < searchRange.Value.Item2 ? searchRange.Value.Item1 : searchRange.Value.Item2);
                    rangeBorderTop = (searchRange.Value.Item1 < searchRange.Value.Item2 ? searchRange.Value.Item2 : searchRange.Value.Item1);
                }

                if (firstLastSection == FirstLast.First)
                {
                    startPosition = rangeBorderBottom;
                    endPosition = rangeBorderTop;
                }
                else
                {
                    endPosition = rangeBorderBottom;
                    startPosition = rangeBorderTop;
                }
            }
            else
            {
                startPosition = (firstLastSection == FirstLast.First ? 0 : lineMax - 1);
                endPosition = (firstLastSection == FirstLast.First ? lineMax - 1 : 0);
            }

            int lineEdge = lineBeginEndAnyAll == BeginEnd.Begin ? 0 : linesCountMax - 1;

            bool found = false;
            for (int line = startPosition; (firstLastSection == FirstLast.First ? line <= endPosition : line >= endPosition); line += (firstLastSection == FirstLast.First ? 1 : -1))
            {
                bool foundInLine = false;
                if (lineBeginEndAnyAll != BeginEnd.Any)
                {
                    Color pixelColor = image.GetPixel(horizontalVertical == HorizontalVertical.Horizontal ? lineEdge : line, horizontalVertical == HorizontalVertical.Horizontal ? line : lineEdge);
                    if ((!notContains && colorsArgb.Contains(pixelColor.ToArgb())) || (notContains && !colorsArgb.Contains(pixelColor.ToArgb())))
                        foundInLine = true;
                }
                else
                {
                    for (int lines = 0; lines < linesCountMax; lines++)
                    {
                        Color pixelColor = image.GetPixel(horizontalVertical == HorizontalVertical.Horizontal ? lines : line, horizontalVertical == HorizontalVertical.Horizontal ? line : lines);
                        if ((!notContains && colorsArgb.Contains(pixelColor.ToArgb())) || (notContains && !colorsArgb.Contains(pixelColor.ToArgb())))
                        {
                            foundInLine = true;
                            if (lineBeginEndAnyAll != BeginEnd.All)
                                break;
                        }
                        else
                        {
                            if (lineBeginEndAnyAll == BeginEnd.All)
                            {
                                foundInLine = false;
                                break;
                            }
                        }
                    }
                }

                if (foundInLine)
                {
                    found = true;
                    result = line;

                    if ((firstLastSection == FirstLast.First && sectionStartEnd == StartEnd.Start) || (firstLastSection == FirstLast.Last && sectionStartEnd == StartEnd.End))
                        break;
                }
                else if (found)
                {
                    break;
                }
            }

            return result;
        }
    }
}
