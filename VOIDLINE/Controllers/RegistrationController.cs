using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VOIDLINE.Enums;
using VOIDLINE.Models;
using VOIDLINE.Services;

namespace VOIDLINE.Controllers;

[Route("registration")]
public class RegistrationController : Controller
{
    private readonly AccountVerificationService _accountVerificationService;

    public RegistrationController(AccountVerificationService accountVerificationService)
    {
        _accountVerificationService = accountVerificationService;
    }

    [HttpGet("")]
    public IActionResult Registration()
    {
        return View(new RegistrationModel());
    }

    [HttpPost("")]
    public async Task<IActionResult> Register(RegistrationModel model)
    {
        if (!ModelState.IsValid)
            return View("Registration", model);

        string? check = _accountVerificationService.CheckUser(model);
        if (check != null)
        {
            ViewData["RegisterError"] = check;
            return View("Registration", model);
        }

        string? sent = await _accountVerificationService.SendCodeAsync(model.Email);
        if (sent != null)
        {
            ViewData["RegisterError"] = sent;
            return View("Registration", model);
        }


        return Ok(new { success = true, nextModal = ModalEnum.CodeVarificationModalRegistration.ToString() }); 
    }

    [HttpPost("code-varification")]
    public async Task<IActionResult> CodeVarification(string digit1, string digit2, string digit3, string digit4)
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

        string? create = await _accountVerificationService.CreateUser();
        if (create != null)
        {
            return BadRequest(new
            {
                success = false,
                error = create
            });
        }

        return Ok(new { success = true });
    }
}
