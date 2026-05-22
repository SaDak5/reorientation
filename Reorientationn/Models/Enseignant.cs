using System.Collections.Generic;

namespace Reorientationn.Models
{
    public class Enseignant : Utilisateur
    {
        public string Specialite { get; set; }
        public ICollection<Cours> Cours { get; set; }

        public Enseignant()
        {
            Cours = new List<Cours>();
        }

        public Enseignant(string nom, string prenom, string email, string motDePasse, string specialite)
            : base(nom, prenom, email, motDePasse, RoleType.Enseignant)
        {
            Specialite = specialite;
            Cours = new List<Cours>();
        }
    }
}