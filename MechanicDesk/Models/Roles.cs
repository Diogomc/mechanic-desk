namespace MechanicDesk.Models;

public static class Roles
{
    public const string Manager = "manager";
    public const string Mechanic = "mechanic";
    public const string Client = "client";


    public static readonly string[] All = { Manager, Mechanic, Client };
}
