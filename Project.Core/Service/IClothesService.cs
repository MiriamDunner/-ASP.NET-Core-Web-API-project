using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using clothes_project.Core.model;

namespace Project.Core.Service
{
    public interface IClothesService
    {
       public Task<IEnumerable<Clothes>> GetClothesAsync();
       public Task<Clothes> GetClothesAsync(int statusCloth);
       public Task<Clothes> AddClothesAsync(Clothes clothesi);
       public Task UpdateClothesAsync(int code, Clothes clothesi);
       public Task<bool> DeleteAsync(int code); 
    }
}
