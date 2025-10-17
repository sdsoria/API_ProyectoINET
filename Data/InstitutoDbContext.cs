using Microsoft.EntityFrameworkCore;
using InstitutoApi.Models;

namespace InstitutoApi.Data
{
    public class InstitutoDbContext : DbContext
    {
        public InstitutoDbContext(DbContextOptions<InstitutoDbContext> options) : base(options) { }

        public DbSet<Instituto> Institutos { get; set; }
        public DbSet<Cargo> Cargos { get; set; }
        public DbSet<Autoridad> Autoridades { get; set; }
        public DbSet<Provincia> Provincias { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Localidad> Localidades { get; set; }
        public DbSet<Estado> Estados { get; set; }
        public DbSet<Dato> Datos { get; set; }
        public DbSet<Actualizacion> Actualizaciones { get; set; }
        public DbSet<TipoInstituto> TipoInstitutos { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<CacheEntry> Cache { get; set; }
        public DbSet<CacheLock> CacheLocks { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<FailedJob> FailedJobs { get; set; }
        public DbSet<JobBatch> JobBatches { get; set; }
        public DbSet<MigrationEntry> Migrations { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Instituto>().HasKey(i => i.Cue);
            modelBuilder.Entity<Actualizacion>().HasKey(a => a.Anio);
            modelBuilder.Entity<CacheEntry>().HasKey(c => c.Key);
            modelBuilder.Entity<CacheLock>().HasKey(c => c.Key);
            modelBuilder.Entity<JobBatch>().HasKey(j => j.Id);
            modelBuilder.Entity<PasswordResetToken>().HasKey(p => p.Email);
            modelBuilder.Entity<Session>().HasKey(s => s.Id);
        }
    }
}
