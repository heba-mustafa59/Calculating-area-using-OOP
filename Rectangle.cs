using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP1
{
    internal class Rectangle :shape
    {
       public int width {  get; set; }
       public int height { get; set; }

       
       public override double calcarea()
        {
            return width * height;
        }
          

    }
}
