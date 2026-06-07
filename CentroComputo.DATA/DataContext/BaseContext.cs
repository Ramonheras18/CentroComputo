
using Microsoft.EntityFrameworkCore;
namespace CentroComputo.DATA.DataContext;

    public class BaseContext : DbContext
{
    public BaseContext(DbContextOptions<BaseContext> options) : base(options)
    {

    }
    public DbSet<EIN.Entidades.AlumnoEntity> Alumnos { get; set; }
    public DbSet<EIN.Entidades.GeneracionEntity> Generaciones  { get; set; }
    public DbSet<EIN.Entidades.GrupoEntity> Grupos  { get; set; }
}

