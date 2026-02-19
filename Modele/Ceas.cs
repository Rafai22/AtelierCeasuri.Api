using System.ComponentModel.DataAnnotations;

namespace AtelierCeasuri.Api.Modele
{
    public class Ceas
    {
        public int Id { get; set; }

        [Required]
        public string Brand { get; set; } = "";

        [Required]
        public string Model { get; set; } = "";

        public string? Serie { get; set; }

        public int ClientId { get; set; }
        public Client? Client { get; set; }

        public ICollection<Reparatie>? Reparatii { get; set; }
    }
}
