using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using clothes_project.Model;

namespace Project.Core.Service
{
    public interface IUserService
    {
        public Task<User> GetByUserNameAsync(string userName,string password);
        public Task<User> AddUserAsync(User user);
    }
}

