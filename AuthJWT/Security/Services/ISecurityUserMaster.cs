using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AuthJWT.DTO.Security;
using AuthJWT.Security.DTO;
using Microsoft.IdentityModel.Tokens;
using AuthJWT.Data;
using AuthJWT.Models;

namespace AuthJWT.Services
{
    public interface ISecUserService
    {
        Task<bool> AddUser(AddUserDTO user);

        Task<string> Login(AddSecurityUserMaster user);
    }
    public class SecUserService : ISecUserService{

        private readonly DataContext _Context;
        private readonly IConfiguration _configuration;

        public SecUserService(DataContext context,IConfiguration configuration)
        {
            _configuration = configuration;
            _Context = context;
        }

        public async Task<bool> AddUser(AddUserDTO user)
        {
            bool isSuccess = false;
            if(!user.Equals(null)){
                SecurityUserMaster save = new SecurityUserMaster{
                    UserName = user.Email,
                    Password = user.Password,

                };
                _Context.sec_user_m.Add(save);
                _Context.SaveChanges();
                isSuccess = true;
            }

            
            return isSuccess;
        }
        public async Task<string> Login(AddSecurityUserMaster user)
        {
            var userinfo = _Context.sec_user_m.SingleOrDefault(x => x.UserName == user.UserName);
            if (userinfo == null) { return "user not found"; }
            // if (userinfo == null || !BCrypt.Net.BCrypt.Verify(user.Password, userinfo.Password))
            if (userinfo == null || !user.Password.Equals(userinfo.Password))
            {
                return "Username or password is incorrect";
            }
            string token = CreateToken(user);
            return token;

        }

        private string CreateToken(AddSecurityUserMaster user)
        {

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration.GetSection("AppSettings:Token").Value!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                    // claims: claims,vi
                    expires: DateTime.Now.AddMilliseconds(30),
                    signingCredentials: creds
                );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }
    }
    
}