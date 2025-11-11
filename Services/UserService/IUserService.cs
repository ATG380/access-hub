using AccssesHab.Models;

namespace AccssesHab.Services;

public interface IUserService
{
    public bool LoginUser(string login, string password, out User? user);
    public bool SingUpUser(string name, string login, string hashPassword);
    public void AddUser(User user);
    public List<User> GetUsers();
    public void UpdateUser(User user);
    public void RemoveUser(User user);
}