using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    internal class Pair<TKey,TValue>
    {
        public TKey First { get; set; } 
        public TValue Second { get; set; } 
        public Pair(TKey first, TValue second)
        {
            First = first;
            Second = second;
        }
        public override string ToString()
        {
            return $"First : {First} , Second: {Second}";
        }
       
    }
}
