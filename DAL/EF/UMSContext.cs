using System;
using DAL.EF.Tables;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF
{
   public class UMSContext : DbContext
    {
        public DbSet<Shelter> Shelters { get; set; }
        public DbSet<AdoptionRequest> AdoptionRequests { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Pets> Pets { get; set; }
        public DbSet<Notification> Notifications { get; set; }  
    }
}
