using AutoMapper;
using DAL.EF.Tables;
using DAL;
using BLL.DTOs;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class ShelterService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Shelter, ShelterDTO>().ReverseMap();
                cfg.CreateMap<Pets, PetDTO>().ReverseMap();
            });
            return new Mapper(config);
        }

        public static ShelterDTO Get(int id)
        {

            var data = DataAccessFactory.ShelterData().Get(id);
            return GetMapper().Map<ShelterDTO>(data);

        }

        public static bool Create(ShelterDTO s)
        {
            var st = GetMapper().Map<Shelter>(s);
            return DataAccessFactory.ShelterData().Create(st);

        }

        public static List<ShelterDTO> Get()
        {
            var data = DataAccessFactory.ShelterData().Get();
            return GetMapper().Map<List<ShelterDTO>>(data);
        }


    }
}
