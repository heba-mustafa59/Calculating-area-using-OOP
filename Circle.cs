using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP1
{
    internal class Circle:shape
    {
       public int r {  get; set; }

        public override double calcarea()
        {
            return r * 3.14 * r;
        }
       
    }
}
