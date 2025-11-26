using Application.Dtos.Auth;
using Application.Features.Auth.Commands.Authenticate;
using AutoMapper;

namespace Application.Mappings
{
    public class GeneralProfile : Profile
	{
		public GeneralProfile()
		{
            #region Auth
            CreateMap<AuthenticationRequest, AuthenticateCommand>()
                .ReverseMap();
            #endregion
        }
    }
}
