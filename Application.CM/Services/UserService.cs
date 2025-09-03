using Application.CM.DTOs;
using Domain.CM.Entities;
using Domain.CM.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace Application.CM.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailTokenRepository _emailTokenRepository;
        private readonly IEmailService _emailService;

        public UserService(IUserRepository userRepository, IEmailTokenRepository emailTokenRepository, IEmailService emailService)
        {
            _userRepository = userRepository;
            _emailTokenRepository = emailTokenRepository;
            _emailService = emailService;
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user != null ? MapToDto(user) : null;
        }

        public async Task<UserDto?> GetByEmailAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            return user != null ? MapToDto(user) : null;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(MapToDto);
        }

        public async Task<IEnumerable<UserDto>> GetStudentsByClassAsync(int classId)
        {
            var students = await _userRepository.GetStudentsByClassAsync(classId);
            return students.Select(MapToDto);
        }

        public async Task<UserDto> CreateAsync(CreateUserDto createUserDto)
        {
            // Kiểm tra email trùng lặp
            if (await _userRepository.EmailExistsAsync(createUserDto.Email))
            {
                throw new InvalidOperationException("Email đã tồn tại trong hệ thống. Vui lòng sử dụng email khác hoặc đăng nhập nếu đã có tài khoản.");
            }

            // Kiểm tra số điện thoại trùng lặp (nếu có)
            if (!string.IsNullOrEmpty(createUserDto.Phone) && await _userRepository.PhoneExistsAsync(createUserDto.Phone))
            {
                throw new InvalidOperationException("Số điện thoại đã tồn tại trong hệ thống. Vui lòng sử dụng số điện thoại khác.");
            }

            // Kiểm tra nghi vấn mạo danh: khi email khác nhưng cả tên VÀ số điện thoại đều trùng
            if (!string.IsNullOrEmpty(createUserDto.Phone))
            {
                var existingUserWithSameNameAndPhone = await _userRepository.GetByNameAndPhoneAsync(createUserDto.Name, createUserDto.Phone);
                if (existingUserWithSameNameAndPhone != null)
                {
                    throw new InvalidOperationException("Phát hiện nghi vấn mạo danh: Tên và số điện thoại đã tồn tại trong hệ thống. Vui lòng kiểm tra lại thông tin hoặc liên hệ admin để được hỗ trợ.");
                }
            }

            var user = new User
            {
                Name = createUserDto.Name,
                Email = createUserDto.Email,
                Phone = createUserDto.Phone,
                PasswordHash = HashPassword(createUserDto.Password),
                Role = createUserDto.Role,
                Status = UserStatus.Pending,
                School = createUserDto.School,
                DateOfBirth = createUserDto.DateOfBirth,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.AddAsync(user);

            // Create email confirmation token
            var token = Guid.NewGuid().ToString();
            var emailToken = new EmailToken
            {
                UserId = createdUser.Id,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(12),
                Used = false,
                CreatedAt = DateTime.UtcNow
            };

            await _emailTokenRepository.AddAsync(emailToken);
            await _emailService.SendEmailConfirmationAsync(createdUser.Email, token, createdUser.Name);

            return MapToDto(createdUser);
        }

        public async Task<UserDto> UpdateAsync(int id, UpdateUserDto updateUserDto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            user.Name = updateUserDto.Name;
            user.Phone = updateUserDto.Phone;
            user.School = updateUserDto.School;
            user.DateOfBirth = updateUserDto.DateOfBirth;

            var updatedUser = await _userRepository.UpdateAsync(user);
            return MapToDto(updatedUser);
        }

        public async Task DeleteAsync(int id)
        {
            await _userRepository.DeleteAsync(id);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _userRepository.EmailExistsAsync(email);
        }

        public async Task<bool> NameExistsAsync(string name)
        {
            return await _userRepository.NameExistsAsync(name);
        }

        public async Task<bool> PhoneExistsAsync(string phone)
        {
            return await _userRepository.PhoneExistsAsync(phone);
        }

        public async Task<UserDto?> GetByNameAndPhoneAsync(string name, string phone)
        {
            var user = await _userRepository.GetByNameAndPhoneAsync(name, phone);
            return user != null ? MapToDto(user) : null;
        }

        public async Task<bool> ValidateLoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetByEmailAsync(loginDto.Email);
            if (user == null)
            {
                return false;
            }

            // Kiểm tra trạng thái tài khoản
            if (user.Status != UserStatus.Active)
            {
                return false;
            }

            var hashedPassword = HashPassword(loginDto.Password);
            return user.PasswordHash == hashedPassword;
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            var currentPasswordHash = HashPassword(changePasswordDto.CurrentPassword);
            if (user.PasswordHash != currentPasswordHash)
            {
                return false;
            }

            user.PasswordHash = HashPassword(changePasswordDto.NewPassword);
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<bool> ConfirmEmailAsync(string token)
        {
            var emailToken = await _emailTokenRepository.GetByTokenAsync(token);
            if (emailToken == null || emailToken.Used || emailToken.ExpiresAt < DateTime.UtcNow)
            {
                return false;
            }

            var user = await _userRepository.GetByIdAsync(emailToken.UserId);
            if (user == null)
            {
                return false;
            }

            user.Status = UserStatus.Active;
            emailToken.Used = true;

            await _userRepository.UpdateAsync(user);
            await _emailTokenRepository.UpdateAsync(emailToken);

            return true;
        }

        public async Task<bool> RequestPasswordResetAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
            {
                return false;
            }

            var token = Guid.NewGuid().ToString();
            var emailToken = new EmailToken
            {
                UserId = user.Id,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                Used = false,
                CreatedAt = DateTime.UtcNow
            };

            await _emailTokenRepository.AddAsync(emailToken);
            await _emailService.SendPasswordResetAsync(user.Email, token, user.Name);

            return true;
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            var emailToken = await _emailTokenRepository.GetByTokenAsync(token);
            if (emailToken == null || emailToken.Used || emailToken.ExpiresAt < DateTime.UtcNow)
            {
                return false;
            }

            var user = await _userRepository.GetByIdAsync(emailToken.UserId);
            if (user == null)
            {
                return false;
            }

            user.PasswordHash = HashPassword(newPassword);
            emailToken.Used = true;

            await _userRepository.UpdateAsync(user);
            await _emailTokenRepository.UpdateAsync(emailToken);

            return true;
        }

        public async Task<bool> SetStatusAsync(int userId, UserStatus status)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            user.Status = status;
            await _userRepository.UpdateAsync(user);
            return true;
        }

        private static UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                School = user.School,
                DateOfBirth = user.DateOfBirth,
                Role = user.Role,
                Status = user.Status,
                CreatedAt = user.CreatedAt
            };
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
