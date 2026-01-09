using Microsoft.AspNetCore.Mvc;
using SuperHeroAPI.Entities;
using SuperHeroAPI.Services.Interfaces;

namespace SuperHeroAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class SuperheroController : ControllerBase
    {
        private readonly ISuperheroService _superheroService;

        public SuperheroController(ISuperheroService superheroService)
        {
            _superheroService = superheroService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _superheroService.GetAll();
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _superheroService.GetById(id);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("metadata")]
        public async Task<IActionResult> GetMetadata()
        {
            var response = await _superheroService.GetMetadata();
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Superhero superhero)
        {
            var response = await _superheroService.Create(superhero);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _superheroService.Delete(id);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Superhero superhero)
        {
            var result = await _superheroService.Update(id, superhero);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
    }
}
