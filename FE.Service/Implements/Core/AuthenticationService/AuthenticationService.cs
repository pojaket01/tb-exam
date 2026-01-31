using DB.Domain.Errors;
using DB.Domain.Models;
using DB.Domain.ViewModels.ResponseViewModel;
using DB.Service.Helpers;
using FE.Domain.Interfaces.AuthInterfaces;
using FE.Domain.Interfaces.IAuthenticationService;
using FE.Domain.ViewModels.AuthViewModels;
using FE.Service.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Net;

namespace FE.Service.Implements.Core.AuthenticationService
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ThaiBevContext _context;
        private readonly IAuthenticationValidateService _authenticationValidateService;
        private IConfiguration _config;

        public AuthenticationService(ThaiBevContext context, IAuthenticationValidateService authenticationValidateService, IConfiguration config)
        {
            _context = context;
            _authenticationValidateService = authenticationValidateService;
            _config = config;
        }

        public async Task<RsAuthLoginViewModel> AuthLogin(AuthViewModel payload)
        {
            RsAuthLoginViewModel response = new RsAuthLoginViewModel();
            CustomError error = new CustomError();
            _authenticationValidateService.ValidateLogin(payload, error);

            string hashPassword = EncryptHelper.HashPassword(payload.Password);

            var userData = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == payload.Username && u.Password == hashPassword);


            if (userData == null)
            {
                error.AddError("Invalid username or password");
            }

            error.ThrowIfError();


            var generateTokenParam = new AuthTokenViewModel();
            generateTokenParam.UserId = userData!.UserId;
            generateTokenParam.Username = userData.Username;
            var token = JWTTokenHelper.GenerateExpiredToken(generateTokenParam, TimeSpan.FromDays(7), _config);
            var refreshToken = JWTTokenHelper.GenerateToken(generateTokenParam, null, _config);

            response.Token = token;
            response.RefreshToken = refreshToken;

            return response;
        }

        public async Task<RsAuthLoginViewModel> AuthRefreshToken(string payload)
        {
            RsAuthLoginViewModel response = new RsAuthLoginViewModel();
            CustomError error = new CustomError();

            if (string.IsNullOrEmpty(payload))
            {
                error.AddError("Refresh token is required");
            }

            error.ThrowIfError();

            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var jwtToken = tokenHandler.ReadJwtToken(payload);

            var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "uid");
            var usernameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Name);

            if (userIdClaim == null || usernameClaim == null)
            {
                error.AddError("Invalid refresh token");
            }

            error.ThrowIfError();

            int userId = int.Parse(userIdClaim!.Value);
            string username = usernameClaim!.Value;

            var userData = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId && u.Username == username);

            if (userData == null)
            {
                error.AddError("User not found");
            }

            error.ThrowIfError();

            var generateTokenParam = new AuthTokenViewModel();
            generateTokenParam.UserId = userData!.UserId;
            generateTokenParam.Username = userData.Username;
            var token = JWTTokenHelper.GenerateExpiredToken(generateTokenParam, TimeSpan.FromDays(7), _config);
            var refreshToken = JWTTokenHelper.GenerateToken(generateTokenParam, null, _config);

            response.Token = token;
            response.RefreshToken = refreshToken;
            
            return response;
        }

        public async Task<ResponseDataViewModel> AuthRegister(RqRegistrationViewModel payload)
        {
            CustomError error = new CustomError();

            _authenticationValidateService.ValidateRegistration(payload, _context, error);
            
            ResponseDataViewModel responseDataViewModel = new ResponseDataViewModel();
            #region create user

            using (var scope = _context.CreateTransactionScope())
            {
                try
                {
                    string hashPassword = EncryptHelper.HashPassword(payload.Password);

                    User newUser = new User()
                    {
                        Username = payload.Username,
                        Password = hashPassword,
                    };

                    await _context.AddAsync(newUser);
                    await _context.SaveChangesAsync();

                    responseDataViewModel = new ResponseDataViewModel
                    {
                        Status = 200,
                        ResultData = new
                        {
                            Message = "Registration Successful"
                        }
                    };
                    scope.Commit();
                }
                catch (Exception ex)
                {
                    var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;

                    responseDataViewModel = new ResponseDataViewModel
                    {
                        Status = 500,
                        ResultData = new
                        {
                            Message = message
                        }
                    };
                    scope.Rollback();
                }
                finally
                {
                    scope.Dispose();
                }
            }


            #endregion


            

            return responseDataViewModel;
        }

        public async Task<ResponseDataViewModel> AuthUser(string payload)
        {
            ResponseDataViewModel response = new ResponseDataViewModel();
            CustomError error = new CustomError();

            if (string.IsNullOrEmpty(payload))
            {
                error.AddError("Refresh token is required");
            }

            error.ThrowIfError();

            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var jwtToken = tokenHandler.ReadJwtToken(payload);

            var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "uid");
            var usernameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Name);

            if (userIdClaim == null || usernameClaim == null)
            {
                error.AddError("Invalid refresh token");
            }

            error.ThrowIfError();

            int userId = int.Parse(userIdClaim!.Value);
            string username = usernameClaim!.Value;

            var userData = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId && u.Username == username);

            if (userData == null)
            {
                error.AddError("User not found");
            }

            error.ThrowIfError();

            response.Status = 200;
            response.ResultData = new AuthTokenViewModel()
            {
                UserId = userData!.UserId,
                Username = userData.Username,
            };


            return response;
        }
    }
}
