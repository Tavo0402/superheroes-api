using Newtonsoft.Json;

namespace SuperHeroAPI.Entities
{
    public class Work : BaseEntity
    {
        [JsonIgnore]
        public int SuperheroId { get; set; }
        [JsonIgnore]
        public Superhero? Superhero { get; set; }

        public string Occupation { get; set; } = String.Empty;
        public string Base { get; set; } = String.Empty;
    }
}
