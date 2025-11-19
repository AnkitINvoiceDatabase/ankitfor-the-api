using Microsoft.EntityFrameworkCore;
using MyFlutterAPI.Model;
using System.Collections.Generic;

namespace MyFlutterAPI.BDConnection
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options)
        {
        }

        public DbSet<Registration> Registrations { get; set; }
        //public DbSet<ResponseMessage> ResponseMessages { get; set; }



    }
}
