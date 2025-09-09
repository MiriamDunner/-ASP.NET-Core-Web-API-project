using Microsoft.Win32;
using Project.Core.Repositories;
using clothes_project.Core.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using Turn = clothes_project.Core.model.Turn;
using Microsoft.EntityFrameworkCore;

namespace Project.Data.Repositories
{
    public class TurnRepositories : ITurnRepositories
    {


        private DataContex _context;
        public TurnRepositories(DataContex contex)
        {
            _context = contex;
        }
        public async Task<IEnumerable <Turn>> GetTurnAsync()
        {
            return await _context.turn.Include(t=>t.hour).ToListAsync();
        }

        public async Task<Turn> GetTurnAsync(int status)
        {
            var turnsList = await _context.turn.Include(t => t.hour).ToListAsync();
            var index = turnsList.FindIndex(e => e.status.Equals(status));

            if (index >= 0)
            {
                return turnsList[index];
            }
            return null;
        }

        public async Task<Turn> AddTurnAsync(Turn turn)
        {
            _context.turn.ToList().Add(turn);
            await _context.SaveChangesAsync();
            return turn;
        }
        public async Task UpdateTurnAsync(int status, Turn turn)
        {
            var t =await _context.turn.ToListAsync();
            var index = t.FindIndex(e => e.status.Equals(status));
            t[index].id = turn.id;
            t[index].hour = turn.hour;
            t[index].status = turn.status;
            t[index].name = turn.name;
            await _context.SaveChangesAsync();
        }
       

        public async Task DeleteTurnAsync(int status)
        {
            var r = await _context.turn.ToListAsync();
            var index = r.FindIndex(e => e.status.Equals(status));
            if (index >= 0)
            {
                r[index].status = 0;
                            }
            await _context.SaveChangesAsync();
        }
    }
}
