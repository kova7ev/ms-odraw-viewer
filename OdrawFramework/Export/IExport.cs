using System.Drawing;

namespace OdrawFramework.Export
{
    public interface IExport
    {
        void DrawLineTo(PointF A, PointF B);
        void DrawCurveTo(PointF[] vertices);
        void DrawMoveTo();
        void DrawClose(PointF A, PointF B);
        void DrawEnd();
        void BeforeExport(int width, int height);
        void AfterExport(string path);
    }
}
