namespace JobExecutionEngine.src.interfaces.IJob
{
    public interface IJob
    {
        public long JobId { get; }
        void Execute();
    }
}