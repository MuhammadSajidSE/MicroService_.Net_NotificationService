using AutoMapper;
using NotificationService.DTO;
using NotificationService.Models;

namespace NotificationService.Database_Context
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Notification, NotificationDTO>().ReverseMap();
        }
    }
}
