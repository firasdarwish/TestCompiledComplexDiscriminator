namespace TestCompiledComplexDiscriminator.Models;

public sealed class NormalUser : BaseUser
{
    public override UserType UserType { get; protected set; } = UserType.Normal;

    public string? Email { get; set; }
}