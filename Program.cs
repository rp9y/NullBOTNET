using System;
using System.Threading.Tasks;
using NullBOTNET.Core;

namespace NullBOTNET
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Title = "NullBOTNET";
            Console.WriteLine(",--.  ,--.        ,--.,--.  ,-----.   ,-----. ,--------.,--.  ,--.,------.,--------.");
			Console.WriteLine("|  ,'.|  |,--.,--.|  ||  |  |  |) /_ '  .-.  ''--.  .--'|  ,'.|  ||  .---''--.  .--'");
			Console.WriteLine("|  |' '  ||  ||  ||  ||  |  |  .-.  \|  | |  |   |  |   |  |' '  ||  `--,    |  |");
			Console.WriteLine("|  | `   |'  ''  '|  ||  |  |  '--' /'  '-'  '   |  |   |  | `   ||  `---.   |  |");
			Console.WriteLine("`--'  `--' `----' `--'`--'  `------'  `-----'    `--'   `--'  `--'`------'   `--'");
            Console.WriteLine("Choose mode to run:");
            Console.WriteLine("1. C2 Server");
            Console.WriteLine("2. Bot Client");
			Console.WriteLine("---------------------");
            Console.Write("Enter: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Title = "NullBOTNET - C2 Server";
                Server c2Server = new Server();
                await c2Server.Start();
            }
            else if (choice == "2")
            {
                Console.Title = "NullBOTNET - Bot Client";
                Client botClient = new Client();
                await botClient.Start();
            }
            else
            {
                Console.WriteLine("Invalid choice. Exiting.");
            }

            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}