using System.ComponentModel.DataAnnotations;

namespace AtelierCeasuri.Api.Modele
{
    public class Client
    {
        public int Id { get; set; }

        [Required]
        public string Nume { get; set; } = "";

        [Required]
        public string Telefon { get; set; } = "";

        public string? Email { get; set; }

        public ICollection<Ceas>? Ceasuri { get; set; }
    }
}
