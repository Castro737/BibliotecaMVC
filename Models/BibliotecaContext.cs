using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

public class BibliotecaContext : DbContext
{
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options)
        : base(options) { }

    public DbSet<Libro> Libros { get; set; }
    public DbSet<Miembro> Miembros { get; set; }
    public DbSet<Prestamo> Prestamos { get; set; }
}
