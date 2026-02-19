using System.ComponentModel.DataAnnotations;

namespace AtelierCeasuri.Api.Modele
{
    public class Angajat
    {
        public int Id { get; set; }

        [Required]
        public string Nume { get; set; } = "";

        [Required]
        public string Rol { get; set; } = "";

        [Required]
        public string Telefon { get; set; } = "";

        public ICollection<Reparatie>? Reparatii { get; set; }
    }
}
