using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class NotificationRepo : IRepo<Notification, int, bool>
    {
        UMSContext db;
        public NotificationRepo()
        {
            db = new UMSContext();
        }

        public bool Create(Notification n)
        {
            db.Notifications.Add(n);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id) => false;

        public List<Notification> Get()
        {
            return db.Notifications.OrderByDescending(n => n.CreatedAt).ToList();
        }

        public Notification Get(int id)
        {
            throw new NotImplementedException();
        }

        public bool Update(Notification obj) => false;
    }
}
