using LearnMe.RestMe.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace LearnMe.RestMe.Repository
{
    public class TokenRepository : ITokenRepository
    {
        Dictionary<string, string> _userRecords = new Dictionary<string, string>()
        {
            {"admin","admin" }, {"password", "password" }
        };

        private readonly IConfiguration _configuration;

        public TokenRepository(IConfiguration p_configuration)
        {
            _configuration = p_configuration;
        }


        public Token Authenticate(User user)
        {
            if(!_userRecords.Any(x=>x.Key == user.Name && x.Value == user.Password))
            {
                return null;
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenKey = Encoding.UTF8.GetBytes(_configuration["JWT:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new List<Claim>()
                {
                    { new Claim(ClaimTypes.Name, user.Name) }
                }),
                Expires = DateTime.UtcNow.AddMinutes(10),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenKey), SecurityAlgorithms.HmacSha256Signature)
            };
            var token= tokenHandler.CreateToken(tokenDescriptor);
            return new Token { TokenItem = tokenHandler.WriteToken(token) };
        }
    }
}
