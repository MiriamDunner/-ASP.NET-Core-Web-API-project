using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using clothes_project.Core.model;

namespace Project.Core.Service
{
    public interface ICoustomerService
    {
        public Task<IEnumerable<Coustomer>> GetCoustomerAsync();
        public Task<Coustomer> GetCoustomerAsync(string id);
        public Task<Coustomer> AddCoustomerAsync(Coustomer coustomer);
        public Task UpdateCoustomerAsync(string id, Coustomer coustomer);
        public Task<bool> DeleteCoustomerAsync(string id);

    }
}
