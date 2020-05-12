using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMSIdentityServer.Services.UserService;
using TMSIdentityServer.Shared.Helpers.CustomValidation;

namespace TMSIdentityServer.Web.Controller
{
    public class CustomValidationController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly Zxcvbn.Zxcvbn _passwordChecker;
        private readonly IUserService _userService;

        public CustomValidationController(Zxcvbn.Zxcvbn passwordChecker,
                                          IUserService userService)
        {
            _passwordChecker = passwordChecker;
            _userService = userService;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<JsonResult> IsUserNameAvailable(string userName)
        {
            if (userName == null)
                return Json(false);

            var user = await _userService.GetUserByName(userName);

            return Json(user.IsNotFound);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<JsonResult> IsEmailAvailable(string email)
        {
            if (email == null)
                return Json(false);

            var user = await _userService.GetUserByEmail(email);

            return Json(user.IsNotFound);
        }
        
        [HttpPost]
        [AllowAnonymous]
        public async Task<JsonResult> CheckPasswordStrength(string password)
        {
            if (password == null)
                return Json(false);

            var result = _passwordChecker.EvaluatePassword(password);

            var regexResult = Regex.Match(password, @"((?=.*\d)(?=.*[a-z])(?=.*[A-Z]))");

            if (result.Score < 1 || regexResult.Success == false)
            {
                return await Task.FromResult(Json(false));
            }

            return await Task.FromResult(Json(true));
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<JsonResult> IsValidPhoneNumber(string phoneNumber)
        {
            if (phoneNumber == null)
                return Json(false);

            var isValidNumber = PhoneNumberValidator.IsValidPhoneNumber(phoneNumber);

            return  await Task.FromResult(Json(isValidNumber));
        }
    }
}