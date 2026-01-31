using FE.Domain.ViewModels.AuthViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FE.Service.Helpers
{
    public static class JWTTokenHelper
    {
        public static string GenerateExpiredToken(AuthTokenViewModel payload, TimeSpan TokenLifeTime, IConfiguration _config)
        {
            return GenerateToken(payload, TokenLifeTime, _config);
        }
        public static string GenerateToken(AuthTokenViewModel payload, TimeSpan? TokenLifeTime, IConfiguration _config)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var Issuer = _config["Jwt:Issuer"];
            var Audience = _config["Jwt:Audience"];
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, payload.Username),
                new Claim("uid", payload.UserId.ToString()),
            };

            JwtSecurityToken jwt = new JwtSecurityToken();
            if (TokenLifeTime != null)
            {
                jwt = new JwtSecurityToken(
                Issuer,
                Audience,
                claims,
                expires: DateTime.UtcNow.Add((TimeSpan)TokenLifeTime),
                signingCredentials: creds
                );
            }
            else
            {
                jwt = new JwtSecurityToken(
                Issuer,
                Audience,
                claims,
                signingCredentials: creds
                );
            }
            

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}
