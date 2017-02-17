using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OdrawFramework.Model
{
    public class PathInfo
    {
        public PathType Type { get; set; }
        public short Segments { get; set; }

        public override string ToString()
        {
            return $"path {{Type={Type}, Segments={Segments}}}";
        }
    }
}