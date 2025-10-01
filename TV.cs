

class TV
{
    private int _volume = 100;

    public void SetVolume(int newVolume)
    {
        if (newVolume >= 0 && newVolume <= 100)
        {
            _volume = newVolume;
            Console.WriteLine($"Громкость - {_volume}");
        }
        else
        {
            Console.WriteLine($"Грокость должна быть от 0 до 100");
        }
    }
}