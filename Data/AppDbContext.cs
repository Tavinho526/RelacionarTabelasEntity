using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RelacionarTabelasEntity.Models;

namespace RelacionarTabelasEntity.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<CasaModel> Casas { get; set; }
        public DbSet<EnderecoModel> Enderecos { get; set; }
        public DbSet<MoradorModel> Moradores { get; set; }
    }
}