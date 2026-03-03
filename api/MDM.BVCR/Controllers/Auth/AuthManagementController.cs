using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Configuration;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Services.Identity.Roles;
using MDM.BVCR.Dto.Requests;
using MDM.BVCR.Dto.Responses;
using MDM.BVCR.Dto.EmailService;
using MDM.BVCR.Services.Hospitals.Staffs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MDM.BVCR.Controllers.Auth;

[Route("api/[controller]")]
[ApiController]
public class AuthManagementController(
    UserManager<ApplicationUser> userManager,
    IOptionsMonitor<JwtConfig> optionsMonitor,
    IStaffService staffService,
    IRoleService roleService,
    IEmailSender emailSender,
    RoleManager<AspNetRole> roleManager,
    IRepository<IdentityRoleClaim<Guid>> roleClaimsRepository)
    : ControllerBase
{
    private readonly JwtConfig _jwtConfig = optionsMonitor.CurrentValue;

    /// <summary>
    /// It's called before call Api post staff(because staff entity need user_id
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    [Authorize]
    [HttpPost]
    [Route("Register")]
    public async Task<IActionResult> Register([FromBody] UserRegistrationRequestDto user)
    {
        if (!ModelState.IsValid)
            return new JsonResult(new Response
                {
                    Success = false,
                    Errors = ["Invalid payload"]
                })
                { StatusCode = 400 };
            
        var existingUser = await userManager.FindByEmailAsync(user.Email);
        if (existingUser != null)
        {
            return new JsonResult(new Response
                {
                    Success = false,
                    Errors = ["Email đã đăng ký trong hệ thống!"]
                })
                { StatusCode = 400 };
        }

        ApplicationUser newUser = new()
        {
            Email = user.Email,
            UserName = user.UserName,
            PhoneNumber = user.PhoneNumber
        };

        var isCreated = await userManager.CreateAsync(newUser, user.Password);
        if (isCreated.Succeeded)
        {
            return Ok(new AuthResponse
            {
                Success = true,
                Result = new AuthResult
                {
                    UserId = newUser.Id
                }
            });
        }

        return new JsonResult(new Response
            {
                Success = false,
                Errors = isCreated.Errors.Select(x => x.Description).ToList()
            })
            { StatusCode = 400 };

    }

    [AllowAnonymous]
    [HttpPost]
    [Route("Login")]
    public async Task<IActionResult> Login([FromBody] UserLoginRequest user)
    {
        if (!ModelState.IsValid)
            return BadRequest(new
                {
                message = "Invalid payload."
                });
            
        var existingUser = await userManager.FindByNameAsync(user.Username);
        if (existingUser == null)
        {
            return BadRequest(new
                {
                message = "Tài khoản không tồn tại trong hệ thống."
                });
        }

        var isCorrect = await userManager.CheckPasswordAsync(existingUser, user.Password);
        if (!isCorrect)
            return BadRequest(new
                {
                message = "Sai tên đăng nhập hoặc mật khẩu."
                });
        var staffViewModel = await staffService.GetStaffByUserId(existingUser.Id);
        if (staffViewModel is { Delete: true })
        {
            return BadRequest(new
                {
                    message = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ admin."
                });
        }

        var listRole = await roleService.GetAllRolesOfUser(existingUser.Id);
        if (listRole.Count == 0)
        {
            return BadRequest(new
            {
                message = "Tài khoản chưa được cấp quyền. Vui lòng liên hệ admin."
            });
        }

        var roles = await userManager.GetRolesAsync(existingUser);
        var userRoles = roles.Select(r => new Claim(ClaimTypes.Role, r)).ToArray();
        //var roleClaims = new List<Claim>() { new Claim("CDM_TEKMEDI/Permission", "HanMuc.View") };
        var listRoleIds = await roleManager.Roles.Where(x => roles.Any(y => x.Name == y)).Select(x => x.Id).ToListAsync();
        var roleClaims = await roleClaimsRepository.Queryable().Where(x => listRoleIds.Any(y => x.RoleId == y))
            .Select(x => new Claim(x.ClaimType, x.ClaimValue)).ToListAsync();

        ClaimsIdentity claimsIdentity = new(new[]
        {
            new Claim("Id", existingUser.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, existingUser.UserName),
            new Claim(JwtRegisteredClaimNames.Email, existingUser.Email),
            // the JTI is used for our refresh token which we will be converting in the next video
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        }.Union(roleClaims).Union(userRoles));
        var jwtToken = GenerateJwtToken(claimsIdentity);

        return Ok(new 
        {
            message = "Login successful",
            data = new AuthResult
            {
                Token = jwtToken,
                UserId = existingUser.Id,
                Staff = staffViewModel,
                RoleList = listRole
            }
        });

    }

    private string GenerateJwtToken(ClaimsIdentity claimsIdentity)
    {
        // Now its ime to define the jwt token which will be responsible for creating our tokens
        var jwtTokenHandler = new JwtSecurityTokenHandler();

        // We get our secret from the appsettings
        var key = Encoding.ASCII.GetBytes(_jwtConfig.Secret);

        // we define our token descriptor
        // We need to utilise claims which are properties in our token which gives information about the token
        // which belong to the specific user who it belongs to
        // so it could contain their id, name, email the good part is that this information is
        //  generated by our server and identity framework which is valid and trusted
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = claimsIdentity,
            // the life span of the token needs to be shorter and utilise refresh token to keep the user signed in
            // but since this is a demo app we can extend it to fit our current need
            Expires = DateTime.UtcNow.AddDays(9999),
            // here we are adding the encryption algorithm information which will be used to decrypt our token
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = jwtTokenHandler.CreateToken(tokenDescriptor);

        var jwtToken = jwtTokenHandler.WriteToken(token);

        return jwtToken;
    }

    [AllowAnonymous]
    [HttpPost]
    [Route("ForgotPassword")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordModel forgotPasswordModel)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var user = await userManager.FindByEmailAsync(forgotPasswordModel.Email);
        if (user == null)
        {
            return BadRequest(new
                {
                message = "Email xác nhận này không được đăng ký xác nhận cho bất kỳ tài khoản nào trong hệ thống."
                });
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var callback = $"/Account/ResetPassword?token={token}&email={user.Email}";

        var message = new Message([user.Email], "Reset Password từ Hệ thống MDM - Tekmedi", callback, null);
        await emailSender.SendEmailAsync(message);
        return Ok(new
        {
            message = "Thành công."
        });
    }

    [AllowAnonymous]
    [HttpPost]
    [Route("ResetPassword")]
    public async Task<IActionResult> ResetPassword(ResetPasswordModel resetPasswordModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await userManager.FindByEmailAsync(resetPasswordModel.Email);
        if (user == null)
        {
            return BadRequest(new
                {
                message = "Email xác nhận này không được đăng ký xác nhận cho bất kỳ tài khoản nào trong hệ thống."
                });
        }

        var resetPassResult = await userManager.ResetPasswordAsync(user, resetPasswordModel.Token, resetPasswordModel.Password);
        if (resetPassResult.Succeeded)
            return Ok(new Response
            {
                Success = true
            });
        foreach (var error in resetPassResult.Errors)
        {
            ModelState.TryAddModelError(error.Code, error.Description);
        }

        return BadRequest(ModelState);

    }

    [Authorize]
    [HttpPost]
    [Route("ChangePassword")]
    public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var existingUser = await userManager.FindByNameAsync(model.Username);

        if (existingUser == null)
        {
            return BadRequest(new
                {
                message = "Tài khoản không tồn tại trong hệ thống."
                });
        }

        var result = await userManager.ChangePasswordAsync(existingUser, model.OldPassword, model.NewPassword);
        if (result.Succeeded)
        {
            return Ok(new
            {
                message = "Đổi mật khẩu Thành công."
            });
        }

        return BadRequest(new
            {
                message ="Có lỗi trong quá trình đổi password. Bạn vui lòng thử lại."
            });
    }

    [Authorize]
    [HttpPost]
    [Route("ChangeEmailConfirm")]
    public async Task<IActionResult> ChangeEmailConfirm(EmailConfirmModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var existingUser = await userManager.FindByNameAsync(model.Username);
        if (existingUser == null)
        {
            return new JsonResult(new Response
                {
                    Success = false,
                    Errors = ["Tài khoản không tồn tại trong hệ thống."]
                })
                { StatusCode = 400 };
        }
        var isCorrect = await userManager.CheckPasswordAsync(existingUser, model.Password);
        if (!isCorrect)
            return new JsonResult(new Response
                {
                    Success = false,
                    Errors = ["Có lỗi trong quá trình đổi password. Bạn vui lòng thử lại."]
                })
                { StatusCode = 400 };
        var token = await userManager.GenerateChangeEmailTokenAsync(existingUser, model.NewEmail);
        var resetPassResult = await userManager.ChangeEmailAsync(existingUser, model.NewEmail, token);
        if (resetPassResult.Succeeded)
            return Ok(new Response
            {
                Success = true,
            });
        foreach (var error in resetPassResult.Errors)
        {
            ModelState.TryAddModelError(error.Code, error.Description);
        }

        return BadRequest(ModelState);
    }

    [HttpGet]
    [Route("GetUsers")]
    public async Task<IActionResult> GetUsers(string? keyword, bool? isLocked, int page = 1, int pageSize = 20)
    {
        var query = userManager.Users.AsQueryable();

        if (!string.IsNullOrEmpty(keyword))
            query = query.Where(u => u.UserName.Contains(keyword) || u.Email.Contains(keyword));

        if (isLocked.HasValue)
            query = query.Where(u => u.LockoutEnabled == isLocked.Value);

        var total = await query.CountAsync();

        // Bước 1: Lấy danh sách user
        var users = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Bước 2: Gọi GetRolesAsync tuần tự
        var result = new List<object>();
        foreach (var u in users)
        {
            var roles = await userManager.GetRolesAsync(u);
            result.Add(new
            {
                u.Id,
                u.UserName,
                u.Email,
                u.PhoneNumber,
                u.LockoutEnabled,
                u.LockoutEnd,
                u.EmailConfirmed,
                u.PhoneNumberConfirmed,
                u.AccessFailedCount,
                u.TwoFactorEnabled,
                u.SecurityStamp,
                u.ConcurrencyStamp,
                u.NormalizedEmail,
                u.NormalizedUserName,
                Roles = roles
            });
        }

        return Ok(new
        {
            TotalCount = total,
            Data = result
        });
    }

}