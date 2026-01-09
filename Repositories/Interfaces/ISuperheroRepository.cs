using SuperHeroAPI.Entities;

namespace SuperHeroAPI.Repositories.Interfaces
{
    public interface ISuperheroRepository : IRepository<Superhero>
    {
        Task<Superhero?> GetByIdWithDetails(int id);
        Task<IEnumerable<Superhero>> GetAllWithDetails();
        Task<bool> ExistsByName(string name);
    }
}
