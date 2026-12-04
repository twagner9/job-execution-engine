using System;
using System.Runtime.InteropServices;
using JobExecutionEngine.src.interfaces.Generator;
using JobExecutionEngine.src.interfaces.IJob;

namespace JobExecutionEngine.src.models.Factory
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

