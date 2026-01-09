using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SuperHeroAPI.Entities;
using System.IO;

namespace SuperHeroAPI.Data
{
    public static class DbSeeder
    {
        public static void Seed(IHost app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            db.Database.Migrate();

            if (!db.SuperHeroes.Any())
            {
                var json = File.ReadAllText("superheroes.json");
                var superHeroes = JsonConvert.DeserializeObject<List<Superhero>>(json);

                if (superHeroes != null)
                {
                    db.SuperHeroes.AddRange(superHeroes);
                    db.SaveChanges();
                }
            }
        }  
    }
}
