// Controllers/UsersController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DBSales.DTOs;
using DBSales.Models;
using System;

namespace DBSales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<UsersController> _logger;

        public UsersController(AppDbContext context, ILogger<UsersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ========================================
        // GET: api/Users
        // احصل على كل المستخدمين
        // ========================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers()
        {
            try
            {
                var users = await _context.AppUsers
                    .Select(u => new UserResponseDto
                    {
                        Id = u.Id,
                        Username = u.Username,
                        FullName = u.FullName,
                        Email = u.Email,
                        IsActive = u.IsActive,
                        CreatedAt = u.CreatedAt,
                        UpdatedAt = u.UpdatedAt
                    })
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    count = users.Count,
                    users
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error fetching users");
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ في جلب المستخدمين"
                });
            }
        }

        // ========================================
        // GET: api/Users/5
        // احصل على مستخدم واحد
        // ========================================
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDto>> GetUser(int id)
        {
            try
            {
                var user = await _context.AppUsers.FindAsync(id);

                if (user == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "المستخدم غير موجود"
                    });
                }

                return Ok(new
                {
                    success = true,
                    user = new UserResponseDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        FullName = user.FullName,
                        Email = user.Email,
                        IsActive = user.IsActive,
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.UpdatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Error fetching user {id}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ في جلب المستخدم"
                });
            }
        }

        // ========================================
        // POST: api/Users
        // إنشاء مستخدم جديد
        // ========================================
        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> CreateUser([FromBody] CreateUserDto dto)
        {
            try
            {
                // التحقق من البيانات
                if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "اسم المستخدم وكلمة المرور مطلوبان"
                    });
                }

                // التحقق من عدم تكرار اسم المستخدم
                if (await _context.AppUsers.AnyAsync(u => u.Username == dto.Username))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "اسم المستخدم موجود بالفعل"
                    });
                }

                // إنشاء المستخدم
                var user = new AppUser
                {
                    Username = dto.Username,
                    Password = dto.Password,
                    FullName = dto.FullName,
                    Email = dto.Email,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.AppUsers.Add(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"✅ User created: {user.Username} (ID: {user.Id})");

                return CreatedAtAction(
                    nameof(GetUser),
                    new { id = user.Id },
                    new
                    {
                        success = true,
                        message = "تم إنشاء المستخدم بنجاح",
                        user = new UserResponseDto
                        {
                            Id = user.Id,
                            Username = user.Username,
                            FullName = user.FullName,
                            Email = user.Email,
                            IsActive = user.IsActive,
                            CreatedAt = user.CreatedAt
                        }
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error creating user");
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ في إنشاء المستخدم"
                });
            }
        }

        // ========================================
        // PUT: api/Users/5
        // تحديث مستخدم
        // ========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            try
            {
                var user = await _context.AppUsers.FindAsync(id);

                if (user == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "المستخدم غير موجود"
                    });
                }

                // تحديث البيانات فقط إذا كانت موجودة في DTO
                if (!string.IsNullOrWhiteSpace(dto.FullName))
                    user.FullName = dto.FullName;

                if (!string.IsNullOrWhiteSpace(dto.Email))
                    user.Email = dto.Email;

                if (!string.IsNullOrWhiteSpace(dto.Password))
                    user.Password = dto.Password;

                if (dto.IsActive.HasValue)
                    user.IsActive = dto.IsActive.Value;

                user.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                _logger.LogInformation($"✅ User updated: {user.Username} (ID: {user.Id})");

                return Ok(new
                {
                    success = true,
                    message = "تم تحديث المستخدم بنجاح",
                    user = new UserResponseDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        FullName = user.FullName,
                        Email = user.Email,
                        IsActive = user.IsActive,
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.UpdatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Error updating user {id}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ في تحديث المستخدم"
                });
            }
        }

        // ========================================
        // DELETE: api/Users/5
        // حذف مستخدم
        // ========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var user = await _context.AppUsers.FindAsync(id);

                if (user == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "المستخدم غير موجود"
                    });
                }

                // منع حذف المستخدم الأول (Admin)
                if (user.Id == 1)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "لا يمكن حذف مستخدم الأدمن الأساسي"
                    });
                }

                _context.AppUsers.Remove(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"✅ User deleted: {user.Username} (ID: {user.Id})");

                return Ok(new
                {
                    success = true,
                    message = "تم حذف المستخدم بنجاح"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Error deleting user {id}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ في حذف المستخدم"
                });
            }
        }
    }
}