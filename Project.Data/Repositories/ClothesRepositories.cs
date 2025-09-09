using Project.Core.Repositories;
using clothes_project.Core.model;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Project.Data.Repositories
{
    public class ClothesRepositories : IClothesRepositories
    {
        private DataContex _context;
        public ClothesRepositories(DataContex contex)
        {
            _context = contex;
        }
        public async Task<IEnumerable<Clothes>>GetClothesAsync()
        {
           
            return await _context.clothes.Include(c=>c.nameCloth).ToListAsync();
        }

        public async Task<Clothes> GetClothesAsync(int statusOfCloth)
        {
            return await _context.clothes.Include(g => g.nameCloth).FirstOrDefaultAsync(e => e.statusCloth.Equals(statusOfCloth));
        }

        public async Task< Clothes> AddClothesAsync(Clothes clothesi)
        {
            _context.clothes.ToList().Add(clothesi);
            await _context.SaveChangesAsync();
            return clothesi;
        }
        public async Task UpdateClothesAsync(int code, Clothes clothesi)
        {
            var t=await _context.clothes.ToListAsync();
            var index =t.FindIndex(e => e.code.Equals(code));
            t[index].code = clothesi.code;
            t[index].statusCloth = clothesi.statusCloth;
            t[index].nameCloth = clothesi.nameCloth;
            await _context.SaveChangesAsync();

        }
        public async Task deleteAsync(int code)
        {
            var t= await _context.clothes.ToListAsync();
            var index =t.FindIndex(e => e.code.Equals(code));
            t.ToList().RemoveAt(index);
          _context.clothes.ToList().RemoveAt(index);
            await _context.SaveChangesAsync();
        }
    }

}
