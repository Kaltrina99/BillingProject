namespace WebApi.Services;

using BillingSystem.API.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApi.Entities;
using WebApi.Helpers;
using WebApi.Models;

public interface IUserService
{
    AuthenticateResponse Authenticate(AuthenticateRequest model);
    IEnumerable<User> GetAll();
    User GetById(int id);
}

public class UserService : IUserService
{
    private readonly AppSettings _appSettings;
    private readonly AppDbContext _users;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public UserService(IOptions<AppSettings> appSettings, AppDbContext users)
    {
        _appSettings = appSettings.Value;
        _users = users;
    }

    public AuthenticateResponse Authenticate(AuthenticateRequest model)
    {
        var user = _users.Users.SingleOrDefault(x => x.Username == model.Username);

        if (user == null || !VerifyPassword(user, model.Password))
            return null;

        var token = GenerateJwtToken(user);

        return new AuthenticateResponse(user, token);
    }

    public IEnumerable<User> GetAll()
    {
        return _users.Users;
    }

    public User GetById(int id)
    {
        return _users.Users.FirstOrDefault(x => x.Id == id);
    }

    // helper methods

    private bool VerifyPassword(User user, string password)
    {
        if (string.IsNullOrEmpty(user.Password))
            return false;

        // Upgrade legacy plaintext credentials after a successful login.
        if (user.Password == password)
        {
            SavePasswordHash(user, password);
            return true;
        }

        PasswordVerificationResult result;
        try
        {
            result = _passwordHasher.VerifyHashedPassword(user, user.Password, password);
        }
        catch (FormatException)
        {
            return false;
        }

        if (result == PasswordVerificationResult.Failed)
            return false;

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
            SavePasswordHash(user, password);

        return true;
    }

    private void SavePasswordHash(User user, string password)
    {
        user.Password = _passwordHasher.HashPassword(user, password);
        _users.SaveChanges();
    }

    private string GenerateJwtToken(User user)
    {
        // generate token that is valid for 7 days
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_appSettings.Secret);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] { new Claim("id", user.Id.ToString()) }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}