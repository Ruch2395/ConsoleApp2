public class Program
{
    public static void Main(string[] args)
    {
        int targetCount = int.Parse(Console.ReadLine());
        int batch1 = int.Parse(Console.ReadLine());
        int batch1Cost = int.Parse(Console.ReadLine());
        int batch2 = int.Parse(Console.ReadLine());
        int batch2Cost = int.Parse(Console.ReadLine());
        int result = CalculateCombination(targetCount, batch1, batch1Cost, batch2, batch2Cost);
        Console.WriteLine(result);
    }

    static int CalculateCombination(int targetCount, int batch1, int batch1Cost, int batch2, int batch2Cost)
    {
        List<int> result = new List<int>();
        for (int i = 0; i <= targetCount / batch1; i++)
        {
            for (int j = 0; j <= targetCount / batch2; j++)
            {
                if (i * batch1 + j * batch2 == targetCount)
                {
                    int totalCost = i * batch1Cost + j * batch2Cost;
                    result.Add(totalCost);
                }
            }
        }
        return result.Min();
    }
}

