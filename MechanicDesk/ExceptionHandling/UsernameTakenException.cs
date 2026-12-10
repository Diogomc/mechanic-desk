namespace MechanicDesk.ExceptionHandling;

public class UsernameTakenException : Exception
{
    public UsernameTakenException() : base("Username already existis")
    {

    }
}
