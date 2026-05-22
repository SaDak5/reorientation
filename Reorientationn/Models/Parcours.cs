using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Reorientationn.Models
{
    public class Parcours
    {
        [Key]
        public int Id { get; set; }

        public string Intitule { get; set; }

        public string Description { get; set; }

        // Description textuelle de la formule de score (visible par l'étudiant)
        public string FormulaScore { get; set; }

        // Relations
        public ICollection<CoursParcours> CoursParcours { get; set; }
        public ICollection<ChanceReo> ChancesReo { get; set; }

        public Parcours()
        {
            CoursParcours = new List<CoursParcours>();
            ChancesReo = new List<ChanceReo>();
        }
    }
}
