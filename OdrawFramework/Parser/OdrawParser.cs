using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using OdrawFramework.Exception;
using OdrawFramework.Model;

namespace OdrawFramework.Parser
{
    public class OdrawParser
    {
        private DrawingContainer _container;
        private string _path;

        public OdrawParser(string path)
        {
            _container = new DrawingContainer();
            _path = path;
        }

        public DrawingContainer Parse()
        {
            using (var fs = File.Open(_path, FileMode.Open))
            {
                var reader = new BinaryReader(fs);

                if (reader.BaseStream.Length == 0)
                {
                    throw new ParserException("Invalid ms-odraw format. The file can not be empty.");
                }

                _container.VerticesOpid = ParseOpid(reader.ReadInt16());

                if (_container.VerticesOpid.FValue != 0x0145)
                {
                    throw new ParserException("Invalid ms-odraw format. Vertices header not found.");
                }

                _container.VerticesDataSize = reader.ReadInt32();

                //If opid.fComplex equals 0x0, VerticesDataSize MUST be 0x00000000
                if (!_container.VerticesOpid.FComplex && _container.VerticesDataSize > 0)
                {
                    throw new ParserException("Invalid ms-odraw format. Incorrect number of vertices.");
                }

                _container.SegmentsOpid = ParseOpid(reader.ReadInt16());

                if (_container.SegmentsOpid.FValue != 0x0146)
                {
                    throw new ParserException("Invalid ms-odraw format. Segments header not found.");
                }

                _container.SegmentsDataSize = reader.ReadInt32();

                //If opid.fComplex equals 0x0, SegmentsDataSize MUST be 0x00000000
                if (!_container.SegmentsOpid.FComplex && _container.SegmentsDataSize > 0)
                {
                    throw new ParserException("Invalid ms-odraw format. Incorrect number of segments.");
                }

                _container.Vertices = ParseVertices(reader);
                _container.Segments = ParseSegments(reader);
            }

            return _container;
        }

        private Opid ParseOpid(short term)
        {
            return new Opid()
            {
                FValue = term & 0x3fff,
                FBid = (term & 0x4000) > 0,
                FComplex = (term & 0x8000) > 0
            };
        }

        private List<PointF> ParseVertices(BinaryReader reader)
        {
            var vertices = new List<PointF>();

            var numberVertices = reader.ReadInt16();
            var maxNumberVertices = reader.ReadInt16();
            var vertexSize = reader.ReadInt16();

            if (numberVertices > maxNumberVertices)
            {
                throw new ParserException("Invalid ms-odraw format. The number of vertices exceeds the limit.");
            }

            if (vertexSize != 8)
            {
                throw new ParserException("Invalid ms-odraw format. The size of vertex structure must be equals 8 byte.");
            }

            for (var i = 0; i < numberVertices; i++)
            {
                var x = reader.ReadInt32();
                var y = reader.ReadInt32();

                var vertex = new PointF()
                {
                    X = x,
                    Y = y
                };

                vertices.Add(vertex);
            }

            return vertices;
        }

        private List<PathInfo> ParseSegments(BinaryReader reader)
        {
            var segments = new List<PathInfo>();

            var numberSegments = reader.ReadInt16();
            var maxNumberSegments = reader.ReadInt16();
            var segmentSize = reader.ReadInt16();

            if (numberSegments > maxNumberSegments)
            {
                throw new ParserException("Invalid ms-odraw format. The number of segments exceeds the limit.");
            }

            if (segmentSize != 2)
            {
                throw new ParserException("Invalid ms-odraw format. The size of segment structure must be equals 2 byte.");
            }

            for (var i = 0; i < numberSegments; i++)
            {
                var term = reader.ReadInt16();
                var type = term >> 13;

                if (!Enum.IsDefined(typeof(PathType), type))
                {
                    throw new ParserException($"Invalid ms-odraw format. The path type with code 0x{type:X2} is not recognized.");
                }

                var segment = new PathInfo()
                {
                    Type = (PathType)(term >> 13),
                    Segments = (short)(term & 0x1fff)
                };

                segments.Add(segment);
            }

            return segments;
        }
    }
}