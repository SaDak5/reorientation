using System.ComponentModel.DataAnnotations;

namespace Reorientationn.Models
{
    public class Cours
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Titre { get; set; }

        public string Description { get; set; }

        // Chemin du fichier PDF uploadé
        public string FichierPDF { get; set; }

        // Relation avec Enseignant
        public int EnseignantId { get; set; }
        public Enseignant Enseignant { get; set; }

        public ICollection<CoursParcours> CoursParcours { get; set; }

        public Cours()
        {
            CoursParcours = new List<CoursParcours>();
        }
    }
}