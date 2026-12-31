using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_Adv1
{
    internal interface IRepository<T>
    {
        public List<T> list { get; set; }
        public T Get(int id);
        public void Add(T other);
        public void Remove(int id);
        
        
    }
}
