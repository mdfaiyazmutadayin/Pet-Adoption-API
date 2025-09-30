using System;
using DAL.EF.Tables;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
public interface ICustomerRepo
    {
        bool Create(Customer c);
        bool Update(Customer c);

    }
}
