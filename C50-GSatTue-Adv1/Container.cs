using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    internal class Container<T> 
    {
        List<T> items = new List<T>();
        
        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int id)
        {
            if(id>0 & id < items.Capacity)
            return items[id];
            throw new ArgumentOutOfRangeException();
        }

       public T SafeList(int idx)
        {
            if (idx >= items.Capacity || idx < 0) return default;
            return items[idx];
        }



    }
}
