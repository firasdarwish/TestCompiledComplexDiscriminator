namespace TestCompiledComplexDiscriminator.Models;

public abstract class BaseUser
{
    public int Id { get; set; }
    public abstract UserType UserType { get; protected set; }
    public string Name { get; set; } = null!;
}