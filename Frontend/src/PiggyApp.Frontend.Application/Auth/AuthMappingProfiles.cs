using AutoMapper;
using PiggyApp.Frontend.Contracts.Auth.Requests;
using PiggyApp.Frontend.Application.Auth.Commands.Register;
using PiggyApp.Frontend.Application.Auth.Commands.SendEmailVerificationCode;
using PiggyApp.Frontend.Application.Auth.Commands.ConfirmEmail;

namespace PiggyApp.Frontend.Application.Auth
{
    internal sealed class AuthMappingProfiles : Profile
    {
        public AuthMappingProfiles()
        {
            CreateMap<RegisterCommand, RegisterRequest>();
            
            CreateMap<SendEmailVerificationCodeCommand, SendEmailVerificationCodeRequest>();
            
            CreateMap<ConfirmEmailCommand, ConfirmEmailRequest>();
        }
    }
}
