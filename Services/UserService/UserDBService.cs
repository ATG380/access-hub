using AccssesHab.Data;
using AccssesHab.Models;

namespace AccssesHab.Services;

public class UserDBService : IUserService
{
    private readonly IPasswordHasher m_PasswordHasher;
    
    public UserDBService(IPasswordHasher passwordHasher)
    {
        m_PasswordHasher = passwordHasher;
    }
   
    public bool LoginUser(string login, string password, out User? user)
    {
        user = null;
        using (AppDBContext db = new AppDBContext())
        {
            var findedUser = db.Users.FirstOrDefault(x => x.Login == login);
            if (findedUser == null) return false;
            if (!m_PasswordHasher.VerifyPassword(password, findedUser.HashedPassword)) return false;
            user = findedUser;
            return true;
        }
    }
    public bool SingUpUser(string name, string login, string hashPassword)
    {
        using (AppDBContext db = new AppDBContext())
        {
            var findedUser = db.Users.FirstOrDefault(x => x.Login == login);
            if (findedUser != null) return false;
            var user = new User(name, login, hashPassword);
            db.Users.Add(user);
            db.SaveChanges();
            return true;
        }
    }

    
    public void AddUser(User user)
    {
        using (AppDBContext db = new AppDBContext())
        {
            db.Users.Add(user);
            db.SaveChanges();
        }
    }

    public List<User> GetUsers()
    {
        using (AppDBContext db = new AppDBContext())
        {
            var users = db.Users.ToList();
            return users;
        }
    }

    public void UpdateUser(User user)
    {
        using (AppDBContext db = new AppDBContext())
        {
            db.Users.Update(user);
            db.SaveChanges();
        }
    }


    public void RemoveUser(User user)
    {
        using (AppDBContext db = new AppDBContext())
        {
            var findedUser = db.Users.FirstOrDefault(x => x.Id == user.Id);
            if (findedUser != null)
            {
                db.Users.Remove(findedUser);
                db.SaveChanges();
            }
        }
    }
}