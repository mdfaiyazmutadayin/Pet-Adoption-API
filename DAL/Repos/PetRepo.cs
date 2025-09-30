using System;
using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class PetRepo : IRepo<Pets, int, bool>,IPetRepo,IPetFeature
    {
        UMSContext db;
        public PetRepo()
        {
            db = new UMSContext();
        }

        public bool Create(Pets p)
        {
            db.Pets.Add(p);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.Pets.Remove(exobj);
            return db.SaveChanges() > 0;

        }

        public List<Pets> Get()
        {
            return db.Pets.ToList();

        }

        public Pets Get(int id)
        {
            return db.Pets.Find(id);
        }

        public bool Update(Pets p)
        {
            var exobj = Get(p.Id);
            db.Entry(exobj).CurrentValues.SetValues(p);
            return db.SaveChanges() > 0;

        }
        public  List<Pets> SearchBySpecies(string species)
        {
            return db.Pets
                     .Where(p => p.Species.ToLower() == species.ToLower())
                     .ToList();
        }

    }
}
