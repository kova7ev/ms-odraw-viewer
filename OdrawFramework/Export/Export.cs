using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using OdrawFramework.Model;

namespace OdrawFramework.Export
{
    public abstract class Export : IExport
    {
        public abstract void DrawLineTo(PointF A, PointF B);
        public abstract void DrawCurveTo(PointF[] vertices);
        public abstract void DrawMoveTo();
        public abstract void DrawClose(PointF A, PointF B);
        public abstract void DrawEnd();
        public abstract void BeforeExport(int width, int height);
        public abstract void AfterExport(string path);
        public void ExportTo(DrawingContainer container, int width, int height, string path)
        {
            BeforeExport(width, height);

            var vertices = NormalizeVertices(container.Vertices, width, height);
            var segments = container.Segments;
            var currentVertex = 0;

            foreach (var segment in segments)
            {
                if (segment.Type == PathType.MoveTo)
                {
                    if (segment.Segments != 0)
                    {
                        //TODO:
                        //Must be zero, see specification MS-ODRAW
                    }
                    else
                    {
                        DrawMoveTo();
                    }
                }
                else if (segment.Type == PathType.LineTo)
                {
                    for (var i = 0; i < segment.Segments; i++)
                    {
                        DrawLineTo(vertices[currentVertex + i], vertices[currentVertex + i + 1]);
                    }

                    currentVertex += segment.Segments;
                }
                else if (segment.Type == PathType.CurveTo)
                {
                    var points = new List<PointF>();

                    for (var i = 0; i <= segment.Segments * 3; i++)
                    {
                        points.Add(vertices[currentVertex + i]);
                    }

                    currentVertex += segment.Segments * 3;
                    DrawCurveTo(points.ToArray());
                }
                else if (segment.Type == PathType.Close)
                {
                    if (segment.Segments != 1)
                    {
                        //TODO:
                        //Must be zero, see specification MS-ODRAW
                    }
                    else
                    {
                        DrawClose(vertices[0], vertices[vertices.Count-1]);
                        currentVertex++;
                    }
                }
                else if (segment.Type == PathType.End)
                {
                    DrawEnd();
                }
            }

            AfterExport(path);
        }

        private List<PointF> NormalizeVertices(List<PointF> vertices, int width, int height)
        {
            var minX = float.MaxValue;
            var maxX = float.MinValue;
            var minY = float.MaxValue;
            var maxY = float.MinValue;

            foreach (var vertex in vertices)
            {
                if (minX > vertex.X)
                {
                    minX = vertex.X;
                }
                else if (maxX < vertex.X)
                {
                    maxX = vertex.X;
                }

                if (minY > vertex.Y)
                {
                    minY = vertex.Y;
                }
                else if (maxY < vertex.Y)
                {
                    maxY = vertex.Y;
                }
            }

            var dx = width / (maxX - minX);
            var dy = height / (maxY - minY);

            return vertices.Select(v => new PointF(v.X * dx, v.Y * dy)).ToList();
        }
    }
}