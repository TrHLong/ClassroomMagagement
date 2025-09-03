using Application.CM.DTOs;

namespace Application.CM.Services
{
    public interface IUserService
    {
        Task<UserDto?> GetByIdAsync(int id);
        Task<UserDto?> GetByEmailAsync(string email);
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<IEnumerable<UserDto>> GetStudentsByClassAsync(int classId);
        Task<UserDto> CreateAsync(CreateUserDto createUserDto);
        Task<UserDto> UpdateAsync(int id, UpdateUserDto updateUserDto);
        Task DeleteAsync(int id);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> NameExistsAsync(string name);
        Task<bool> PhoneExistsAsync(string phone);
        Task<UserDto?> GetByNameAndPhoneAsync(string name, string phone);
        Task<bool> ValidateLoginAsync(LoginDto loginDto);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
        Task<bool> ConfirmEmailAsync(string token);
        Task<bool> RequestPasswordResetAsync(string email);
        Task<bool> ResetPasswordAsync(string token, string newPassword);
        Task<bool> SetStatusAsync(int userId, Domain.CM.Entities.UserStatus status);
    }
}
