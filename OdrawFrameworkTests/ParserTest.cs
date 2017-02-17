using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OdrawFramework;
using OdrawFramework.Exception;
using OdrawFramework.Model;

namespace OdrawFrameworkTests
{
    [TestClass]
    public class ParserTest
    {
        [TestMethod]
        public void ReadOpid()
        {
            try
            {
                var container = DrawingContainer.Parse("../../data/properties.bin.valid");
                Assert.AreEqual(container.VerticesOpid.FValue, 0x0145);
                Assert.AreEqual(container.VerticesOpid.FBid, false);
                Assert.AreEqual(container.VerticesOpid.FComplex, true);
            }
            catch (ParserException ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        public void ReadNumberVertices()
        {
            try
            {
                var container = DrawingContainer.Parse("../../data/properties.bin.valid");
                Assert.AreEqual(container.VerticesDataSize, 718);
            }
            catch (ParserException ex)
            {
                Assert.Fail(ex.Message);
            }
        }
    }
}