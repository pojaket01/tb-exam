using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FE.Domain.ViewModels.AuthViewModels
{

    #region Common
    
    public class AuthViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    public class AuthTokenViewModel
    {
        public string Username { get; set; } = string.Empty;
        public long UserId { get; set; }
    }

    #endregion

    #region Request

    public class RqRegistrationViewModel : AuthViewModel
    {
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    #endregion

    #region Response

    public class RsAuthLoginViewModel
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }

    #endregion
}
