using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OdrawFramework;
using Point = OdrawFramework.Point;

namespace OdrawViewer
{
    class Program
    {
        static void Main(string[] args)
        {
            var vertices = new List<Point>();
            var segments = new List<PathInfo>();

            using (var fs = File.Open("../../../../properties.bin", FileMode.Open))
            {
                var reader = new BinaryReader(fs);

                //pVertices
                var value = reader.ReadInt16();

                var vOpid = new Opid()
                {
                    FValue = value & 0x3fff,
                    FBid = (value & 0x4000) > 0,
                    FComplex = (value & 0x8000) > 0
                };

                var numberVertices = reader.ReadInt32();

                //pSegmentInfo
                value = reader.ReadInt16();

                var sOpid = new Opid()
                {
                    FValue = value & 0x3fff,
                    FBid = (value & 0x4000) > 0,
                    FComplex = (value & 0x8000) > 0
                };

                var numberSegments = reader.ReadInt32();

                var nElems = -1;
                var nElemsAlloc = -1;
                var cbElem = -1;

                //pVertices_complex
                if (vOpid.FComplex)
                {
                    nElems = reader.ReadInt16();
                    nElemsAlloc = reader.ReadInt16();
                    cbElem = reader.ReadInt16();
                }

                Console.WriteLine(vOpid);
                Console.WriteLine(numberVertices);

                Console.WriteLine(sOpid);
                Console.WriteLine(numberSegments);

                if (vOpid.FComplex)
                {
                    Console.WriteLine();
                    Console.WriteLine(nElems);
                    Console.WriteLine(nElemsAlloc);
                    Console.WriteLine(cbElem);
                }

                if (cbElem == 0xfff0)
                {
                    //TOOD: Unimplemented
                    //record contains an array of truncated 8-byte elements
                }
                else
                {
                    if (cbElem == 8)
                    {
                        for (var i = 0; i < nElems; i++)
                        {
                            var x = reader.ReadInt32();
                            var y = reader.ReadInt32();

                            var vertex = new Point()
                            {
                                X = x,
                                Y = y
                            };

                            Console.WriteLine(vertex);

                            vertices.Add(vertex);
                        }
                    }
                }

                //pSegmentInfo_complex
                if (sOpid.FComplex)
                {
                    nElems = reader.ReadInt16();
                    nElemsAlloc = reader.ReadInt16();
                    cbElem = reader.ReadInt16();
                }

                if (sOpid.FComplex)
                {
                    Console.WriteLine();
                    Console.WriteLine(nElems);
                    Console.WriteLine(nElemsAlloc);
                    Console.WriteLine(cbElem);
                }

                if (cbElem == 0xfff0)
                {
                    //TOOD: Unimplemented
                    //record contains an array of truncated 8-byte elements
                }
                else
                {
                    if (cbElem == 2)
                    {
                        for (var i = 0; i < nElems; i++)
                        {
                            var path = reader.ReadInt16();

                            Console.WriteLine(path.ToString("X2"));

                            var segment = new PathInfo()
                            {
                                Type = (PathType) (path >> 13),
                                Segments = (short) (path & 0x1fff)
                            };

                            Console.WriteLine(segment);

                            segments.Add(segment);
                        }
                    }
                }

                Console.WriteLine($"{reader.BaseStream.Position}/{reader.BaseStream.Length}");

                var xmin = vertices.Min(x => x.X);
                var xmax = vertices.Max(x => x.X);
                var ymin = vertices.Min(x => x.Y);
                var ymax = vertices.Max(x => x.Y);

                var dx = 960.0f / (xmax - xmin);
                var dy = 720.0f / (ymax - ymin);

                foreach (var v in vertices)
                {
                    Console.WriteLine($"<{v.X * dx}, {v.Y*dy}>");
                }

                var index = 0;

                var bitmap = new Bitmap(960, 720);
                using (var graphics = Graphics.FromImage(bitmap))
                using (var brush = new SolidBrush(Color.White))
                using (var penBlack = new Pen(Color.DarkGreen, 3))
                using (var penRed = new Pen(Color.DarkGreen, 3))
                {
                    graphics.FillRectangle(brush, 0, 0, 960, 720);

                    for (var k = 0; k < segments.Count; k++)
                    {
                        Pen pen = k % 2 == 0 ? penBlack : penRed;

                        var s = segments[k];
                        if (s.Type == PathType.MoveTo)
                        {
                            if (s.Segments != 0)
                            {
                                //TODO:
                                //Must be zero, see specification MS-ODRAW
                            }
                            else
                            {
                                //index++;
                            }
                        }
                        else if (s.Type == PathType.LineTo)
                        {
                            for (var i = 0; i < s.Segments; i++)
                            {
                                graphics.DrawLine(pen, new PointF(vertices[index + i].X * dx, vertices[index + i].Y * dy),
                                    new PointF(vertices[index + i + 1].X * dx, vertices[index + i + 1].Y * dy));
                            }
                            index += s.Segments;
                        }
                        else if (s.Type == PathType.CurveTo)
                        {
                            var points = new List<PointF>();

                            for (var i = 0; i <= s.Segments * 3; i++)
                            {
                                points.Add(new PointF(vertices[index + i].X * dx,
                                    vertices[index + i].Y * dy));
                            }
                            index += s.Segments * 3;
                            graphics.DrawBeziers(pen, points.ToArray());
                        }
                        else if (s.Type == PathType.Close)
                        {
                            if (s.Segments != 1)
                            {
                                //TODO:
                                //Must be zero, see specification MS-ODRAW
                            }
                            else
                            {
                                graphics.DrawLine(pen, new PointF(vertices[0].X * dx, vertices[0].Y * dy),
                                    new PointF(vertices[vertices.Count - 1].X * dx, vertices[vertices.Count - 1].Y * dy));
                                index++;
                            }
                        }
                        else if (s.Type == PathType.End)
                        {
                            //TODO: Fill?
                        }
                    }
                }

                bitmap.Save("image.png", ImageFormat.Png);

                Console.ReadKey();
            }
        }
    }
}
