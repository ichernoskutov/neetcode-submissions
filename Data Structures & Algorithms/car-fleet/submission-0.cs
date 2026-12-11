public class Solution {
    public int CarFleet(int target, int[] position, int[] speed) 
    {
        var cars = new List<(int Position, int Speed)>();

        for (var i = 0; i < position.Length; i++)
        {
            cars.Add((position[i], speed[i]));
        }

        cars = cars.OrderByDescending(x => x.Position).ToList();

        var result = 0;
        for (var i = 0; i < cars.Count; i++)
        {
            var time = (double)(target - cars[i].Position) / cars[i].Speed;
            while (i < cars.Count - 1 && time >= (double)(target - cars[i + 1].Position) / cars[i + 1].Speed)
            {
                i++;
            }

            result++;
        }

        return result;
    }
}
