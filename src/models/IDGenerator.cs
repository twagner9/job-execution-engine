public class IDGenerator
{
    private readonly Random rnd;
    private readonly HashSet<long> usedIds; // Sloppy but currently sufficient way to verify that the ID is not already used. Not thread safe.
    public IDGenerator() 
    {
        rnd = new();
        usedIds = [];
    }
    public long GenerateJobId()
    {
        Random rnd = new();
        long newId = rnd.NextInt64(1, long.MaxValue);
        while (usedIds.Contains(newId))
        {
            newId = rnd.NextInt64(1, long.MaxValue);
        }
        return newId;
    }

    public static long ReturnNewJobId()
    {
        IDGenerator gen = new();
        return gen.GenerateJobId();
    }
}