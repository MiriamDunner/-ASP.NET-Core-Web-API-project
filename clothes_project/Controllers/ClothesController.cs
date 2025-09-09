using Microsoft.AspNetCore.Mvc;
using Project.Core.Service;
using clothes_project.Core.model;
using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using Project.Core.DTOs;




// For more information on enabling Web API for empty projects,
// visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace clothes_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles ="clothes")]
    public class ClothesController : ControllerBase
    {

        private readonly IClothesService _clothesService;
      
        private readonly IMapper _mapper;
        public ClothesController(IClothesService ClothesService,IMapper mapper)
        {
            _clothesService = ClothesService;
            _mapper = mapper;
        }



            // GET: api/<ClothesController>
            [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<ClothesDTO>>> Get()
        {
            //var List = await _clothesService.GetClothesAsync();
            //var dtoList = new List<ClothesDTOTclothes>();
            //dtoList = _mapper.Map<List<ClothesDTOTclothes>>(List);
            //return Ok(dtoList);
            var list = await _clothesService.GetClothesAsync();
            var dtoList = _mapper.Map<List<ClothesDTO>>(list);
            return Ok(dtoList);
        }


        // GET api/<ClothesController>/5
        [HttpGet("{id}")]

        public async Task<ActionResult<ClothesDTO>> Get(int id)
        {
            var clothes=await _clothesService.GetClothesAsync(id);
            if (clothes == null)
                return NotFound();
            return Ok(_mapper.Map<ClothesDTO>(clothes));
        }


        // POST api/<ClothesController>
        [HttpPost]
        public async Task<ActionResult<Clothes>> Post([FromBody] Clothes clothes)
        {
            //return Ok(_ClothesService.AddClothesAsync(clothes));
            if (clothes == null)
                return BadRequest();

            var newClothes = await _clothesService.AddClothesAsync(clothes);
            return CreatedAtAction(nameof(Get), new { id = newClothes.code }, newClothes);
        }




        // PUT api/<ClothesController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int Code, [FromBody] Clothes clothes)
        {

            if (clothes == null || clothes.code != Code)
                return BadRequest();

            await _clothesService.UpdateClothesAsync(Code, clothes);
            return NoContent();
        }


        // DELETE api/<ClothesController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            if (await _clothesService.DeleteAsync(id))
                return Ok(id);
            return NotFound();
        }
    }
}
