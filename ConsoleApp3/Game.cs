namespace CatMouseGame
{
    public class Game
    {
        private bool caught = false;
        public Player Cat { get; private set; }
        public Player Mouse { get; private set; }
        
        public Player Dog {get; private set; }

        private int totalCells;
        private string logFile;

        public Game(int cells, string logFilePath)
        {
            totalCells = cells;
            logFile = logFilePath;
            Cat = new Player("Cat");
            Mouse = new Player("Mouse");
            Dog = new Player("Dog");

            File.WriteAllText(logFile, "Cat and Mouse\n\nCat Mouse Distance\n------------------\n");
        }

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
            string dogPos = Dog.State == PlayerState.InGame ? Dog.Position.ToString() : "??";
            string distance = (Cat.State == PlayerState.InGame && Mouse.State == PlayerState.InGame && !caught)
    ? CalculateDistance().ToString()
    : "";

            File.AppendAllText(logFile, $"{catPos}     {mousePos}    {dogPos}    {distance}\n");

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
                caught = true;
                File.AppendAllText(logFile, $"Кот словил мышь");
                return;
            }

            if (Dog.State == PlayerState.InGame && Cat.State == PlayerState.InGame && Dog.Position == Cat.Position);
            {
                Dog.State = PlayerState.Winner;
                Cat.State = PlayerState.Loser;
                caught = true;
                File.AppendAllText(logFile, $"Собака словила Кота");
            }
        }


        public void EndGame()
        {
            if (!caught) 
            {
                File.AppendAllText(logFile, "------------------\n\n");
                File.AppendAllText(logFile, $"Distance traveled:   Mouse    Cat     Dog\n                      {Mouse.DistanceTraveled}       {Cat.DistanceTraveled}\n\n");
                File.AppendAllText(logFile, "Mouse evaded Cat\n");
            }
        }

    }
}
