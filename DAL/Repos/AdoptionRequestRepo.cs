using System;
using DAL.EF;
using DAL.EF.Tables;
using DAL.Repos;
using DAL.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class AdoptionRequestRepo : IRepo<AdoptionRequest, int, bool>,IAdoptionRequestRepo
    {
        UMSContext db;
        public AdoptionRequestRepo()
        {
            db = new UMSContext();
        }
        public bool Create(AdoptionRequest a)
        {
            db.AdoptionRequests.Add(a);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var exobj = Get(id);
            db.AdoptionRequests.Remove(exobj);
            return db.SaveChanges() > 0;
        }

        public List<AdoptionRequest> Get()
        {

            return db.AdoptionRequests.ToList();
        }

        public AdoptionRequest Get(int id)
        {
            return db.AdoptionRequests.Find(id);
        }

        public bool Update(AdoptionRequest a)
        {
            var exobj = Get(a.Id);
            db.Entry(exobj).CurrentValues.SetValues(a);
            return db.SaveChanges() > 0;
        }
    }
}
