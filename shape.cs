using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace APP1
{
    internal abstract class shape
    {
        public abstract double calcarea();
        
        public void printarea()
        {
            Console.WriteLine($"area: {calcarea()}");
        }
    }
}
