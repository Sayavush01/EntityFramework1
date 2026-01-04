using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using ConsoleApp12.Models;

namespace ConsoleApp12.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
   "Server=DESKTOP-C73S88F\\SQLEXPRESS02;Database=ConsoleApp12Db;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}

