namespace CatMouseGame
{
    public class Game
    {
        private bool caught = false;
        public Player Cat { get; private set; }
        public Player Mouse { get; private set; }
        private int totalCells;
        private string logFile;

        public Game(int cells, string logFilePath)
        {
            totalCells = cells;
            logFile = logFilePath;
            Cat = new Player("Cat");
            Mouse = new Player("Mouse");

            File.WriteAllText(logFile, "Cat and Mouse\n\nCat Mouse Distance\n------------------\n");
        }
        /// <summary>
        /// ///
        /// </summary>
        /// <param name="command"></param>
        public void ProcessCommand(string command)
        {
            command = command.Trim();
            if (string.IsNullOrEmpty(command)) return;

            if (command.StartsWith("C"))
            {
                int steps = int.Parse(command.Substring(1).Trim());
                Cat.Move(steps, totalCells);
            }
            else if (command.StartsWith("M"))
            {
                int steps = int.Parse(command.Substring(1).Trim());
                Mouse.Move(steps, totalCells);
            }
            else if (command.StartsWith("P"))
            {
                PrintStatus();
            }

            CheckCaught();
        }
    
        private void PrintStatus()
        {
            string catPos = Cat.State == PlayerState.InGame ? Cat.Position.ToString() : "??";
            string mousePos = Mouse.State == PlayerState.InGame ? Mouse.Position.ToString() : "??";
            string distance = (Cat.State == PlayerState.InGame && Mouse.State == PlayerState.InGame && !caught)
    ? CalculateDistance().ToString()
    : "";

            File.AppendAllText(logFile, $"{catPos}     {mousePos}      {distance}\n");

        }

        private int CalculateDistance()
        {
            int diff = Math.Abs(Cat.Position - Mouse.Position);
            return Math.Min(diff, totalCells - diff);
        }

        private void CheckCaught()
        {
            if (caught) return; 

            if (Cat.State == PlayerState.InGame && Mouse.State == PlayerState.InGame && Cat.Position == Mouse.Position)
            {
                Cat.State = PlayerState.Winner;
                Mouse.State = PlayerState.Loser;

                File.AppendAllText(logFile, "------------------\n\n");
                File.AppendAllText(logFile, $"Distance traveled:   Mouse    Cat\n                      {Mouse.DistanceTraveled}       {Cat.DistanceTraveled}\n\n");
                File.AppendAllText(logFile, $"Mouse caught at: {Mouse.Position}\n");

                caught = true; 
            }
        }


        public void EndGame()
        {
            if (!caught) 
            {
                File.AppendAllText(logFile, "------------------\n\n");
                File.AppendAllText(logFile, $"Distance traveled:   Mouse    Cat\n                      {Mouse.DistanceTraveled}       {Cat.DistanceTraveled}\n\n");
                File.AppendAllText(logFile, "Mouse evaded Cat\n");
            }
        }

    }
}
