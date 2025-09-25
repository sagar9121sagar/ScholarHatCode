using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using todoProject.Models;

namespace Todoproject.Services.Uitls
{
    // class file to generate token
    public class TokenGenerator
    {
        private readonly IConfiguration _configuration;

        public TokenGenerator(IConfiguration configuration ) 
        {
            //if we are in program.cs we will use configurtaion and in another class fine we will use IConfiguration.
            _configuration = configuration;
        }


        public string GenerateToken(UserresponceModel userResponceModel)
        {
            string secerateKey = _configuration["JWT:Secerate"]!;

            //SummetricSecurity is intrnal method by microsoft and below method will convert into byt
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secerateKey));

            var credientials = new SigningCredentials(securityKey,SecurityAlgorithms.HmacSha256);

            var tokendescriptor
                = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity([
                        new Claim("UserName",userResponceModel.CompletName),
                        new Claim("Email",userResponceModel.Email),
                        new Claim("IsAdmin",userResponceModel.IsAdmin.ToString())
                        ]),
                    Expires = DateTime.UtcNow.AddMinutes(Convert.ToInt32(_configuration["JWT:TokenExperiyInMinutes"])),
                    SigningCredentials = credientials,
                    Issuer = _configuration["JWT:Issuer"],
                    Audience = _configuration["JWT:Audience"]
                };
            var toknHandler = new JsonWebTokenHandler();
            var token = toknHandler.CreateToken(tokendescriptor);
            return token;
          //  return string.Empty;
        }
    }
}
