using Microsoft.EntityFrameworkCore;
using SuperHeroAPI.Data;
using SuperHeroAPI.Entities;
using SuperHeroAPI.Repositories.Interfaces;

namespace SuperHeroAPI.Repositories.Implementations
{
    public class SuperheroRepository
        : Repository<Superhero>, ISuperheroRepository
    {
        private readonly AppDbContext _context;

        public SuperheroRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByName(string name)
        {
            return await _context.SuperHeroes                
                .AnyAsync(s => s.Name.ToLower() == name.ToLower());
        }

        public async Task<IEnumerable<Superhero>> GetAllWithDetails()
        {
            return await _context.SuperHeroes
               .AsNoTracking()
               .Include(s => s.Work)
               .Include(s => s.Connections)
               .Include(s => s.Powerstats)
               .Include(s => s.Appearance)
               .Include(s => s.Biography)
               .ToListAsync();
        }

        public async Task<Superhero?> GetByIdWithDetails(int id)
        {
            return await _context.SuperHeroes
                .Include(s => s.Work)
                .Include(s => s.Connections)
                .Include(s => s.Powerstats)
                .Include(s => s.Appearance)
                .Include(s => s.Biography)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
