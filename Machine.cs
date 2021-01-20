using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Pinball
{
    public class Machine
    {
        public string ShortName;
        public string LongName;
        public bool OutOfOrder;
        public bool Busy;

        public bool isSame(Machine M)
        {
            if (M.ShortName == ShortName && M.LongName == LongName) return true;
            return false;
        }
    }
}
