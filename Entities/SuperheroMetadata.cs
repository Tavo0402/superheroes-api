namespace SuperHeroAPI.Entities
{
    public class SuperheroMetadata
    {
        public IEnumerable<string> Genders { get; set; } = [];
        public IEnumerable<string> Races { get; set; } = [];
        public IEnumerable<string> EyeColors { get; set; } = [];
        public IEnumerable<string> HairColors { get; set; } = [];
    }
}
