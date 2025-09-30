using System;
using AutoMapper;
using BLL.DTOs;
using DAL.Repos;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
 public class CustomerService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Customer, CustomerDTO>().ReverseMap();
                    

            });
            return new Mapper(config);

        }
        public static List<CustomerDTO> GetById(int id)
        {
            var data = DataAccessFactory.CustomerData().Get(id);
            return GetMapper().Map<List<CustomerDTO>>(data);
        }
        public static bool Create(CustomerDTO c)
        {
            var ct = GetMapper().Map<Customer>(c);
            return DataAccessFactory.CustomerData().Create(ct);

        }
        public static bool Update(CustomerDTO c)
        {
            var ct = GetMapper().Map<Customer>(c);
            return DataAccessFactory.CustomerData().Update(ct);
        }
    }
}
