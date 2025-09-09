using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using clothes_project.Model;

namespace Project.Core.Repositories
{
    public interface IUserRepository
    {
        public Task<User> GetByUserNameAsync(string userName,string Password);
        public Task<User> AddUserAsync(User user);
    }
}
