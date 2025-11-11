using System.ComponentModel.DataAnnotations.Schema;

namespace AccssesHab.Models;

public class User
{
    public int Id { get;  private set; }
    public string Name { get; private  set; }
    public string Login { get; private  set; }
    public string HashedPassword { get; private  set; }
   
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime CreatedAt { get; private set; }

    public User(string name, string login, string hashedPassword)
    {
        Name = name;
        Login = login;
        HashedPassword = hashedPassword;
    }

    public string ToDebugString()
    {
        return $"Id: {Id}, Name: {Name}, Email: {Login}, HashedPassword: {HashedPassword}, CreatedAt: {CreatedAt}";
    }
}