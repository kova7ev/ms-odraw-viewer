using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OdrawFramework.Model
{
    public enum PathType
    {
        LineTo = 0x00000000, 
        CurveTo = 0x00000001, 
        MoveTo = 0x00000002,
        Close = 0x00000003,
        End = 0x00000004
    }
}
