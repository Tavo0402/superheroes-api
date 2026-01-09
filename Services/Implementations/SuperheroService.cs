using Microsoft.Extensions.Caching.Memory;
using SuperHeroAPI.DTOs;
using SuperHeroAPI.Entities;
using SuperHeroAPI.Enums;
using SuperHeroAPI.Repositories.Interfaces;
using SuperHeroAPI.Services.Interfaces;
using System.Net;

namespace SuperHeroAPI.Services.Implementations
{
    public class SuperheroService : ISuperheroService
    {
        private readonly ISuperheroRepository _repo;
        private readonly IMemoryCache _cache;
        public SuperheroService(ISuperheroRepository repo, IMemoryCache cache)
        {
            _repo = repo;
            _cache = cache;
        }
        public async Task<ResponseDto<Superhero>> Create(Superhero superhero)
        {
            if (await _repo.ExistsByName(superhero.Name))
            {
                return new ResponseDto<Superhero>
                {
                    Success = false,
                    Message = $"Superhero '{superhero.Name}' already exists",
                    StatusCode = HttpStatusCode.Conflict
                };
            }

            await _repo.Add(superhero);
            await _repo.Save();
            _cache.Remove("superheroes_all");
            return new ResponseDto<Superhero>(superhero);
        }
        public async Task<ResponseDto<bool>> Delete(int id)
        {
            var deleted = await _repo.Delete(id);

            if (!deleted)
            {
                return new ResponseDto<bool>
                {
                    Success = false,
                    Message = "Superhero not found",
                    StatusCode = HttpStatusCode.NotFound
                };
            }

            await _repo.Save();
            _cache.Remove($"superhero_{id}");
            _cache.Remove("superheroes_all");
            return new ResponseDto<bool>(true);
        }
        public async Task<ResponseDto<IEnumerable<Superhero>>> GetAll()
        {
            var result = await _cache.GetOrCreateAsync("superheroes_all", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10);

                var heroes = await _repo.GetAllWithDetails();
                return new ResponseDto<IEnumerable<Superhero>>(heroes);
            });

            return result ?? new ResponseDto<IEnumerable<Superhero>>(
                Enumerable.Empty<Superhero>()
            );

        }
        public async Task<ResponseDto<Superhero>> GetById(int id)
        {
            var result = await _cache.GetOrCreateAsync($"superhero_{id}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10);

                var hero = await _repo.GetByIdWithDetails(id);

                if (hero == null)
                {
                    return new ResponseDto<Superhero>
                    {
                        Success = false,
                        Message = "Superhero not found",
                        StatusCode = HttpStatusCode.NotFound
                    };
                }

                return new ResponseDto<Superhero>(hero);
            });

            return result!;
        }
        public Task<ResponseDto<SuperheroMetadata>> GetMetadata()
        {
            var response = new SuperheroMetadata
            {
                Genders = Enum.GetNames(typeof(Gender)),
                Races = Enum.GetNames(typeof(Race)),
                EyeColors = Enum.GetNames(typeof(EyeColor)),
                HairColors = Enum.GetNames(typeof(HairColor))
            };

            return Task.FromResult(new ResponseDto<SuperheroMetadata>(response));
        }
        public async Task<ResponseDto<Superhero>> Update(int id, Superhero superhero)
        {
            var existingHero = await _repo.GetByIdWithDetails(id);

            if (existingHero == null)
            {
                return new ResponseDto<Superhero>
                {
                    Success = false,
                    Message = "Superhero not found",
                    StatusCode = HttpStatusCode.NotFound
                };
            }

            if (
            existingHero.Name != superhero.Name &&
            await _repo.ExistsByName(superhero.Name)
                    )
            {
                return new ResponseDto<Superhero>
                {
                    Success = false,
                    Message = $"Superhero '{superhero.Name}' already exists",
                    StatusCode = HttpStatusCode.Conflict
                };
            }

            existingHero.Name = superhero.Name;
            existingHero.ImageUrl = superhero.ImageUrl;

            existingHero.Powerstats.Intelligence = superhero.Powerstats.Intelligence;
            existingHero.Powerstats.Strength = superhero.Powerstats.Strength;
            existingHero.Powerstats.Speed = superhero.Powerstats.Speed;
            existingHero.Powerstats.Durability = superhero.Powerstats.Durability;
            existingHero.Powerstats.Power = superhero.Powerstats.Power;
            existingHero.Powerstats.Combat = superhero.Powerstats.Combat;

            existingHero.Biography.FullName = superhero.Biography.FullName;
            existingHero.Biography.AlterEgos = superhero.Biography.AlterEgos;
            existingHero.Biography.Aliases = superhero.Biography.Aliases;
            existingHero.Biography.PlaceOfBirth = superhero.Biography.PlaceOfBirth;
            existingHero.Biography.FirstAppearance = superhero.Biography.FirstAppearance;
            existingHero.Biography.Publisher = superhero.Biography.Publisher;
            existingHero.Biography.Alignment = superhero.Biography.Alignment;

            existingHero.Appearance.Gender = superhero.Appearance.Gender;
            existingHero.Appearance.Race = superhero.Appearance.Race;
            existingHero.Appearance.EyeColor = superhero.Appearance.EyeColor;
            existingHero.Appearance.HairColor = superhero.Appearance.HairColor;
            existingHero.Appearance.Height = superhero.Appearance.Height;
            existingHero.Appearance.Weight = superhero.Appearance.Weight;

            existingHero.Work.Occupation = superhero.Work.Occupation;
            existingHero.Work.Base = superhero.Work.Base;

            existingHero.Connections.GroupAffiliation = superhero.Connections.GroupAffiliation;
            existingHero.Connections.Relatives = superhero.Connections.Relatives;
            existingHero.UpdatedAt = DateTime.Now.ToString("o");

            await _repo.Save();
            _cache.Remove($"superhero_{id}");
            _cache.Remove("superheroes_all");
            return new ResponseDto<Superhero>(existingHero);
        }
    }
}
