using JobInterface;
public class PrintJob : IJob
{
    public long JobId {get;}
    public PrintJob()
    {
        Console.WriteLine($"Job ID: {JobId}");
    }
    public void Execute()
    {
        Console.WriteLine("Hello from PrintJob.Execute!");
    }
}