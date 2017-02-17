using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OdrawFramework;
using OdrawFramework.Model;

namespace OdrawFrameworkTests
{
    [TestClass]
    public class ODrawFormat
    {
        [TestMethod]
        public void ReadOpid()
        {
            using (var fs = File.Open("../../data/properties.bin", FileMode.Open))
            {
                var reader = new BinaryReader(fs);
                var value = reader.ReadInt16();

                var opid = new Opid()
                {
                    FValue = value & 0x3fff,
                    FBid = (value & 0x4000) > 0,
                    FComplex = (value & 0x8000) > 0
                };

                Assert.AreEqual(opid.FValue, 0x0145);
                Assert.AreEqual(opid.FBid, false);
                Assert.AreEqual(opid.FComplex, true);
            }
        }

        [TestMethod]
        public void ReadNumberVertices()
        {
            using (var fs = File.Open("../../data/properties.bin", FileMode.Open))
            {
                var reader = new BinaryReader(fs);

                reader.ReadInt16();
                var vertices = reader.ReadInt32();
                Assert.AreEqual(vertices, 718);
            }
        }
    }
}