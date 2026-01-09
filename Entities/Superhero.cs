namespace SuperHeroAPI.Entities
{
    public class Superhero
    {
        public int Id { get; set; }
        public string Name { get; set; } = String.Empty;
        public required Powerstats Powerstats { get; set; }
        public required Biography Biography { get; set; }
        public required Appearance Appearance { get; set; }
        public required Work Work { get; set; }
        public required Connections Connections { get; set; }
        public string ImageUrl { get; set; } = String.Empty;
        public string CreatedAt { get; set; } = DateTime.Now.ToString("o");
        public string UpdatedAt { get; set; } = DateTime.Now.ToString("o");
        public string CreatedBy { get; set; } = "System";
    }
}
