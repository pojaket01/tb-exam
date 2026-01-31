using DB.Domain.Errors;
using DB.Domain.Models;
using FE.Domain.ViewModels.AuthViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FE.Domain.Interfaces.IAuthenticationService
{
    public interface IAuthenticationValidateService
    {
        void ValidateRegistration(RqRegistrationViewModel payload, ThaiBevContext _context, CustomError error);
        void ValidateLogin(AuthViewModel payload, CustomError error);
    }
}
