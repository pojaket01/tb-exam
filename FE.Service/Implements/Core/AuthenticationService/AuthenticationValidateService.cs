using DB.Domain.Errors;
using DB.Domain.Models;
using FE.Domain.Interfaces.IAuthenticationService;
using FE.Domain.ViewModels.AuthViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FE.Service.Implements.Core.AuthenticationService
{
    public class AuthenticationValidateService : IAuthenticationValidateService
    {
        public void ValidateLogin(AuthViewModel payload, CustomError error)
        {
            if (string.IsNullOrWhiteSpace(payload.Username))
                error.AddErrorKeyAndToast("username", "Please specific username");

            if (string.IsNullOrWhiteSpace(payload.Password))
                error.AddErrorKeyAndToast("password", "Please specific password");
            error.ThrowIfError();
        }

        public void ValidateRegistration(RqRegistrationViewModel payload, ThaiBevContext _context, CustomError error)
        {
            if (string.IsNullOrWhiteSpace(payload.Username))
                error.AddErrorKeyAndToast("username","Please specific username");

            if (string.IsNullOrWhiteSpace(payload.Password))
                error.AddErrorKeyAndToast("password", "Please specific password");
            else
            {
                if (payload.Password.Length < 6)
                    error.AddErrorKeyAndToast("password", "Password must be at least 6 characters long");
            }

            if (string.IsNullOrWhiteSpace(payload.ConfirmPassword))
                error.AddErrorKeyAndToast("confirmPassword", "Please specific confirm password");

            error.ThrowIfError();

            if (payload.Password != payload.ConfirmPassword)
                error.AddErrorKeyAndToast("confirmPassword", "Password and confirmation password do not match");

            error.ThrowIfError();

            var existUser = _context.Users.Where(x => x.Username == payload.Username).Any();
            if (existUser)
                error.AddErrorKeyAndToast("username", "This username is already taken.");

            error.ThrowIfError();
        }
    }
}
