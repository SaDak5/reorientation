// Helpers/MatiereBacHelper.cs
using System.Collections.Generic;

namespace Reorientationn.Helpers
{
    public static class MatiereBacHelper
    {
        public static Dictionary<string, List<string>> MatieresParBac = new()
        {
            ["Math"] = new List<string>
            {
                "Mathématiques", "Physique", "Informatique",
                "Anglais", "Français", "Arabe", "Sport"
            },
            ["Sciences"] = new List<string>
            {
                "Mathématiques", "SVT", "Physique", "Chimie",
                "Anglais", "Français", "Arabe", "Sport"
            },
            ["Economie"] = new List<string>
            {
                "Mathématiques", "Economie", "Gestion",
                "Anglais", "Français", "Arabe", "Sport"
            },
            ["Lettres"] = new List<string>
            {
                "Philosophie", "Français", "Arabe", "Anglais",
                "Histoire-Géographie", "Sport"
            }
        };

        public static List<string> GetMatieresByType(string typeBac)
        {
            return MatieresParBac.ContainsKey(typeBac) ? MatieresParBac[typeBac] : new List<string>();
        }
    }
}