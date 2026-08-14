using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBhotel.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.AppConfig;

namespace DBhotel.Context
{
    public class HotelContext:DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-C2AGCSN\\SQLEXPRESS;Initial Catalog=DBHotel;Integrated Security=True;TrustServerCertificate=True;Encrypt=false;");

        public virtual DbSet<FrontEndlogin> FrontEndlogins { get; set; }

        public virtual DbSet<Kitchenlogin> Kitchenlogin { get; set; }

        public virtual DbSet<Reservation> Reservations { get; set; }    
        
    }
}
