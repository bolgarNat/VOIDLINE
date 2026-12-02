using Microsoft.AspNetCore.Mvc;
using VOIDLINE.Enums;
using VOIDLINE.Models;
using VOIDLINE.Services;

namespace VOIDLINE.Controllers;

[Route("login")]
public class LoginController : Controller
{
    private readonly AccountVerificationService _accountVerificationService;

    public LoginController(AccountVerificationService accountVerificationService)
    {
        _accountVerificationService = accountVerificationService;
    }

    [HttpGet("")]
    public IActionResult Login()
    {
        return View(new LoginModel());
    }


    [HttpPost("")]
    public IActionResult LogIn(LoginModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        string? varificateUser = _accountVerificationService.VarificateUser(model);

        if (varificateUser != null)
        {
            ViewData["LoginError"] = varificateUser;
            return View(model);
        }

        return Redirect("/");
    }


    [HttpGet("resent-code")]
    public async Task<IActionResult> ResentCode()
    {
        string? email = HttpContext.Session.GetString("Email");

        if (string.IsNullOrEmpty(email))
        {
            return BadRequest(new
            {
                success = false,
                error = "Could not find an address to send email, please type it again"
            });
        }

        string? sent = await _accountVerificationService.SendCodeAsync(email);

        if (sent != null)
        {
            return BadRequest(new
            {
                success = false,
                error = sent
            });
        }

        return Ok(new
        {
            success = true,
            nextModal = ModalEnum.CodeVarificationModalLogin.ToString()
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

        string? sent = await _accountVerificationService.SendCodeAsync(model.fpEmail);

        if (sent != null)
        {
            return BadRequest(new
            {
                success = false,
                error = sent
            });
        }

        return Ok(new
        {
            success = true,
            nextModal = ModalEnum.CodeVarificationModalLogin.ToString()
        });
    }


    [HttpPost("code-varification")]
    public IActionResult CodeVarification(string digit1, string digit2, string digit3, string digit4)
    {
        string code = digit1 + digit2 + digit3 + digit4;
        
        string? sent = _accountVerificationService.VarificateCode(code);

        if (sent != null)
        {
            return BadRequest(new
            {
                success = false,
                error = sent
            });
        }

        return Ok(new
        {
            success = true,
            nextModal = ModalEnum.NewPasswordModal.ToString()
        });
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

        string? sent = await _accountVerificationService.ConfirmPasswordAsync(newPasswordModel);
        if (sent != null)
        {
            return BadRequest(new
            {
                success = false,
                error = sent
            });
        }
        
        return Ok( new { success = true });
    }
}
