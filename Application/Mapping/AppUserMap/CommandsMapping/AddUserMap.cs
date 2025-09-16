using Application.Features.AppUser.Commands.Models;
using Domain.Entities;

namespace Application.Mapping.AppUserMap
{
    public partial class AppUserProfile
    {
        public void AddUserMap()
        {
            CreateMap<RegisterRequestDto, User>();

        }
    }
}
