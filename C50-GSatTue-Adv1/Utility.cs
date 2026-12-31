using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace C50_GSatTue_Adv1
{
    internal class Utility
    {
        public static void Swap<T>(ref T x, ref T y)
        {
            (x, y) = (y, x);
        }
        public static T FindMax<T>(T x, T y) where T : IComparable
        {
            return x.CompareTo(y) >= 0 ? x : y ;
        }
    }
}
