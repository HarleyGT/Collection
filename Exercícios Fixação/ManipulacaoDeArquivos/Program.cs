using System;
using System.IO;
using System.Reflection;
namespace ManipulacaoDeArquivos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            string sourcePath = @"C:\Users\harley.goncalves_gru\Desktop\Data.txt";
            string targetPath = @"C:\Users\harley.goncalves_gru\Desktop\Data2.txt";

            try
            {
                FileInfo fileInfo = new FileInfo(sourcePath);
                fileInfo.CopyTo(targetPath);
                string[] lines = File.ReadAllLines(sourcePath);
                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("An error occurred");
                Console.WriteLine(e.Message);
            }
            */

            //==================================================================

            /*string path = @"C:\Users\harley.goncalves_gru\Desktop\Data.txt";
            //FileStream fs = null;
            StreamReader sr = null;

            try
            {
                //fs = new FileStream(path, FileMode.Open);
                sr = File.OpenText(path);
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    Console.WriteLine(line);
                }   
            }
            catch(IOException e)
            {
                Console.WriteLine("An error ocurred");
                Console.WriteLine(e.Message);
            }
            finally
            {
                if(sr != null)sr.Close();
                //if(fs != null)fs.Close();
            }
            */




            string sourcePath = @"C:\Users\harley.goncalves_gru\Desktop\Data.txt";

            string line;
            try
            {
                using (StreamReader sr = File.OpenText(sourcePath))
                {
                    //line = sr.ReadLine();
                    line = sr.ReadToEnd();
                }

                string targetPath = $@"C:\Users\harley.goncalves_gru\Desktop\Data1.txt";
                using (StreamWriter sw = File.AppendText(targetPath))
                {
                    sw.WriteLine(line.ToUpper());
                }

                Console.WriteLine(line);
            }
            catch (IOException e)
            {
                Console.WriteLine("An error ocurred");
                Console.WriteLine(e.Message);
            }
        }
    }
}
