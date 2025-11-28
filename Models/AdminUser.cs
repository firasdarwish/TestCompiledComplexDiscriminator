namespace TestCompiledComplexDiscriminator.Models;

public sealed class AdminUser : BaseUser
{
    public override UserType UserType { get; protected set; } =  UserType.Admin;

    public string? PhoneNumber { get; set; }
}