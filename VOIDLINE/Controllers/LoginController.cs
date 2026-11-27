using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using VOIDLINE.Enums;
using VOIDLINE.Extensions;
using VOIDLINE.Models;
using VOIDLINE.Models.Database;
using VOIDLINE.Services;

namespace VOIDLINE.Controllers;

[Route("login")]
public class LoginController : Controller
{
    private readonly PasswordService _passwordService;

    private readonly EmailService _emailService;

    public LoginController(PasswordService passwordService, EmailService emailService)
    {
        _passwordService = passwordService;
        _emailService = emailService;
    }

    [HttpGet("")]
    public IActionResult Login()
    {
        return View(new LoginModel());
    }


    [HttpPost("")]
    public async Task<IActionResult> LogIn(LoginModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        using (var context = new DBContext())
        {
            var user = context.Users.FirstOrDefault(x => model.Email == x.Email && _passwordService.PasswordConvert(model.Password) == x.Password);
            
            if (user == null)
            {
                ViewData["LoginError"] = "User not found";
                return View(model);
            }
        }

        return Redirect("/");
    }


    [HttpGet("resent-code")]
    public async Task<IActionResult> ResentCode()
    {
        string? email = HttpContext.Session.GetString("Email");
        if (email != null)
        {
            if (!await _emailService.SendEmail(email, null, null))
            {
                return BadRequest(new
                {
                    success = false,
                    error = "Could not sent an email on this address"
                });
            }

            return Ok(new
            {
                success = true,
                nextModal = ModalEnum.CodeVarificationModal.ToString()
            });
        }

        return BadRequest(new
        {
            success = false,
            error = "Could not find an address to send email, please type it again"
        });
    }


    [HttpPost("forget-password")]
    public async Task<IActionResult> ForgetPassword(EmailModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                validationErrors = ModelState.ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                ),
                parameters = ModelState.Keys.ToArray()
            });
        }

        if (!await _emailService.SendEmail(model.fpEmail, null, null))
        {
            return BadRequest(new
            {
                success = false,
                error = "Could not sent an email on this address"
            });
        }

        HttpContext.Session.SetString("Code", _emailService.GetMessageModel().GetCode());
        HttpContext.Session.SetString("Email", model.fpEmail);

        ViewData["Controller"] = "Login";
        ViewData["ChangeEmailId"] = "change-email";

        return Ok(new
        {
            success = true,
            nextModal = ModalEnum.CodeVarificationModal.ToString()
        });
    }


    [HttpPost("code-varification")]
    public async Task<IActionResult> CodeVarification(string digit1, string digit2, string digit3, string digit4)
    {
        string code = digit1 + digit2 + digit3 + digit4;
        
        try
        {
            string? sendedCode = HttpContext.Session.GetString("Code");

            if (code == sendedCode)
            {
                return Ok(new
                {
                    success = true,
                    nextModal = ModalEnum.NewPasswordModal.ToString()
                });
            }

            else
            {
                return BadRequest(new
                {
                    success = false,
                    error = "Wrong code"
                });
            }
        }
        catch
        {
            return BadRequest(new
            {
                success = false,
                error = "Code proccess error"
            });
        }
    }

    [HttpPost("new-password")]
    public async Task<IActionResult> NewPassword(PasswordModel newPasswordModel)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                validationErrors = ModelState.ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                ),
                parameters = ModelState.Keys.ToArray()
            });
        }

        if (newPasswordModel.Password != newPasswordModel.ConfirmPassword)
        {
            return BadRequest(new
            {
                success = false,
                error = "Confirm password do not match with password"
            });
        }

        try
        {
            string? email = HttpContext.Session.GetString("Email");

            using DBContext context = new DBContext();
            {
                var user = await context.Users.FirstOrDefaultAsync(x => email == x.Email);
                if (user is null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        error = "User not found"
                    });
                }

                user.Password = _passwordService.PasswordConvert(newPasswordModel.Password);

                await context.SaveChangesAsync();
            }

            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                success = false,
                error = "Cannot access database"
            });
        }
    }
}
