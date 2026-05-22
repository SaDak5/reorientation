// Models/CoursParcours.cs
using System.ComponentModel.DataAnnotations;
using Reorientationn.Models;

namespace Reorientationn.Models
{
    public class CoursParcours
    {
        [Key]
        public int Id { get; set; }

        public int CoursId { get; set; }
        public Cours Cours { get; set; }

        public int ParcoursId { get; set; }
        public Parcours Parcours { get; set; }

        public CoursParcours() { }

        public CoursParcours(int coursId, int parcoursId)
        {
            CoursId = coursId;
            ParcoursId = parcoursId;
        }
    }
}