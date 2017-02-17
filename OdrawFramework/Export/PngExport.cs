using System.Drawing;
using System.Drawing.Imaging;

namespace OdrawFramework.Export
{
    public class PngExport : Export
    {
        private Bitmap _bitmap;
        private Graphics _graphics;
        private Pen _pen;
        public override void DrawLineTo(PointF A, PointF B)
        {
            _graphics.DrawLine(_pen, A, B);
        }

        public override void DrawCurveTo(PointF[] vertices)
        {
            _graphics.DrawBeziers(_pen, vertices);
        }

        public override void DrawMoveTo()
        {
        }

        public override void DrawClose(PointF A, PointF B)
        {
            _graphics.DrawLine(_pen, A, B);
        }

        public override void DrawEnd()
        {
        }

        public override void BeforeExport(int width, int height)
        {
            _bitmap = new Bitmap(width, height);
            _graphics = Graphics.FromImage(_bitmap);
            _pen = new Pen(Color.Black, 3);

            _graphics.FillRectangle(new SolidBrush(Color.White), 0, 0, 960, 720);
        }

        public override void AfterExport(string path)
        {
            _bitmap.Save(path, ImageFormat.Png);
            _graphics.Dispose();
            _bitmap.Dispose();
            _pen.Dispose();
        }
    }
}