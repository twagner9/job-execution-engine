using JobInterface;

public class JobQueue
{
    private readonly Queue<IJob> jobs;
    private readonly IDGenerator gen;

    public JobQueue()
    {
        jobs = new();
        gen = new();
    }

    public void AddJob(IJob newJob)
    {
        jobs.Enqueue(newJob);
    }

    public Queue<IJob> GetQueue()
    {
        return jobs;
    }

    // As of now, do sequential; the queue order will always be the order. This will later
    // be chagned when jobs can run concurrently, and will require the specific job or job ID
    public void FinishJob()
    {
        
    }
}