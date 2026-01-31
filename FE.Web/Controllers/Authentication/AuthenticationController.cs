using FE.Domain.Interfaces.AuthInterfaces;
using FE.Domain.ViewModels.AuthViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FE.Web.Controllers.Authentication
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : Controller
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthenticationController(IAuthenticationService authenticationService, IHttpContextAccessor httpContextAccessor)
        {
            _authenticationService = authenticationService;
            _httpContextAccessor = httpContextAccessor;
        }


        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(AuthViewModel param)
        {
            var result = await _authenticationService.AuthLogin(param);
            //Response.Cookies.Append("token");
            return Ok(result);
        }

        [HttpPost]
        [Route("Registration")]
        public async Task<IActionResult> Registration(RqRegistrationViewModel param)
        {
            var result = await _authenticationService.AuthRegister(param);
            //Response.Cookies.Append("token");
            return Ok(result);
        }

        [HttpPost]
        [Route("RefreshToken")]
        public async Task<IActionResult> RefreshToken(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                throw new ArgumentNullException(nameof(refreshToken));

            var result = await _authenticationService.AuthRefreshToken(refreshToken);

            return Ok(result);
        }

        [HttpGet]
        [Route("GetAuthUser")]
        public async Task<IActionResult> GetAuthUser()
        {

            if (!_httpContextAccessor.HttpContext.Request.Headers.TryGetValue("Authorization", out var authorizationHeaderValue))
            {
                return null;
            }
            string tokenResult = authorizationHeaderValue.ToString();
            string[] tkResult = tokenResult.Split(' ');
            string token = tkResult[1];

            var result = await _authenticationService.AuthUser(token);

            return Ok(result);
        }
    }
}
