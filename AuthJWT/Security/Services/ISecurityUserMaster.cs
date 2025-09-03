using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AuthJWT.DTO.Security;
using AuthJWT.Security.DTO;
using Microsoft.IdentityModel.Tokens;
using AuthJWT.Data;
using AuthJWT.Models;
using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AuthJWT.Services
{
    public interface ISecUserService
    {
        Task<bool> AddUser(AddUserDTO user);

        Task<TokenResponseDto?> Login(AddSecurityUserMaster user);
        Task<TokenResponseDto?> RefreshTokensAsync(RefreshTokenRequestDto request);
    }
    public class SecUserService : ISecUserService{

        private readonly DataContext _Context;
        private readonly IConfiguration _configuration;

        public SecUserService(DataContext context,IConfiguration configuration)
        {
            _configuration = configuration;
            _Context = context;
        }

        public async Task<bool> AddUser(AddUserDTO User)
        {

            if (await _Context.sec_user_m.AnyAsync(u => u.UserName == User.Email))
            {
                return false;
            }

            var user = new SecurityUserMaster();
            var hashedPassword = new PasswordHasher<SecurityUserMaster>()
                .HashPassword(user, User.Password);

            user.UserName = User.Email;
            user.Password = hashedPassword;

            _Context.sec_user_m.Add(user);
            await _Context.SaveChangesAsync();

            return true;
        }
        public async Task<TokenResponseDto?> Login(AddSecurityUserMaster request)
        {
            //var userinfo = _Context.sec_user_m.SingleOrDefault(x => x.UserName == user.UserName);
            //if (userinfo == null) { return "user not found"; }
            //// if (userinfo == null || !BCrypt.Net.BCrypt.Verify(user.Password, userinfo.Password))
            //if (userinfo == null || !user.Password.Equals(userinfo.Password))
            //{
            //    return "Username or password is incorrect";
            //}
            //string token = CreateToken(user);
            //return token;
            var user = await _Context.sec_user_m.FirstOrDefaultAsync(u => u.UserName == request.UserName);
            if (user is null)
            {
                return null;
            }
            if (new PasswordHasher<SecurityUserMaster>().VerifyHashedPassword(user, user.Password, request.Password)
                == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return await CreateTokenResponse(user);

        }
        private async Task<TokenResponseDto> CreateTokenResponse(SecurityUserMaster? user)
        {
            return new TokenResponseDto
            {
                AccessToken = CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshTokenAsync(user)
            };
        }


        private async Task<string> GenerateAndSaveRefreshTokenAsync(SecurityUserMaster user)
        {
            var refreshToken = GenerateRefreshToken();
            user.refreshToken = refreshToken;
            user.tokenExpires = DateTime.UtcNow.AddDays(7);
            await _Context.SaveChangesAsync();
            return refreshToken;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private string CreateToken(SecurityUserMaster user)
        {

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.id.ToString()),
                new Claim(ClaimTypes.Role, user.role)
            };
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration.GetValue<string>("AppSettings:Token")!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: _configuration.GetValue<string>("AppSettings:Issuer"),
                audience: _configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        public async Task<TokenResponseDto?> RefreshTokensAsync(RefreshTokenRequestDto request)
        {
            var user = await ValidateRefreshTokenAsync(request.UserId, request.RefreshToken);
            if (user is null)
                return null;

            return await CreateTokenResponse(user);
        }
        private async Task<SecurityUserMaster?> ValidateRefreshTokenAsync(int userId, string refreshToken)
        {
            var user = await _Context.sec_user_m.FindAsync(userId);
            if (user is null || user.refreshToken != refreshToken
                || user.tokenExpires <= DateTime.UtcNow)
            {
                return null;
            }

            return user;
        }
    }
    
}