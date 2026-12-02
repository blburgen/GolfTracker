
public class GolfScore
{
    public string PlayerName { get; set; }
    public int Score { get; set; }

    public void DisplayScore()
    {
        Console.WriteLine($"{PlayerName}: {Score} strokes");
    }
}
