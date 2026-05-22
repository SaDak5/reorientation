using System.ComponentModel.DataAnnotations;

namespace Reorientationn.Models
{
    public class Utilisateur
    {
        public enum RoleType
        {
            Admin,
            Enseignant,
            Etudiant
        }

        [Key]
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }

        [Required]
        public string Prenom { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string MotDePasse { get; set; }

        [Required]
        public RoleType Role { get; set; }

        public Utilisateur() { }

        public Utilisateur(string nom, string prenom, string email, string motDePasse, RoleType role)
        {
            Nom = nom;
            Prenom = prenom;
            Email = email;
            MotDePasse = motDePasse;
            Role = role;
        }
    }
}