using DB.Domain.ViewModels.ResponseViewModel;
using FE.Domain.ViewModels.AuthViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FE.Domain.Interfaces.AuthInterfaces
{
    public interface IAuthenticationService
    {

        Task<RsAuthLoginViewModel> AuthLogin(AuthViewModel payload);
        Task<RsAuthLoginViewModel> AuthRefreshToken(string payload);
        Task<ResponseDataViewModel> AuthRegister(RqRegistrationViewModel payload);
        Task<ResponseDataViewModel> AuthUser(string payload);
    }
}
