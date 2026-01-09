using Newtonsoft.Json;

namespace SuperHeroAPI.Entities
{
    public class Biography : BaseEntity
    {
        [JsonIgnore]
        public int SuperheroId { get; set; }
        [JsonIgnore]
        public Superhero? Superhero { get; set; }

        public string FullName { get; set; } = String.Empty;
        public string AlterEgos { get; set; } = String.Empty;
        public string PlaceOfBirth { get; set; } = String.Empty;
        public string FirstAppearance { get; set; } = String.Empty;
        public string Publisher { get; set; } = String.Empty;
        public string Alignment { get; set; } = String.Empty;

        public List<string> Aliases { get; set; } = new();

    }
}
