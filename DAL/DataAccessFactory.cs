using DAL.EF.Tables;
using DAL.Interfaces;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DataAccessFactory
    {
        public static IRepo<Pets, int, bool> PetsData()
        {
            return new PetRepo();
        }

        public static IPetFeature PetFeature()
        {
            return new PetRepo();
        }

        public static IRepo<Customer, int, bool> CustomerData()
        {
            return new CustomerRepo();
        }

        public static IRepo<AdoptionRequest, int, bool> AdoptionRequestData()
        {
            return new AdoptionRequestRepo();
        }

        public static IRepo<Shelter, int, bool> ShelterData()
        {
            return new ShelterRepo();
        }

        public static IRepo<Notification, int, bool> NotificationData()
        {
            return new NotificationRepo();
        }
    }

}
