using Academico.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Infrastructure.Data
{
    public class AcademicoDbContext : DbContext
    {
        public AcademicoDbContext(DbContextOptions<AcademicoDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Persona> Personas { get; set; }
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Docente> Docentes { get; set; }
        public DbSet<Administrativo> Administrativos { get; set; }
        public DbSet<Direccion> Direcciones { get; set; }
        public DbSet<TipoDocumento> TiposDocumento { get; set; }
        public DbSet<Ubigeo> Ubigeos { get; set; }
        public DbSet<Sede> Sedes { get; set; }
        public DbSet<Aula> Aulas { get; set; }
        public DbSet<ProgramaAcademico> ProgramasAcademicos { get; set; }
        public DbSet<PlanEstudios> PlanesEstudios { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<PlanCurso> PlanesCursos { get; set; }
        public DbSet<Periodo> Periodos { get; set; }
        public DbSet<OfertaCurso> OfertasCursos { get; set; }
        public DbSet<Seccion> Secciones { get; set; }
        public DbSet<Horario> Horarios { get; set; }
        public DbSet<AlumnoPrograma> AlumnosProgramas { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }
        public DbSet<DetalleMatricula> DetallesMatriculas { get; set; }
        public DbSet<EsquemaEvaluacion> EsquemasEvaluacion { get; set; }
        public DbSet<NotaComponente> NotasComponentes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Filtros de Soft Delete (Raíz y entidades independientes)
            modelBuilder.Entity<Persona>().HasQueryFilter(p => p.Activo);
            modelBuilder.Entity<Usuario>().HasQueryFilter(u => u.Activo);
            modelBuilder.Entity<Direccion>().HasQueryFilter(d => d.Activo);
            modelBuilder.Entity<Matricula>().HasQueryFilter(m => m.Activo);

            // 2. SOLUCIÓN AL WARNING 10622: Filtros en cascada para las tablas dependientes
            modelBuilder.Entity<AlumnoPrograma>().HasQueryFilter(ap => ap.Alumno!.Activo);
            modelBuilder.Entity<DetalleMatricula>().HasQueryFilter(dm => dm.Matricula!.Activo);
            modelBuilder.Entity<NotaComponente>().HasQueryFilter(nc => nc.Docente!.Activo);
            modelBuilder.Entity<Seccion>().HasQueryFilter(s => s.Docente!.Activo);
            modelBuilder.Entity<EsquemaEvaluacion>().HasQueryFilter(ee => ee.Seccion!.Docente!.Activo);
            modelBuilder.Entity<Horario>().HasQueryFilter(h => h.Seccion!.Docente!.Activo);

            // 3. SOLUCIÓN AL WARNING 30000: Precisión para los decimales de notas
            modelBuilder.Entity<DetalleMatricula>().Property(dm => dm.NotaFinal).HasPrecision(5, 2);
            modelBuilder.Entity<EsquemaEvaluacion>().Property(ee => ee.NotaMaxima).HasPrecision(5, 2);
            modelBuilder.Entity<EsquemaEvaluacion>().Property(ee => ee.Peso).HasPrecision(5, 2);
            modelBuilder.Entity<NotaComponente>().Property(nc => nc.Nota).HasPrecision(5, 2);

            // 4. Índices Únicos
            modelBuilder.Entity<Usuario>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Persona>().HasIndex(p => p.NumeroDocumento).IsUnique();

            // 5. SEED DATA (Datos iniciales)
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Admin" },
                new Rol { Id = 2, Nombre = "Docente" },
                new Rol { Id = 3, Nombre = "Alumno" }
            );

            // Dentro de OnModelCreating:
            modelBuilder.Entity<TipoDocumento>().HasData(
                new TipoDocumento { Id = 1, Codigo = "01", Descripcion = "DNI" },
                new TipoDocumento { Id = 2, Codigo = "02", Descripcion = "Pasaporte" }
            );

            modelBuilder.Entity<Ubigeo>().HasData(
                new Ubigeo { Id = 1, Codigo = "150101", Departamento = "Lima", Provincia = "Lima", Distrito = "Lima" }
            );

            // Creamos la Persona del Super Admin
            modelBuilder.Entity<Persona>().HasData(
                new Persona { Id = 1, PrimerNombre = "Super", PrimerApellido = "Admin", NumeroDocumento = "99999999", TipoDocumentoId = 1, UbigeoId = 1, Activo = true }
            );

            // Creamos el Usuario Super Admin (Password: Admin123!)
            // En OnModelCreating:
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id = 1,
                    Username = "superadmin",
                    // 👇 AQUÍ VA EL HASH REAL
                    PasswordHash = "$2a$11$tKCcfRCkAbZq9dk24oraI.v7uXGrlwnEFOsTCW5W.0A07L2k7hK..",
                    RolId = 1,
                    PersonaId = 1,
                    Activo = true
                }
            );

            // Evitamos el borrado en cascada en las relaciones de Seccion
            modelBuilder.Entity<Seccion>()
                .HasOne(s => s.OfertaCurso)
                .WithMany()
                .HasForeignKey(s => s.OfertaCursoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Seccion>()
                .HasOne(s => s.Docente)
                .WithMany()
                .HasForeignKey(s => s.DocenteId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Seccion>()
                .HasOne(s => s.Aula)
                .WithMany()
                .HasForeignKey(s => s.AulaId)
                .OnDelete(DeleteBehavior.NoAction);

            // También es buena idea aplicar NoAction a DetalleMatricula para evitar problemas similares
            modelBuilder.Entity<DetalleMatricula>()
                .HasOne(d => d.Seccion)
                .WithMany()
                .HasForeignKey(d => d.SeccionId)
                .OnDelete(DeleteBehavior.NoAction);

            // 👇 SOLUCIÓN AL ERROR DE CICLOS EN MATRICULAS
            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Periodo)
                .WithMany()
                .HasForeignKey(m => m.PeriodoId)
                .OnDelete(DeleteBehavior.NoAction);

            // (Opcional por si acaso) Hacemos lo mismo con AlumnoPrograma
            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.AlumnoPrograma)
                .WithMany()
                .HasForeignKey(m => m.AlumnoProgramaId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
