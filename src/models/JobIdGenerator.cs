using JobExecutionEngine.src.interfaces.Generator;

namespace JobExecutionEngine.src.models.Generator {
    public sealed class JobIdGenerator : IJobGenerator
    {
        private readonly HashSet<long> _usedIds = [];
        private readonly Random _random = new();
        public long NextId() 
        {
            long id;

            // Good case for do-while: must ALWAYS execute RNG at least one time
            do
            {
                id = _random.NextInt64(1, long.MaxValue);
            }
            while (!_usedIds.Add(id));

            return id;
        }
    }
}