namespace MechanicDesk.Models;

public static class Roles
{
    public const string User = "manager";
    public const string Manager = "mechanic";


    public static readonly string[] All = { User, Manager };
}
