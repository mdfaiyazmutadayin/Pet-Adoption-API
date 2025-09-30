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
    public class PetsService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Pets, PetDTO>().ReverseMap();
            });
            return new Mapper(config);

        }
        public static List<PetDTO> Get()
        {
            var data = DataAccessFactory.PetsData().Get();
            return GetMapper().Map<List<PetDTO>>(data);
        }
        public static bool Create(PetDTO p)
        {
            var pt = GetMapper().Map<Pets>(p);
            return DataAccessFactory.PetsData().Create(pt);

        }
        public static bool Update(PetDTO p)
        {
            var pt = GetMapper().Map<Pets>(p);
            return DataAccessFactory.PetsData().Update(pt);
        }
        public static bool Delete(int id)
        {
            return DataAccessFactory.PetsData().Delete(id);
        }

        public static List<PetDTO> SearchBySpecies(string species)
        {
            var data = DataAccessFactory.PetFeature().SearchBySpecies(species);
            return GetMapper().Map<List<PetDTO>>(data);
        }

    }
}
