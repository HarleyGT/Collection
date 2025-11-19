namespace DesafioDictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> sumVotePerCandidat = new Dictionary<string, int>();

            Console.Write("Enter file full path: ");
            string path = Console.ReadLine();

            try
            {
                //FileInfo fileInfo = new FileInfo(path);
                string[] linesIn = File.ReadAllLines(path);

                foreach(string line in linesIn)
                {
                    string[] parts = line.Split(",");
                    string candidate = parts[0];
                    int vote = int.Parse(parts[1]);
                    if (sumVotePerCandidat.ContainsKey(candidate))
                    {
                        sumVotePerCandidat[candidate] += vote;
                    }
                    else
                    {
                        sumVotePerCandidat[candidate] = vote;
                    }
                }

                foreach (KeyValuePair<string, int> item in sumVotePerCandidat)
                {
                    Console.WriteLine($"{item.Key}: {item.Value}");
                }
                
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
