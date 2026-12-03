using System.Text;
using JobInterface;

public class MathJob : IJob
{
    public long JobId {get;}
    private readonly char operation;
    private readonly double op1;
    private readonly double op2;

    public MathJob(char op, double operand1, double operand2)
    {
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