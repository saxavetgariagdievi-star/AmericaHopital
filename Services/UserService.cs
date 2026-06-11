using AutoMapper;
using MedicalServicePlatform.DTOs.UserDtos;
using MedicalServicePlatform.Helpers.Email;
using MedicalServicePlatform.Helpers.HepInterfaces;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.Us;
using MedicalServicePlatform.Modules.USRol;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _ofWork;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        private readonly IJwtService _jwtService;

        public UserService(
            IUnitOfWork ofWork,
            IJwtService jwtService,
            IMapper mapper,
            IEmailService emailService)
        {
            _ofWork = ofWork;
            _jwtService = jwtService;
            _mapper = mapper;
            _emailService = emailService;
        }

        // ================= REGISTER =================
        public async Task<bool> RegisterAsync(RegisterUserDto dto)
        {
            var exists = await _ofWork.Users
                .Query()
                .AnyAsync(x => x.Email == dto.Email || x.UserName == dto.UserName);

            if (exists)
                return false;

            var user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role
            };

            await _ofWork.Users.AddAsync(user);
            await _ofWork.SaveAsync();

            // Adminlərə xəbər
            var admins = await _ofWork.Users
                .Query()
                .Where(x => x.Role == UserRole.Admin)
                .ToListAsync();

            foreach (var admin in admins)
            {
                if (string.IsNullOrWhiteSpace(admin.Email))
                    continue;

                var email = EmailTemplates.NewUserRegistered(user);

                await _emailService.SendEmailAsync(
                    admin.Email,
                    email.Subject,
                    email.Body
                );
            }

            return true;
        }

        // ================= LOGIN =================
        public async Task<string?> LoginAsync(LoginUserDto dto)
        {
            var user = await _ofWork.Users
                .Query()
                .FirstOrDefaultAsync(x => x.UserName == dto.UserName);

            if (user == null)
                return null;

            var isValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

            if (!isValid)
                return null;

            return await _jwtService.GenerateToken(
                user.Id,
                user.UserName ?? string.Empty,
                user.Email ?? string.Empty,
                user.Role
            );
        }

        // ================= ME =================
        public async Task<MeDto?> GetMeAsync(int userId)
        {
            var user = await _ofWork.Users.GetByIdAsync(userId);

            if (user == null)
                return null;
            return new MeDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role
            };
        }

        // ================= ADMINS =================
        public async Task<List<UserDto>> GetAdminsAsync()
        {
            return await _ofWork.Users
                .Query()
                .Where(x => x.Role == UserRole.Admin)
                .Select(x => new UserDto
                {
                    Id = x.Id,
                    UserName = x.UserName,
                    Email = x.Email
                })
                .ToListAsync();
        }
    }
}