using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IShelterRepo
    {
        List<Shelter> Get();
        bool Create(Shelter s);
        Shelter Get(int id);
    }
}
