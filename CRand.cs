namespace PerlinNoiseTset;


public sealed class CRand
{
    private const int Degree = 31;
    private const int Separation = 3;

    private readonly uint[] _state = new uint[Degree];
    private int _front = Separation;
    private int _rear = 0;

    public CRand(uint seed)
    {
        if (seed == 0) seed = 1;

        int word = (int)seed;
        _state[0] = (uint)word;
        for (int i = 1; i < Degree; i++)
        {
            int hi = word / 127773;
            int lo = word % 127773;
            word = 16807 * lo - 2836 * hi;
            if (word < 0) word += 2147483647;
            _state[i] = (uint)word;
        }

        for (int i = 0; i < Degree * 10; i++) Next();
    }

    public int Next()
    {
        unchecked { _state[_front] += _state[_rear]; }
        int result = (int)(_state[_front] >> 1);

        if (++_front >= Degree) _front = 0;
        if (++_rear >= Degree) _rear = 0;

        return result;
    }
}
