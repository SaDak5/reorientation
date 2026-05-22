using System.ComponentModel.DataAnnotations;

namespace Reorientationn.Models
{
    public class SignUpViewModel
    {
        [Required(ErrorMessage = "Nom obligatoire")]
        public string Nom { get; set; }

        [Required(ErrorMessage = "Prénom obligatoire")]
        public string Prenom { get; set; }

        [Required(ErrorMessage = "Email obligatoire")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mot de passe obligatoire")]
        [MinLength(6, ErrorMessage = "Minimum 6 caractères")]
        public string MotDePasse { get; set; }

        [Required(ErrorMessage = "Rôle obligatoire")]
        public string Role { get; set; }

        // Pour Enseignant uniquement
        public string CodeEnseignant { get; set; }

        public string? Specialite { get; set; }

        // Pour Etudiant uniquement
        public string TypeBac { get; set; }

        // Notes
        public float? Note_Maths { get; set; }
        public float? Note_Physique { get; set; }
        public float? Note_Informatique { get; set; }
        public float? Note_Anglais { get; set; }
        public float? Note_Francais { get; set; }
        public float? Note_Arabe { get; set; }
        public float? Note_SVT { get; set; }
        public float? Note_Chimie { get; set; }
        public float? Note_Economie { get; set; }
        public float? Note_Gestion { get; set; }
        public float? Note_Philosophie { get; set; }
        public float? Note_HistoireGeo { get; set; }
        public float? Note_Sport { get; set; }
        public float? Note_Specialite { get; set; }
    }
}