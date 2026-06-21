using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebDevelopmentProject.Models;

namespace WebDevelopmentProject.Data
{
    public class WebDevelopmentProjectContext : DbContext
    {
        public WebDevelopmentProjectContext (DbContextOptions<WebDevelopmentProjectContext> options)
            : base(options)
        {
        }

        public DbSet<WebDevelopmentProject.Models.Employee> Employee { get; set; } = default!;
        public DbSet<WebDevelopmentProject.Models.WithdrawalRequest> WithdrawalRequest { get; set; } = default!;
        public DbSet<WebDevelopmentProject.Models.Treasury> Treasury { get; set; } = default!;
        public DbSet<WebDevelopmentProject.Models.Position> Position { get; set; } = default!;
    }
}
