using aulahoje15.Controllers;
using Microsoft.EntityFrameworkCore;

namespace aulahoje15.Context
{
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options)
        : base(options) { }

        public DbSet<Contato> Contatos { get; set; }
    }
}