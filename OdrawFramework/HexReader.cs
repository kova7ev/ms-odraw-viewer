using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OdrawFramework
{
    public class HexReader : BinaryReader
    {
        private byte[] _a16 = new byte[2];
        private byte[] _a32 = new byte[4];
        private byte[] _a64 = new byte[8];
        public HexReader(Stream stream)  : base(stream) { }
        public override int ReadInt32()
        {
            _a32 = ReadBytes(4);
            Array.Reverse(_a32);
            return BitConverter.ToInt32(_a32, 0);
        }

        public override short ReadInt16()
        {
            _a16 = ReadBytes(2);
            Array.Reverse(_a16);
            return BitConverter.ToInt16(_a16, 0);
        }
        public override long ReadInt64()
        {
            _a64 = ReadBytes(8);
            Array.Reverse(_a64);
            return BitConverter.ToInt64(_a64, 0);
        }
        public override uint ReadUInt32()
        {
            _a32 = base.ReadBytes(4);
            Array.Reverse(_a32);
            return BitConverter.ToUInt32(_a32, 0);
        }
    }
}
