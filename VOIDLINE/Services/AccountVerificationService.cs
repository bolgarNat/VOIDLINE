using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using VOIDLINE.Models;
using VOIDLINE.Models.Database;

namespace VOIDLINE.Services;

public class AccountVerificationService
{
    private readonly EmailService _emailService;

    private readonly IHttpContextAccessor _httpContextAccessor;

    private readonly DBContext _context;

    private readonly PasswordService _passwordService;

    public AccountVerificationService(EmailService emailService, 
                                        IHttpContextAccessor httpContextAccessor, 
                                        DBContext context, 
                                        PasswordService passwordService)
    {
        _emailService = emailService;
        _httpContextAccessor = httpContextAccessor;
        _context = context;
        _passwordService = passwordService;
    }


    public async Task<string?> CreateUser()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        if (session == null)
        {
            return "Session error";
        }

        var json = session.GetString("RegistrationModel");
        if (json == null)
            return "Session error";
        
        RegistrationModel? registrationModel = JsonSerializer.Deserialize<RegistrationModel>(json);

        if (registrationModel == null)
            return "Convert error";

        var password = _passwordService.PasswordConvert(registrationModel.Password);
        User newUser = new User { Name = registrationModel.Name, Surname = registrationModel.Surname, Email = registrationModel.Email, Password = password };

        try
        {
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
        }
        catch
        {
            return "Database error";
        }

        return null;
    }

    public string? CheckUser(RegistrationModel registrationModel)
    {
        var user = _context.Users.FirstOrDefault(x => registrationModel.Email == x.Email);

        if (user != null)
        {
            return "This email is already taken";
        }

        var session = _httpContextAccessor.HttpContext?.Session;
        if (session == null)
        {
            return "Session error";
        }

        string json = JsonSerializer.Serialize(registrationModel);
        session.SetString("RegistrationModel", json);

        return null;
    }

    public string? VarificateUser(LoginModel model)
    {
        var user = _context.Users.FirstOrDefault(x => model.Email == x.Email);

        if (user == null || !_passwordService.VerifyPassword(model.Password, user.Password))
        {
            return "Invalid email or password";
        }

        return null;
    }

    public async Task<string?> SendCodeAsync(string email)
    { 
        if (!await _emailService.SendEmail(email, null, null))
        {
            return "Sending email error";
        }

        var session = _httpContextAccessor.HttpContext?.Session;
        if (session == null)
        {
            return "Session error";
        }

        session.SetString("Code", _emailService.GetMessageModel().GetCode());
        session.SetString("Email", email);

        return null;
    }

    public async Task<string?> ConfirmPasswordAsync(PasswordModel passwordModel)
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        if (session == null)
        {
            return "Session error";
        }

        string? email = session.GetString("Email");
        if (email == null)
        {
            return "Session error";
        }

        if (passwordModel.Password != passwordModel.ConfirmPassword)
        {
            return "Passwords must be identical";
        }

        var user = await _context.Users.FirstOrDefaultAsync(x => email == x.Email);
        if (user is null)
        {
            return "User not found";
        }

        user.Password = _passwordService.PasswordConvert(passwordModel.Password);
        await _context.SaveChangesAsync();

        session.Remove("Email");

        return null;
    }

    public string? VarificateCode(string givenCode)
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        if (session == null)
        {
            return "Session error";
        }

        string? sendedCode = session.GetString("Code");
        if (sendedCode == null)
        {
            return "Session error";
        }

        if (sendedCode != givenCode)
        {
            return "Invalid code";
        }

        session.Remove("Code");
        return null;
    }
}
