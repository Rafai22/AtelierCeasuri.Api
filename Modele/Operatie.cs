using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtelierCeasuri.Api.Modele
{
    public class Operatie
    {
        public int Id { get; set; }

        [Required]
        public string Denumire { get; set; } = "";

        public decimal Pret { get; set; }

        [ForeignKey("Reparatie")]
        public int ReparatieId { get; set; }

        public Reparatie? Reparatie { get; set; }
    }
}
