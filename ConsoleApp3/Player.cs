namespace CatMouseGame
{
    public enum PlayerState
    {
        NotInGame,
        InGame,
        Winner,
        Loser
    }

    public class Player
    {
        public string Name { get; private set; }
        public int Position { get; private set; } = -1; 
        public int DistanceTraveled { get; private set; } = 0;
        public PlayerState State { get; set; } = PlayerState.NotInGame;

        public Player(string name)
        {
            Name = name;
        }

        public void Move(int steps, int totalCells)
        {
            if (State == PlayerState.NotInGame)
            {
                Position = ((steps - 1 + totalCells) % totalCells) + 1;
                State = PlayerState.InGame;
            }
            else
            {
                Position = ((Position - 1 + steps) % totalCells + totalCells) % totalCells + 1;
                DistanceTraveled += Math.Abs(steps);
            }
        }
    }
}
