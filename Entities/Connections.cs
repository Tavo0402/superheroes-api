using Newtonsoft.Json;

namespace SuperHeroAPI.Entities
{
    public class Connections : BaseEntity
    {
        [JsonIgnore]
        public int SuperheroId { get; set; }
        [JsonIgnore]
        public Superhero? Superhero { get; set; }

        public string GroupAffiliation { get; set; } = String.Empty;
        public string Relatives { get; set; } = String.Empty;
    }
}
