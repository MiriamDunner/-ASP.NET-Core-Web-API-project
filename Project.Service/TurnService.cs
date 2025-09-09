using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using Project.Core.Repositories;
using Project.Core.Service;
using System.Collections;
using clothes_project.Core.model;



namespace Project.Service
{

    public class TurnService : ITurnService
    {
        private readonly ITurnRepositories _turnRepositories;
        public TurnService(ITurnRepositories turn)
        {
            _turnRepositories = turn;
        }
        public async Task<IEnumerable<Turn>> GetTurnAsync()
        {
            return await _turnRepositories.GetTurnAsync();
        }


        public async Task<Turn> GetTurnAsync(int id)
        {
            if (await IsExistAsync(id))
                return await _turnRepositories.GetTurnAsync(id);
            return null;
        }
        public async Task<Turn> AddTurnAsync(Turn turn)
        {

            if (turn == null) throw new ArgumentNullException(nameof(turn));

            if (!await IsExistAsync(turn.id))
            {
                await _turnRepositories.AddTurnAsync(turn); 
                return turn; 
            }
            return null; 

        }

        public async Task<Turn> UpdateTurnAsync(int status, Turn turn)
        {
            if (turn == null)
            {
                throw new ArgumentNullException(nameof(turn), "Turn cannot be null.");
            }

            if (status < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(status), "Status must be a non-negative value.");
            }

            if (turn.date.Hour > 22)
            {
                throw new ArgumentOutOfRangeException(nameof(status), "The sale is not active during these hours.");

            }
            var turnList = await GetTurnAsync(); 

            foreach (var existingTurn in turnList)
            {
                if (existingTurn.date.Hour == turn.date.Hour)
                {
                    existingTurn.status = status;
                    return existingTurn;
                }
            }

            throw new InvalidOperationException("No matching turn found to update.");
        }


        public async Task DeleteTurnAsync(int status, Turn turn)
        {
            if (status == 0)
            {
                await _turnRepositories.DeleteTurnAsync(turn.id);
            }
        }

        public async Task<bool> IsExistAsync(int id)
        {
            var turn = await _turnRepositories.GetTurnAsync();
            return turn.Any(existingTurn => existingTurn.id == id);
        }


    }
}









