using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceMultipla.Devices
{
    internal class Printer : Device, IPrinter
    {
        public override void ProcessDoc(string document)
        {
            Console.WriteLine("Printe processing: " + document);
        }

        public void Print(string document)
        {
            Console.WriteLine("Scanner scan result");
        }
    }
}
