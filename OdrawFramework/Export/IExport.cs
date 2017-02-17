using System.Drawing;

namespace OdrawFramework.Export
{
    public interface IExport
    {
        void DrawLineTo(PointF a, PointF b);
        void DrawCurveTo(PointF[] vertices);
        void DrawMoveTo();
        void DrawClose(PointF a, PointF b);
        void DrawEnd();
        void BeforeExport(int width, int height);
        void AfterExport(string path);
    }
}