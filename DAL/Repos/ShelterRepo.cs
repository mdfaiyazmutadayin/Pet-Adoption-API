using DAL.EF.Tables;
using System;
using DAL.Interfaces;
using DAL.EF;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class ShelterRepo : IRepo<Shelter, int, bool>,IShelterRepo
    {
        UMSContext db;
        public ShelterRepo()
        {
            db = new UMSContext();
        }
        public bool Create(Shelter s)
        {
            db.Shelters.Add(s);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id) => false;


        public List<Shelter> Get()
        {
            return db.Shelters.ToList();
        }

        public Shelter Get(int id)
        {
            return db.Shelters.Find(id);
        }

        public bool Update(Shelter obj) => false;
        
    }
}
