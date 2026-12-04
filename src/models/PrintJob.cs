using JobExecutionEngine.src.interfaces.IJob;
using JobExecutionEngine.src.interfaces.Generator;
using JobExecutionEngine.src.models.Factory;

namespace JobExecutionEngine.src.models.Job
{
    public abstract class PrintJobCreator : JobCreator
    {
        public PrintJobCreator(IJobGenerator gen) : base(gen) {}
        protected override IJob CreateJob()
        {
            return new PrintJob(gen.NextId());
        }
    }
    public class PrintJob : IJob
    {
        public long JobId {get;}
        public PrintJob(long id)
        {
            JobId = id;
            Console.WriteLine($"Job ID: {JobId}");
        }
        public void Execute()
        {
            Console.WriteLine("Hello from PrintJob.Execute!");
        }
    }
}