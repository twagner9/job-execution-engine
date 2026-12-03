namespace JobInterface {
    public interface IJob
    {
        public long JobId {get; }
        void Execute();
    }
}