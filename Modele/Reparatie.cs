using Azure;
using System.ComponentModel.DataAnnotations;

namespace AtelierCeasuri.Api.Modele
{
    public class Reparatie
    {
        public int Id { get; set; }

        public DateTime DataPrimire { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Nou";

        public string? DescriereProblema { get; set; }

        public int CeasId { get; set; }
        public Ceas? Ceas { get; set; }

        public int? AngajatId { get; set; }
        public Angajat? Angajat { get; set; }

        public ICollection<Operatie>? Operatii { get; set; }
    }
}
