public class RandomNumberService
: IRandomNumberService
{
    private readonly Random _random = new();
    private readonly int _randomNumber;

    public RandomNumberService()
    {
        _randomNumber = _random.Next(1, 100);
    }

    public int GetRandomNumber() => _randomNumber;

}