using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Project.Core.Service;
using clothes_project.Core.model;
using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Azure.Identity;
using Microsoft.AspNetCore.Identity;
using Project.Service;
using System.Collections.Generic;
using System.Threading.Tasks;



// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace clothes_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="coustomer")]
    public class CoustomerController : ControllerBase
    {
        private readonly ICoustomerService _coustomerService;
        public CoustomerController(ICoustomerService coustomerService)
        {
           
            _coustomerService = coustomerService;
        }

        [HttpGet]
        [AllowAnonymous]        
        public async Task<ActionResult<List<Coustomer>>> Get()

        {
            var List=await _coustomerService.GetCoustomerAsync();
           return Ok(List); 
        }

        // GET api/<CoustomerController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Coustomer>> Get(string id)
        {
            var   coustomer = await _coustomerService.GetCoustomerAsync(id);
            if (coustomer == null)
                return NotFound();
            return Ok(coustomer);
        }



        // POST api/<CoustomerController>
        [HttpPost]
        public async Task<ActionResult<Coustomer>> Post([FromBody] Coustomer customer)
        {
            if (customer == null)
                return BadRequest();

            var newCustomer = await _coustomerService.AddCoustomerAsync(customer);
            return CreatedAtAction(nameof(Get), new { id = newCustomer.Id }, newCustomer); 
        }




        // PUT api/<CoustomerController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, [FromBody] Coustomer customer)
        {
            if (id != customer.Id.ToString())
                return BadRequest();

            await _coustomerService.UpdateCoustomerAsync(id, customer);
            return NoContent(); 
        }






        // DELETE api/<CoustomerController>/5
        [HttpDelete("{id}")]
        public async Task< ActionResult >changeStatus(string id)
        {
            if ( await _coustomerService.DeleteCoustomerAsync(id))
                return Ok(id);
            return NotFound();
        }
    }


}




       
      
       