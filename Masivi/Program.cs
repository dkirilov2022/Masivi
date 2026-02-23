namespace Masivi;

class Program
{
    static void Main(string[] args)
    {
        string[] masivi = Console.ReadLine().Split(' ');

        while (true)
        {
            string[] cmd = Console.ReadLine().Split(' ');
            string command = cmd[0];
            
            if (command.ToLower() == "end")
            {
                break;
            }

            switch (command)
            {
                case "Reverse":
                {
                    Array.Reverse(masivi);
                    break;
                }
                case "Distinct":
                {
                    masivi = masivi.Distinct().ToArray();
                    break;
                }
                case "Replace":
                {
                    int arg1 = int.Parse(cmd[1]);
                    string arg2 = cmd[2];
                    masivi[arg1] = arg2;
                    break;
                }
            }
        }

        Console.WriteLine(string.Join(" ", masivi));
    }
}