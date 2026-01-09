using Newtonsoft.Json;
using SuperHeroAPI.Enums;

namespace SuperHeroAPI.Entities
{
    public class Appearance : BaseEntity
    {
        [JsonIgnore]
        public int SuperheroId { get; set; }
        [JsonIgnore]
        public Superhero? Superhero { get; set; }

        public Gender Gender { get; set; } = Gender.Unknown;
        public Race Race { get; set; } = Race.Unknown;
        public EyeColor EyeColor { get; set; } = EyeColor.Unknown;
        public HairColor HairColor { get; set; } = HairColor.Unknown;
        public List<string> Height { get; set; } = new();
        public List<string> Weight { get; set; } = new();

    }
}
