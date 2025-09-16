using Application.Bases;
using MediatR;

namespace Application.Features.AppUser.Commands.Models
{
    public class LoginRequestDto : IRequest<Response<AuthResponseDto>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
