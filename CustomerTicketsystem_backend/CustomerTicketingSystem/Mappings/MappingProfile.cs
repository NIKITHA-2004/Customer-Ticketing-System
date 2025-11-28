using AutoMapper;
using CustomerTicketingSystem.DTOs.CommentDtos;
using CustomerTicketingSystem.DTOs.TicketDtos;
using CustomerTicketingSystem.DTOs.UserDtos;
using CustomerTicketingSystem.Models;


namespace CustomerTicketingSystem.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserDto>();

            // Ticket mappings
            CreateMap<Ticket, TicketDto>()
                .ForMember(dest => dest.CreatorName, opt => opt.MapFrom(src => src.Creator != null ? src.Creator.Name : null))
                .ForMember(dest => dest.AssigneeName, opt => opt.MapFrom(src => src.Assignee != null ? src.Assignee.Name : null));


            // Comment mappings
            CreateMap<Comment, CommentDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Name));
        }
    }
}
