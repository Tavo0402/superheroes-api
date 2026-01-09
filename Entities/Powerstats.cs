using Newtonsoft.Json;

namespace SuperHeroAPI.Entities
{
    public class Powerstats : BaseEntity
    {
        [JsonIgnore]
        public int SuperheroId { get; set; }
        [JsonIgnore]
        public Superhero? Superhero { get; set; }

        public string Intelligence { get; set; } = String.Empty;
        public string Strength { get; set; } = String.Empty;
        public string Speed { get; set; } = String.Empty;
        public string Durability { get; set; } = String.Empty;
        public string Power { get; set; } = String.Empty;
        public string Combat { get; set; } = String.Empty;

    }
}
