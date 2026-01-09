using Newtonsoft.Json;

namespace SuperHeroAPI.Entities
{
    public class BaseEntity
    {
        [JsonIgnore]
        public int Id { get; set; }
    }
}
