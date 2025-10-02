namespace CatMouseGame
{
    class Program
    {
        static void Main()
        {
            string folderPath = @"C:\Users\PC\source\repos\ConsoleApp3\ConsoleApp3";
            string[] inputFiles = { "ChaseData.txt", "ChaseData1.txt", "ChaseData2.txt" };
            string[] logFiles = { "PursuitLog.txt", "PursuitLog1.txt", "PursuitLog2.txt" };

            for (int i = 0; i < inputFiles.Length; i++)
            {
                string inputPath = Path.Combine(folderPath, inputFiles[i]);
                string logPath = Path.Combine(folderPath, logFiles[i]);

                if (!File.Exists(inputPath))
                {
                    Console.WriteLine($"Файл {inputPath} не найден.");
                    continue;
                }

                string[] lines = File.ReadAllLines(inputPath);
                int totalCells = int.Parse(lines[0]);

                Game game = new Game(totalCells, logPath);

                for (int j = 1; j < lines.Length; j++)
                {
                    game.ProcessCommand(lines[j]);
                }

                game.EndGame();
            }


            Console.WriteLine("Игры завершены. Логи записаны в файлы PursuitLog*.txt");
        }
    }
}
