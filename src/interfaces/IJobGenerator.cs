using System.Data.Common;

namespace JobExecutionEngine.src.interfaces.Generator {
    public interface IJobGenerator
    {
        long NextId();
    }
}