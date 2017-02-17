using System.Collections.Generic;
using System.Drawing;
using OdrawFramework.Export;
using OdrawFramework.Model;
using OdrawFramework.Parser;

namespace OdrawFramework
{
    public class DrawingContainer
    {
        public Opid VerticesOpid { get; set; }
        public Opid SegmentsOpid { get; set; }
        public int VerticesDataSize { get; set; }
        public int SegmentsDataSize { get; set; }
        public List<PointF> Vertices { get; set; }
        public List<PathInfo> Segments { get; set; }

        public DrawingContainer()
        {
            Vertices = new List<PointF>();
            Segments = new List<PathInfo>();
        }

        public static DrawingContainer Parse(string path)
        {
            var parser = new OdrawParser(path);
            return parser.Parse();
        }

        public void Export(ExportType type, int width, int height, string path)
        {
            if (type == ExportType.Png)
            {
                new PngExport().ExportTo(this, width, height, path);
            }
        }

        public void Export(Export.Export filter, int width, int height, string path)
        {
            filter.ExportTo(this, width, height, path);
        }
    }
}
