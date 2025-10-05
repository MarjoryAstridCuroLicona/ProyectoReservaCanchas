using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        public virtual DbSet<Cancha> Canchas { get; set; }
        public virtual DbSet<Reserva> Reservas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
            => optionsBuilder.UseSqlServer("Server=localhost;Database=ReservaCanchasDB;Integrated Security=True;TrustServerCertificate=True");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cancha>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.Tipo)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.Ubicacion)
                    .IsRequired()
                    .HasMaxLength(200);
            });

            modelBuilder.Entity<Reserva>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Fecha)
                    .IsRequired()
                    .HasColumnType("date");
                entity.Property(e => e.HoraInicio)
                    .IsRequired()
                    .HasColumnType("time");
                entity.Property(e => e.HoraFin)
                    .IsRequired()
                    .HasColumnType("time");
                entity.Property(e => e.ClienteNombre)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.Cancha)
                    .WithMany()
                    .HasForeignKey(d => d.CanchaId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_Reservas_Canchas");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
