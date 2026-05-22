// Models/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;

namespace Reorientationn.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Tables
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Enseignant> Enseignants { get; set; }
        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Cours> Cours { get; set; }
        public DbSet<Parcours> Parcours { get; set; }
        public DbSet<CoursParcours> CoursParcours { get; set; }
        public DbSet<ChanceReo> ChancesReo { get; set; }
        public DbSet<NoteMatiere> NoteMatieres { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Héritage TPH : une seule table Utilisateurs
            modelBuilder.Entity<Utilisateur>()
                .ToTable("Utilisateurs")
                .HasDiscriminator(u => u.Role)
                .HasValue<Utilisateur>(Utilisateur.RoleType.Admin)
                .HasValue<Enseignant>(Utilisateur.RoleType.Enseignant)
                .HasValue<Etudiant>(Utilisateur.RoleType.Etudiant);

            // Many-to-many Cours <-> Parcours via CoursParcours
            modelBuilder.Entity<CoursParcours>()
                .HasOne(cp => cp.Cours)
                .WithMany(c => c.CoursParcours)
                .HasForeignKey(cp => cp.CoursId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CoursParcours>()
                .HasOne(cp => cp.Parcours)
                .WithMany(p => p.CoursParcours)
                .HasForeignKey(cp => cp.ParcoursId)
                .OnDelete(DeleteBehavior.Cascade);

            // Many-to-many Etudiant <-> Parcours via ChanceReo
            modelBuilder.Entity<ChanceReo>()
                .HasOne(cr => cr.Etudiant)
                .WithMany(e => e.ChancesReo)  // ✅ CORRECTION : ChancesReo (avec 's')
                .HasForeignKey(cr => cr.EtudiantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChanceReo>()
                .HasOne(cr => cr.Parcours)
                .WithMany(p => p.ChancesReo)
                .HasForeignKey(cr => cr.ParcoursId)
                .OnDelete(DeleteBehavior.Cascade);

            // 1..* Enseignant -> Cours
            modelBuilder.Entity<Cours>()
                .HasOne(c => c.Enseignant)
                .WithMany(e => e.Cours)
                .HasForeignKey(c => c.EnseignantId)
                .OnDelete(DeleteBehavior.Restrict);  // Restrict pour éviter les cycles

            // 1..* Etudiant -> NoteMatiere
            modelBuilder.Entity<NoteMatiere>()
                .HasOne(n => n.Etudiant)
                .WithMany(e => e.Notes)
                .HasForeignKey(n => n.EtudiantId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}