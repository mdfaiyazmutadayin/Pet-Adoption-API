using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
   public interface IAdoptionRequestRepo
    {
        bool Create(AdoptionRequest a);
        bool Update(AdoptionRequest a);

        List<AdoptionRequest> Get();
        AdoptionRequest Get(int id);

        bool Delete(int id);
    }
}
