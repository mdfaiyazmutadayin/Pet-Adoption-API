using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class NotificationService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Notification, NotificationDTO>().ReverseMap();


            });
            return new Mapper(config);

        }

        public static List<NotificationDTO> Get()
        {
            var data = DataAccessFactory.NotificationData().Get();
            return GetMapper().Map<List<NotificationDTO>>(data);
        }

        public static bool Create(string message)
        {
            var notification = new Notification { Message = message };
            return DataAccessFactory.NotificationData().Create(notification);
        }
    }
}
