using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using OdrawFramework;
using OdrawFramework.Exception;
using OdrawFramework.Export;

namespace OdrawViewer
{
    class Program
    {
        private static readonly int _width = 960;
        private static readonly int _height = 720;

        static void Main(string[] args)
        {
            if (args.Length != 4 || args[0] != "-i" || args[2] != "-o")
            {
                Console.WriteLine("The syntax of the command is incorrect. Use OdrawViewer -i <path_to_msodraw> -o <path_to_output.png>");
                return;
            }

            try
            {
                var container = DrawingContainer.Parse(args[1]);
                container.Export(ExportType.Png, _width, _height, args[3]);
            }
            catch (ParserException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}