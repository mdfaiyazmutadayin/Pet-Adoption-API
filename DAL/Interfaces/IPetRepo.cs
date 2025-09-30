using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IPetRepo
    {
        bool Create(Pets p);
        List<Pets> Get();
        Pets Get(int id);
        bool Update(Pets p);
        bool Delete(int id);
       
    }
}
