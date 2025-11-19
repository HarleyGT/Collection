using System.Reflection.Metadata;

namespace InterfaceMultipla.Devices
{
    internal class ComboDevice : Device, IScanner, IPrinter
    {

        public override void ProcessDoc(string document)
        {
            Console.WriteLine("ComboDevice rpocessing " + document);
        }

        public string Scan()
        {
            return "ComboDevice scan result ";
        }
        public void Print(string document)
        {
            Console.WriteLine("ComboDevice print " + document);
        }
    }
}
