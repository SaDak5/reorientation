using System.ComponentModel.DataAnnotations;

namespace Reorientationn.Models
{
    public class NoteMatiere
    {
        [Key]
        public int Id { get; set; }

        public string NomMatiere { get; set; }

        public float Note { get; set; }

        public float Coefficient { get; set; }   // ← ajouté

        public int EtudiantId { get; set; }
        public Etudiant Etudiant { get; set; }

        public NoteMatiere() { }

        public NoteMatiere(string nomMatiere, float note, float coefficient, int etudiantId)
        {
            NomMatiere = nomMatiere;
            Note = note;
            Coefficient = coefficient;
            EtudiantId = etudiantId;
        }
    }
}