namespace APB2.main.containers.exception;

public class OverfillException : Exception
{
    public OverfillException(string message = "Container overfilled!") : base(message)
    {
    }
}