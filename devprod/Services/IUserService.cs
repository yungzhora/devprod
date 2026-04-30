using devprod.Models;

namespace devprod.Services
{
    public interface IUserService
    {
        List<User> GetAll();
        User GetById(int id);
        User Create(User user);
        User Update(int id, User user);
        void Delete(int id);
    }
}