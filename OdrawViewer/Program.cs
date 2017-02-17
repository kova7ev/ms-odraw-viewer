using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using OdrawFramework;
using OdrawFramework.Export;

namespace OdrawViewer
{
    class Program
    {
        static void Main(string[] args)
        {
            var container = DrawingContainer.Parse("../../../../properties.bin");
            container.Export(ExportType.Png, 960, 720, "C:/Work/result.png");
        }
    }
}