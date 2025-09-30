using AutoMapper;
using DAL;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class AdoptionRequestService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<AdoptionRequest, AdoptionRequestDTO>().ReverseMap();
                cfg.CreateMap<Customer, CustomerDTO>().ReverseMap();

            })
            {
                  
            };
            return new Mapper(config);
        }

        public static bool Create(AdoptionRequestDTO a)
        {
            var at = GetMapper().Map<AdoptionRequest>(a);
            return DataAccessFactory.AdoptionRequestData().Create(at);

        }
        public static bool Update(AdoptionRequestDTO a)
        {
            var at = GetMapper().Map<AdoptionRequest>(a);
            return DataAccessFactory.AdoptionRequestData().Update(at);
        }
        public static bool Delete(int id)
        {
            return DataAccessFactory.AdoptionRequestData().Delete(id);
        }

        public static List<AdoptionRequestDTO> Get()
        {
            var data = DataAccessFactory.AdoptionRequestData().Get();
            return GetMapper().Map<List<AdoptionRequestDTO>>(data);
        }


    }
}
