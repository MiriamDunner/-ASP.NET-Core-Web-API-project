using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using clothes_project.Core.model;

namespace Project.Core.Repositories
{
    public interface IClothesRepositories
    {
        public Task<IEnumerable<Clothes>> GetClothesAsync();
        public Task <Clothes>  GetClothesAsync(int statusCloth);
        public Task< Clothes> AddClothesAsync(Clothes clothesi);
        public Task UpdateClothesAsync(int code, Clothes clothes);
        public Task deleteAsync(int code);


    }
}
