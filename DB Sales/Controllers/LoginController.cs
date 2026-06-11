// Controllers/LoginController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DBSales.DTOs;
using DBSales.Models;

namespace DBSales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LoginController> _logger;

        public LoginController(AppDbContext context, ILogger<LoginController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ========================================
        // POST: api/Login
        // تسجيل الدخول
        // ========================================
        [HttpPost]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                _logger.LogInformation($"🔍 Login attempt for username: {request.Username}");

                // التحقق من البيانات المدخلة
                if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                {
                    _logger.LogWarning("❌ Empty username or password");
                    return BadRequest(new LoginResponse
                    {
                        Success = false,
                        Message = "الرجاء إدخال اسم المستخدم وكلمة المرور"
                    });
                }

                // البحث عن المستخدم
                var user = await _context.AppUsers
                    .FirstOrDefaultAsync(u => u.Username == request.Username);

                if (user == null)
                {
                    _logger.LogWarning($"❌ User not found: {request.Username}");
                    return Unauthorized(new LoginResponse
                    {
                        Success = false,
                        Message = "اسم المستخدم أو كلمة المرور غير صحيحة"
                    });
                }

                // التحقق من كلمة المرور
                if (user.Password != request.Password)
                {
                    _logger.LogWarning($"❌ Invalid password for: {request.Username}");
                    return Unauthorized(new LoginResponse
                    {
                        Success = false,
                        Message = "اسم المستخدم أو كلمة المرور غير صحيحة"
                    });
                }

                // ✅ التحقق من أن الحساب نشط (مع معالجة null)
                if (user.IsActive != true)
                {
                    _logger.LogWarning($"❌ User is inactive: {request.Username}");
                    return Unauthorized(new LoginResponse
                    {
                        Success = false,
                        Message = "هذا الحساب معطل. يرجى التواصل مع المسؤول"
                    });
                }

                _logger.LogInformation($"✅ Successful login for: {user.Username}");

                // إرجاع بيانات المستخدم
                return Ok(new LoginResponse
                {
                    Success = true,
                    Message = "تم تسجيل الدخول بنجاح",
                    User = new UserResponseDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        FullName = user.FullName,
                        Email = user.Email,
                        IsActive = user.IsActive ?? false, // ✅ معالجة null
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.UpdatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error during login");
                return StatusCode(500, new LoginResponse
                {
                    Success = false,
                    Message = "حدث خطأ في النظام"
                });
            }
        }

        // ========================================
        // POST: api/Login/register
        // تسجيل مستخدم جديد
        // ========================================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CreateUserDto dto)
        {
            try
            {
                _logger.LogInformation($"📝 Registration attempt for username: {dto.Username}");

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
                    _logger.LogWarning($"❌ Username already exists: {dto.Username}");
                    return BadRequest(new
                    {
                        success = false,
                        message = "اسم المستخدم موجود بالفعل"
                    });
                }

                // إنشاء المستخدم الجديد
                var user = new AppUser
                {
                    Username = dto.Username,
                    Password = dto.Password,
                    FullName = dto.FullName,
                    Email = dto.Email,
                    IsActive = true, // ✅ هيتحول لـ true في قاعدة البيانات
                    CreatedAt = DateTime.Now
                };

                _context.AppUsers.Add(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"✅ New user registered: {user.Username} (ID: {user.Id})");

                return Ok(new
                {
                    success = true,
                    message = "تم تسجيل المستخدم بنجاح",
                    user = new UserResponseDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        FullName = user.FullName,
                        Email = user.Email,
                        IsActive = user.IsActive ?? false, // ✅ معالجة null
                        CreatedAt = user.CreatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error during registration");
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ في تسجيل المستخدم"
                });
            }
        }

        // ========================================
        // GET: api/Login/test
        // اختبار الـ API
        // ========================================
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new
            {
                success = true,
                message = "Login API is working!",
                timestamp = DateTime.Now,
                environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            });
        }

        // ========================================
        // GET: api/Login/check-db
        // فحص الاتصال بقاعدة البيانات
        // ========================================
        [HttpGet("check-db")]
        public async Task<IActionResult> CheckDatabase()
        {
            try
            {
                var usersCount = await _context.AppUsers.CountAsync();
                var sampleUser = await _context.AppUsers.FirstOrDefaultAsync();

                return Ok(new
                {
                    success = true,
                    message = "Database connected successfully",
                    stats = new
                    {
                        totalUsers = usersCount
                    },
                    sampleUser = sampleUser == null ? null : new
                    {
                        username = sampleUser.Username,
                        fullName = sampleUser.FullName,
                        isActive = sampleUser.IsActive ?? false // ✅ معالجة null
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Database check failed");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Database connection failed",
                    error = ex.Message
                });
            }
        }
    }
}