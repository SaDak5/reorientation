using System.ComponentModel.DataAnnotations;
using Reorientationn.Models;

namespace Reorientationn.Models
{
    public class ChanceReo
    {
        [Key]
        public int Id { get; set; }

        // Score calculé depuis la formule du parcours (ancien champ)
        public float Score { get; set; }

        // Bonus saisi manuellement par l'étudiant
        public float PlusParcours { get; set; } = 0;

        // ScoreParcours = FG de l'étudiant + PlusParcours
        public float ScoreParcours { get; set; } = 0;

        public int EtudiantId { get; set; }
        public Etudiant Etudiant { get; set; }

        public int ParcoursId { get; set; }
        public Parcours Parcours { get; set; }

        public ChanceReo() { }

        public ChanceReo(int etudiantId, int parcoursId, float score)
        {
            EtudiantId = etudiantId;
            ParcoursId = parcoursId;
            Score = score;
            PlusParcours = 0;
            ScoreParcours = 0;
        }
    }
}