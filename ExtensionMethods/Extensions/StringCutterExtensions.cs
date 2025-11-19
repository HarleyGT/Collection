using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System
{
    static class StringCutterExtensions
    {
        public static string Cut(this string strObj, int cuttingCount) 
        {
            if(strObj.Length <= cuttingCount)
            {
                return strObj;
            }else
            {
                return strObj.Substring(0,cuttingCount) + "...";
            }
        }
    }
}
