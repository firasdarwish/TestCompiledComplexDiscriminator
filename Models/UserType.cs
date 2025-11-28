using Ardalis.SmartEnum;

namespace TestCompiledComplexDiscriminator.Models;

public sealed class UserType : SmartEnum<UserType>
{
    public static readonly UserType Normal = new("Normal", 1);
    public static readonly UserType Admin = new("Admin", 2);
    

    public UserType(string name, int value) : base(name, value)
    {
    }
}