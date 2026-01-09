using SuperHeroAPI.DTOs;
using SuperHeroAPI.Entities;

namespace SuperHeroAPI.Services.Interfaces
{
    public interface ISuperheroService
    {
        Task<ResponseDto<IEnumerable<Superhero>>> GetAll();
        Task<ResponseDto<Superhero>> GetById(int id);
        Task<ResponseDto<Superhero>> Create(Superhero superhero);
        Task<ResponseDto<Superhero>> Update(int id, Superhero superhero);
        Task<ResponseDto<bool>> Delete(int id);
        Task<ResponseDto<SuperheroMetadata>> GetMetadata();        
    }
}
