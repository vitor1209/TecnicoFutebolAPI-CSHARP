using Microsoft.EntityFrameworkCore;
using TecnicoFutebol.Models;

namespace TecnicoFutebol.Context
{
    public class TecnicoFutebolContext : DbContext
    {

        public TecnicoFutebolContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Jogador>? jogadores { get; set; }
        public DbSet<Escalacao>? escalacao { get; set; }
    }
}
 