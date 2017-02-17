using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OdrawFramework.Model
{
    public class Opid
    {
        public int FValue { get; set; }
        public bool FBid { get; set; }
        public bool FComplex { get; set; }

        public override string ToString()
        {
            return $"opid {{FValue=0x{FValue:X2}, FBid={FBid}, FComplex={FComplex}}}";
        }
    }
}
