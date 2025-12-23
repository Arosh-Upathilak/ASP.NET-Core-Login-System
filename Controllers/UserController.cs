using CookieAuthApp.Dtos;
using CookieAuthApp.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.MicrosoftAccount;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookieAuthApp.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [AllowAnonymous]
        public IActionResult Register() => View();

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterUserDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result = await _userService.RegisterAsync(dto);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Error);
                return View(dto);
            }

            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public IActionResult Login() => View();

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginUserDtos dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = await _userService.ValidateUserAsync(
                dto.Email!, dto.Password ?? "");

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(dto);
            }

            await _userService.SignInAsync(HttpContext, user);
            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        public IActionResult MicrosoftLogin()
        {
            var props = new AuthenticationProperties
            {
                RedirectUri = Url.Action(nameof(MicrosoftResponse))
            };

            return Challenge(props, MicrosoftAccountDefaults.AuthenticationScheme);
        }

        [AllowAnonymous]
        public async Task<IActionResult> MicrosoftResponse()
        {
            var result = await HttpContext.AuthenticateAsync(
                MicrosoftAccountDefaults.AuthenticationScheme);

            if (!result.Succeeded)
                return RedirectToAction("Login");

            var user = await _userService
                .GetOrCreateExternalUserAsync(result.Principal!);

            await _userService.SignInAsync(HttpContext, user);
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _userService.SignOutAsync(HttpContext);
            return RedirectToAction("Login");
        }
    }
}
