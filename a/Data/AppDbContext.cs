using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using a.Model;

namespace a.Data
{
    public class AppDbContext : DbContext
    {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public virtual DbSet<ApiMode> Cardapio { get; set; }
    }
}
