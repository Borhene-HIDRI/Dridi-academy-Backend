using Backend.Data;
using Backend.DTOs;
using Backend.Entities;
using Backend.Helpers;
using Backend.Hubs;
using Backend.Repositories.Contracts;
using Backend.Responses;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Backend.Repositories.Implementations
{
    public class UserRepository(ApplicationDbContext database, IOptions<JwtSection> config, IHubContext<NotificationHub> _hub) : IUserInterface
    {


        private string GenerateToken(Users user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.Value.Key!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var userClaims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Role , user.UserType.ToString())
            };
            var token = new JwtSecurityToken(
                issuer: config.Value.Issuer,
                audience: config.Value.Audience,
                claims: userClaims,
                expires: DateTime.Now.AddMinutes(90),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        public async Task<LoginResponse> LoginAsync(LoginDto user)
        {
            if (user is null) return new LoginResponse(false, "Model is empty");
            var ApplicationUser = await FindUserByEmail(user.Email!);
            if (ApplicationUser is null) return new LoginResponse(false, "Invalid Email or Password");
            bool isApproved = ApplicationUser.IsApproved;


            if (!BCrypt.Net.BCrypt.Verify(user.Password, ApplicationUser.Password!))
                return new LoginResponse(false, "Invalid Email or Password");
            if (isApproved is false) return new LoginResponse(false, "Please Contact us for approval");

            string jwtToken = GenerateToken(ApplicationUser);
            return new LoginResponse(true, "Login successfully", jwtToken);

        }


        private async Task<Users?> FindUserByEmail(string email)
            => await database.Users.FirstOrDefaultAsync(u => u.Email!.ToLower()!.Equals(email!.ToLower()));
        private async Task<T> AddToDatabase<T>(T model)
        {
            var result = database.Add(model);
            await database.SaveChangesAsync();
            return (T)result.Entity;
        }

        public async Task<GeneralResponse> RegisterAsync(RegisterDto user)
        {
            if (user is null) return new GeneralResponse(false, "Model is empty");

            var checkUser = await FindUserByEmail(user.email);
            if (checkUser is not null) return new GeneralResponse(false, "Already Registred");

            string? imageUrl = null;
            if (user.ImageUrl != null)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                Directory.CreateDirectory(uploadsFolder);
                var uniqueFileName = $"{Guid.NewGuid()}_{user.ImageUrl.FileName}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await user.ImageUrl.CopyToAsync(fileStream);
                }
                imageUrl = $"/uploads/{uniqueFileName}";
            }

            var applicationUser = await AddToDatabase(new Users()
            {
                FullName = user.fullName,
                Email = user.email,
                Password = BCrypt.Net.BCrypt.HashPassword(user.password),
                ImageUrl = imageUrl,
                PhoneNumber = user.phoneNumber,
                UserType=user.UserType
            });
            await _hub.Clients.All.SendAsync("NewPendingUser", new
            {
                fullName = user.fullName,
                email = user.email,
                phoneNumber = user.phoneNumber,
                imageUrl = user.ImageUrl,
                createdAt = user.createdAt,
                isAproved = user.isApproved
            });

            return new GeneralResponse(true, "User Registered Successfully");
        }
        public async Task<CurrentUserResponse> GetCurrentUserAsync(Guid userId)
        {
            var user = await database.Users.FindAsync(userId);

            if (user == null)
                return new CurrentUserResponse(false, "User not found");

            return new CurrentUserResponse(
                true,
                "User retrieved successfully",
                user.Id,
                user.FullName,
                user.Email,
                user.ImageUrl,
                user.UserType
            );
        }

        public async Task<List<UserSummaryResponse>> UsersListAsync()
        {
            return await database.Users
                .AsNoTracking()
                .Select(u => new UserSummaryResponse
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    ImageUrl = u.ImageUrl != null ? $"http://localhost:5175{u.ImageUrl}" : null
                })
                .ToListAsync();
        }

        public async Task<List<Users>> GetPendingUsersAsync()
        {
            var PendingUsers =  await database.Users.Where(u => !u.IsApproved)
                .ToListAsync();
            return PendingUsers;
        }

        private async Task CreatePaymentScheduleAsync(Guid memberId)
        {
            var payments = new List<MemberPaymentHistory>();
            var start = DateTime.UtcNow;

            for (int i = 0; i < 12; i++)
            {
                var date = start.AddMonths(i);

                payments.Add(new MemberPaymentHistory
                {
                    Id = Guid.NewGuid(),
                    MemberId = memberId,
                    Month = date.ToString("yyyy-MM"),
                    Status = "unpaid",
                    CreatedAt = DateTime.UtcNow
                });
            }
            Console.WriteLine($"Generating 12 payments for member {memberId}");
            Debug.WriteLine(memberId);
            await database.MemberPayments.AddRangeAsync(payments);
            await database.SaveChangesAsync();
        }


        public async Task<GeneralResponse> ApproveUserAsync(Guid userId)
        {
            var user = await database.Users.FindAsync(userId);
            if (user is null) return new GeneralResponse(false, "User not found");
            if (user.IsApproved) return new GeneralResponse(false, "User already approved");
            user.IsApproved = true;



            var now = DateTime.UtcNow;
            var member = new Members
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,

                // Initialize with default values
                TrainingCredits = 0,
                IsMembershipActive = false,         
                TotalClassesAttended = 0,
                TotalBookings = 0,

                TrainingPeriodStart = now,
                TrainingPeriodEnd = now.AddMonths(1),

                MembershipExpiresOn = now.AddMonths(1),
            };
            database.Members.Add(member);

            await database.SaveChangesAsync();
            await CreatePaymentScheduleAsync(member.Id);

            await _hub.Clients.All.SendAsync("UserApproved", new
            {
                id = user.Id
            });


            return new GeneralResponse(true, "User approved successfully");

        }

        public async Task<GeneralResponse> DeleteUserAsync(Guid userId )
        {
            var user = await database.Users.FirstOrDefaultAsync(u => u.Id == userId);
            var member = await database.Members.FirstOrDefaultAsync( m => m.UserId == userId );

            if (user is null) return new GeneralResponse(false, "User not found!");
            if(member is not null)
            {
                database.Members.Remove(member);

            }
            database.Users.Remove(user);
            await database.SaveChangesAsync();
            //if (member != null)
            //{
            //    database.Members.Remove(member);
            //}
            //else
            //{
            //    database.Users.Remove(user);
            //}

               

            return new GeneralResponse(true, "User deleted successfully");
        }
    }

}
