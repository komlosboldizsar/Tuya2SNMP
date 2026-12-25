using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tuya2SNMP.WLed
{
    public class WLedSegmentDps
    {

        // Basic
        public const int DP_ON = 300;
        public const int DP_BRI = 301;

        // Size and layout
        public const int DP_START = 311;
        public const int DP_STOP = 312;
        public const int DP_LEN = 313;
        public const int DP_GRP = 314;
        public const int DP_SPC = 315;
        public const int DP_REV = 316;
        public const int DP_MI = 317;

        // Effect
        public const int DP_OF = 321;
        public const int DP_FX = 322;
        public const int DP_SX = 323;
        public const int DP_IX = 324;
        public const int DP_C1 = 331;
        public const int DP_C2 = 332;
        public const int DP_C3 = 333;
        public const int DP_O1 = 341;
        public const int DP_O2 = 342;
        public const int DP_O3 = 343;

        // Color
        public const int DP_PAL = 400;
        public const int DP_COL_PRI_R = 411;
        public const int DP_COL_PRI_G = 412;
        public const int DP_COL_PRI_B = 413;
        public const int DP_COL_SEC_R = 421;
        public const int DP_COL_SEC_G = 422;
        public const int DP_COL_SEC_B = 423;
        public const int DP_COL_TER_R = 431;
        public const int DP_COL_TER_G = 432;
        public const int DP_COL_TER_B = 433;

    }
}
