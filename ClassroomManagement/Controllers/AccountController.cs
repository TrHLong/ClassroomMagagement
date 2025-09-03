using Microsoft.AspNetCore.Mvc;
using Application.CM.Services;
using Application.CM.DTOs;
using System.Security.Claims;
using Domain.CM.Entities;

namespace ClassroomManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return View(loginDto);
            }

            // Kiểm tra tài khoản tồn tại trước
            var user = await _userService.GetByEmailAsync(loginDto.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Email không tồn tại trong hệ thống. Vui lòng kiểm tra lại hoặc đăng ký tài khoản mới.");
                return View(loginDto);
            }

            // Kiểm tra trạng thái tài khoản trước khi validate login
            if (user.Status != UserStatus.Active)
            {
                string errorMessage = user.Status switch
                {
                    UserStatus.Pending => "Tài khoản chưa được xác nhận email. Vui lòng kiểm tra email và xác nhận tài khoản.",
                    UserStatus.Inactive => "Tài khoản đã bị khóa. Vui lòng liên hệ admin để được hỗ trợ.",
                    UserStatus.Banned => "Tài khoản đã bị cấm. Vui lòng liên hệ admin để được hỗ trợ.",
                    _ => "Tài khoản không thể đăng nhập. Vui lòng liên hệ admin."
                };
                
                ModelState.AddModelError("", errorMessage);
                return View(loginDto);
            }

            // Kiểm tra password
            var isValid = await _userService.ValidateLoginAsync(loginDto);
            if (!isValid)
            {
                ModelState.AddModelError("", "Mật khẩu không đúng. Vui lòng kiểm tra lại mật khẩu.");
                return View(loginDto);
            }

            // Set session
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserRole", user.Role.ToString());

            return RedirectToAction("Dashboard", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(CreateUserDto createUserDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createUserDto);
            }

            try
            {
                var user = await _userService.CreateAsync(createUserDto);
                TempData["Message"] = "Đăng ký thành công! Vui lòng kiểm tra email để xác nhận tài khoản.";
                return RedirectToAction("Login");
            }
            catch (InvalidOperationException ex)
            {
                // Xử lý các loại lỗi validation khác nhau
                if (ex.Message.Contains("Email đã tồn tại"))
                {
                    ModelState.AddModelError("Email", ex.Message);
                }
                else if (ex.Message.Contains("Số điện thoại đã tồn tại"))
                {
                    ModelState.AddModelError("Phone", ex.Message);
                }
                else if (ex.Message.Contains("nghi vấn mạo danh"))
                {
                    ModelState.AddModelError("", ex.Message);
                }
                else
                {
                    ModelState.AddModelError("", ex.Message);
                }
                return View(createUserDto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Token không hợp lệ.";
                return RedirectToAction("Login");
            }

            var result = await _userService.ConfirmEmailAsync(token);
            if (result)
            {
                TempData["Message"] = "Xác nhận email thành công! Bạn có thể đăng nhập.";
            }
            else
            {
                TempData["Error"] = "Link xác nhận không hợp lệ hoặc đã hết hạn.";
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ConfirmEmailResult()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            var result = await _userService.RequestPasswordResetAsync(email);
            if (result)
            {
                TempData["Message"] = "Email đặt lại mật khẩu đã được gửi. Vui lòng kiểm tra hộp thư.";
            }
            else
            {
                TempData["Error"] = "Email không tồn tại trong hệ thống.";
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ResetPassword(string token)
        {
            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(string token, string newPassword)
        {
            var result = await _userService.ResetPasswordAsync(token, newPassword);
            if (result)
            {
                TempData["Message"] = "Đặt lại mật khẩu thành công! Bạn có thể đăng nhập với mật khẩu mới.";
            }
            else
            {
                TempData["Error"] = "Link đặt lại mật khẩu không hợp lệ hoặc đã hết hạn.";
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            var user = await _userService.GetByIdAsync(int.Parse(userId));
            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            return View(user);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                TempData["Error"] = "Vui lòng điền đầy đủ thông tin.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                TempData["Error"] = "Mật khẩu mới và xác nhận mật khẩu không khớp.";
                return View();
            }

            if (newPassword.Length < 6)
            {
                TempData["Error"] = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return View();
            }

            try
            {
                var changePasswordDto = new ChangePasswordDto
                {
                    CurrentPassword = currentPassword,
                    NewPassword = newPassword,
                    ConfirmPassword = confirmPassword
                };
                
                var result = await _userService.ChangePasswordAsync(int.Parse(userId), changePasswordDto);
                if (result)
                {
                    TempData["Message"] = "Đổi mật khẩu thành công!";
                    return RedirectToAction("Profile");
                }
                else
                {
                    TempData["Error"] = "Mật khẩu hiện tại không đúng.";
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return View();
            }
        }
    }
}
