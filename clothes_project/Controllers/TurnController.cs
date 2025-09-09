using Microsoft.AspNetCore.Mvc;
using Project.Core.Service;
using clothes_project.Core.model;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using Project.Core.DTOs;

namespace clothes_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "turn")]
    public class TurnController : ControllerBase
    {
        private readonly ITurnService _turnService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public TurnController(ITurnService turnService, IUserService userService, IMapper mapper)
        {
            _turnService = turnService;
            _userService = userService;
            _mapper = mapper;
        }

        // GET: api/<TurnController>
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<TurnDTO>>> Get()
        {
            var list = await _turnService.GetTurnAsync();
            var dtoList = _mapper.Map<List<TurnDTO>>(list);
            return Ok(dtoList);
        }

        // GET api/<TurnController>/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<TurnDTO>> Get(int id)
        {
            Turn turn = await _turnService.GetTurnAsync(id);
            if (turn == null)
                return NotFound();
            return Ok(_mapper.Map<TurnDTO>(turn));
        }

        // POST api/<TurnController>
        [HttpPost]
        public async Task<ActionResult<TurnDTO>> Post([FromBody] Turn turn)
        {
            if (turn == null)
                return BadRequest();

            var createdTurn = await _turnService.AddTurnAsync(turn);
            return CreatedAtAction(nameof(Get), new { id = createdTurn.id }, _mapper.Map<TurnDTO>(createdTurn));
        }


        // PUT api/<TurnController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Turn turn)
        {
            if (turn == null || turn.id != id)
                return BadRequest();
            await _turnService.UpdateTurnAsync(turn.status, turn);
            return NoContent(); 
        }

   
        // DELETE api/<TurnController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTurn(int id)
        {
            var existingTurn = await _turnService.GetTurnAsync(id);
            if (existingTurn == null)
                return NotFound();

            await _turnService.DeleteTurnAsync(existingTurn.status, existingTurn); 
            return Ok(id); 
        }
    }
}
