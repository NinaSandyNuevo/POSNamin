using EventDriven.Project.BusinessModel.Repository;
using EventDriven.Project.Model;

namespace EventDriven.Project.BusinessModel.Controller
{
    public class UserController
    {
        private UserRepository userRepository;

        public UserController()
        {
            userRepository = new UserRepository();
        }

        public UserModel Login(string username, string password)
        {
            return userRepository.ValidateUser(username, password);
        }
    }
}
