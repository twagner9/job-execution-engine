using System;
using System.Runtime.InteropServices;
using JobInterface;
namespace JobFactory 
{    
    public abstract class JobCreator
    {
        protected IJobGenerator gen;
        protected JobCreator(IJobGenerator gen)
        {
            this.gen = gen;
        }
        protected abstract IJob CreateJob();
    }
}

