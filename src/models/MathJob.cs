using JobExecutionEngine.src.interfaces.IJob;
using JobExecutionEngine.src.interfaces.Generator;
using JobExecutionEngine.src.models.Factory;

namespace JobExecutionEngine.src.models.Job
{
    public class MathJobCreator : JobCreator
    {
        private readonly char operation;
        private readonly double operand1, operand2;
        public MathJobCreator(IJobGenerator gen, char operation, double operand1, double operand2) : base(gen)
        {
            this.operation = operation;
            this.operand1 = operand1;
            this.operand2 = operand2;
        }
        protected override IJob CreateJob()
        {
            return new MathJob(gen.NextId(), operation, operand1, operand2);
        }
    }
    public class MathJob : IJob
    {
        public long JobId {get;}
        private readonly char operation;
        private readonly double op1;
        private readonly double op2;

        public MathJob(long id, char op, double operand1, double operand2)
        {
            JobId = id;
            operation = op;
            op1 = operand1;
            op2 = operand2;
            Console.WriteLine($"Job ID: {JobId}");
        }
        public void Execute()
        {
            double result = 0.0;
            switch(operation)
            {
                case '+':
                    result = op1 + op2;
                    break; 
                case '-':
                    result = op1 - op2;
                    break;
                case '*':
                    result = op1 * op2;
                    break;
                case '/':
                    if (op2 == 0)
                        throw new ArgumentException("Error: cannot divide by 0!");
                    result = op1 / op2;
                    break;
                default:
                    throw new ArgumentException("Error: invalid operation given!");
            }

            Console.WriteLine($"Result: {result}");
        }
    }
}