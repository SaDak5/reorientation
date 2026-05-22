using System.Collections.Generic;

namespace Reorientationn.Models
{
    public class MatiereInfo
    {
        public string Champ { get; set; }
        public string Nom { get; set; }
        public float Coefficient { get; set; }
    }

    public static class BacHelper
    {
        public static Dictionary<string, List<MatiereInfo>> MatiereParBac =
            new Dictionary<string, List<MatiereInfo>>
        {
            {
                "Mathématiques", new List<MatiereInfo>
                {
                    new MatiereInfo { Champ="Note_Maths",        Nom="Mathématiques",       Coefficient=4 },
                    new MatiereInfo { Champ="Note_Physique",     Nom="Physique",            Coefficient=3 },
                    new MatiereInfo { Champ="Note_Informatique", Nom="Informatique",        Coefficient=2 },
                    new MatiereInfo { Champ="Note_Francais",     Nom="Français",            Coefficient=2 },
                    new MatiereInfo { Champ="Note_Anglais",      Nom="Anglais",             Coefficient=2 },
                    new MatiereInfo { Champ="Note_Arabe",        Nom="Arabe",               Coefficient=2 },
                    new MatiereInfo { Champ="Note_Philosophie",  Nom="Philosophie",         Coefficient=1 },
                    new MatiereInfo { Champ="Note_Sport",        Nom="Sport",               Coefficient=1 }
                }
            },
            {
                "Sciences Expérimentales", new List<MatiereInfo>
                {
                    new MatiereInfo { Champ="Note_SVT",          Nom="Sciences Naturelles", Coefficient=3 },
                    new MatiereInfo { Champ="Note_Physique",     Nom="Physique-Chimie",     Coefficient=3 },
                    new MatiereInfo { Champ="Note_Maths",        Nom="Mathématiques",       Coefficient=2 },
                    new MatiereInfo { Champ="Note_Francais",     Nom="Français",            Coefficient=2 },
                    new MatiereInfo { Champ="Note_Anglais",      Nom="Anglais",             Coefficient=2 },
                    new MatiereInfo { Champ="Note_Arabe",        Nom="Arabe",               Coefficient=2 },
                    new MatiereInfo { Champ="Note_Philosophie",  Nom="Philosophie",         Coefficient=1 },
                    new MatiereInfo { Champ="Note_Sport",        Nom="Sport",               Coefficient=1 }
                }
            },
            {
                "Informatique", new List<MatiereInfo>
                {
                    new MatiereInfo { Champ="Note_Informatique", Nom="Informatique",        Coefficient=4 },
                    new MatiereInfo { Champ="Note_Maths",        Nom="Mathématiques",       Coefficient=3 },
                    new MatiereInfo { Champ="Note_Physique",     Nom="Physique",            Coefficient=2 },
                    new MatiereInfo { Champ="Note_Francais",     Nom="Français",            Coefficient=2 },
                    new MatiereInfo { Champ="Note_Anglais",      Nom="Anglais",             Coefficient=2 },
                    new MatiereInfo { Champ="Note_Arabe",        Nom="Arabe",               Coefficient=2 },
                    new MatiereInfo { Champ="Note_Philosophie",  Nom="Philosophie",         Coefficient=1 },
                    new MatiereInfo { Champ="Note_Sport",        Nom="Sport",               Coefficient=1 }
                }
            },
            {
                "Économie et Gestion", new List<MatiereInfo>
                {
                    new MatiereInfo { Champ="Note_Economie",     Nom="Économie",            Coefficient=3 },
                    new MatiereInfo { Champ="Note_Gestion",      Nom="Gestion",             Coefficient=3 },
                    new MatiereInfo { Champ="Note_Maths",        Nom="Mathématiques",       Coefficient=2 },
                    new MatiereInfo { Champ="Note_Francais",     Nom="Français",            Coefficient=2 },
                    new MatiereInfo { Champ="Note_Anglais",      Nom="Anglais",             Coefficient=2 },
                    new MatiereInfo { Champ="Note_Arabe",        Nom="Arabe",               Coefficient=2 },
                    new MatiereInfo { Champ="Note_Philosophie",  Nom="Philosophie",         Coefficient=1 },
                    new MatiereInfo { Champ="Note_Sport",        Nom="Sport",               Coefficient=1 }
                }
            },
            {
                "Lettres", new List<MatiereInfo>
                {
                    new MatiereInfo { Champ="Note_Arabe",        Nom="Arabe",               Coefficient=4 },
                    new MatiereInfo { Champ="Note_Francais",     Nom="Français",            Coefficient=3 },
                    new MatiereInfo { Champ="Note_Philosophie",  Nom="Philosophie",         Coefficient=3 },
                    new MatiereInfo { Champ="Note_Anglais",      Nom="Anglais",             Coefficient=2 },
                    new MatiereInfo { Champ="Note_HistoireGeo",  Nom="Histoire-Géographie", Coefficient=2 },
                    new MatiereInfo { Champ="Note_Maths",        Nom="Mathématiques",       Coefficient=1 },
                    new MatiereInfo { Champ="Note_Sport",        Nom="Sport",               Coefficient=1 }
                }
            },
            {
                "Sport", new List<MatiereInfo>
                {
                    new MatiereInfo { Champ="Note_Sport",        Nom="Sport",               Coefficient=4 },
                    new MatiereInfo { Champ="Note_SVT",          Nom="Sciences Naturelles", Coefficient=3 },
                    new MatiereInfo { Champ="Note_Physique",     Nom="Physique",            Coefficient=2 },
                    new MatiereInfo { Champ="Note_Maths",        Nom="Mathématiques",       Coefficient=2 },
                    new MatiereInfo { Champ="Note_Francais",     Nom="Français",            Coefficient=1 },
                    new MatiereInfo { Champ="Note_Anglais",      Nom="Anglais",             Coefficient=1 },
                    new MatiereInfo { Champ="Note_Arabe",        Nom="Arabe",               Coefficient=1 }
                }
            }
        };

        public static float? GetNote(string champ, SignUpViewModel m) => champ switch
        {
            "Note_Maths" => m.Note_Maths,
            "Note_Physique" => m.Note_Physique,
            "Note_Informatique" => m.Note_Informatique,
            "Note_Anglais" => m.Note_Anglais,
            "Note_Francais" => m.Note_Francais,
            "Note_Arabe" => m.Note_Arabe,
            "Note_SVT" => m.Note_SVT,
            "Note_Chimie" => m.Note_Chimie,
            "Note_Economie" => m.Note_Economie,
            "Note_Gestion" => m.Note_Gestion,
            "Note_Philosophie" => m.Note_Philosophie,
            "Note_HistoireGeo" => m.Note_HistoireGeo,
            "Note_Sport" => m.Note_Sport,
            _ => null
        };
    }
}