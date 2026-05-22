using System.Collections.Generic;

namespace Reorientationn.Models
{
    public class Etudiant : Utilisateur
    {
        public string Section { get; set; }

        // ⚠️ IMPORTANT : Le nom doit être "ChancesReo" (avec un 's')
        public ICollection<ChanceReo> ChancesReo { get; set; }

        public ICollection<NoteMatiere> Notes { get; set; }

        // Ajoutez cette propriété dans la classe Etudiant
        public float FG { get; set; } = 0;

        public Etudiant()
        {
            ChancesReo = new List<ChanceReo>();
            Notes = new List<NoteMatiere>();
        }

        public Etudiant(string nom, string prenom, string email, string motDePasse, string section)
            : base(nom, prenom, email, motDePasse, RoleType.Etudiant)
        {
            Section = section;
            ChancesReo = new List<ChanceReo>();
            Notes = new List<NoteMatiere>();
            FG = 0;
        }
    }
}