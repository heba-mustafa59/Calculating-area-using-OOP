using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP1
{
    internal class Triangle:shape
    {
        public int h {  get; set; }
        public int l { get; set; }
        public override double calcarea()
        {
            return 0.5 * h * l;
        }
    }
}
