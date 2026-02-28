using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using LeafProcurementsApi.Configurations.JwtAuth;
using LeafProcurementsApi.Helpers;
using LPS_Context;
using LPS_DataModels.Users;
using LPS_Dtos.Administration;
using LPS_Dtos.Setup.QuotaDtos;
using LPS_Dtos.UserPermissions;
using LPS_Dtos.Users;
using LPS_Services.Users.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace LeafProcurementsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class AuthenticationController : ControllerBase
    {
        private readonly IJwtAuthManager _jwtAuthManager;
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly LeafDbContext _context;
        private readonly IConfiguration _config;

        public AuthenticationController(IJwtAuthManager jwtAuthManager, IAuthService authService,
                IUserService userService, LeafDbContext context, IConfiguration config)
        {
            _jwtAuthManager = jwtAuthManager;
            _authService = authService;
            _userService = userService;
            _context = context;
            _config = config;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var result = _authService.Login(request).Result;
            if (result == null)
            {
                return Unauthorized(new { Message = "Invalid Login Attempt" });
            }
            if (result.LockoutEnabled == true)
            {
                return Unauthorized(new { Message = "User is not Active, please contact to administration for further details." });
            }

            var roles = _userService.GetUserRole(result.Id);
            var claims = new Claim[]
            {
                new Claim(ClaimTypes.Name,result.UserName),
                new Claim(ClaimTypes.NameIdentifier, result.Id.ToString())
            };
            foreach (var role in roles)
            {
                claims.Append(new Claim(ClaimTypes.Role, role));
            }

            var jwtResult = _jwtAuthManager.GenerateTokens(result.UserName, claims, DateTime.Now);
            var location = await _context.LocationHubs.FirstOrDefaultAsync(x => x.Id == result.LocationId);
            var qoutient = await _context.Locations.FirstOrDefaultAsync(x => x.LocationId == location.LocationId);
            var dayopen = await _context.DayOpen
                            .Where(x => x.LocationHubId == result.LocationId && x.IsOpen == true)
                            .Select(x => new DayOpenDto
                            {
                                Id = x.Id,
                                CurrentDate = x.CurrentDate,
                                DueDate = x.DueDate,
                                IsOpen = x.IsOpen,
                                OpenBy = x.OpenBy,
                                CloseBy = x.CloseBy,
                                LocationHubId = x.LocationHubId,
                                PaymentModeId = x.PaymentModeId,
                            })
                            .FirstOrDefaultAsync();
            var quota = await _context.Quotas.
                Where(x => x.LocationId == (location != null ? location.LocationId : 0)
                        && x.IsActive == true && x.IsDeleted == false)
                .Select(x => new QuotaDto{
                        QuotaId = x.QuotaId,
                        BaleMinimum = x.BaleMinimum,
                        BaleMaximum = x.BaleMaximum,
                        LocationId = x.LocationId
                    }).FirstOrDefaultAsync();
            var listdata = SQLHelper.PostSql(_context, @"sp_GetUserPermission", new Dictionary<string, object>
                {
                    {@"UserId",result.Id }
                });
            List<UserMenuDto> data = JsonConvert.DeserializeObject<List<UserMenuDto>>(listdata);
            var mainmenu = new MainMenuDto();
            if (data != null)
            {
                List<ParentMenuDto> parentlist = new List<ParentMenuDto>();
                foreach (var item in data)
                {
                    if (String.IsNullOrEmpty(item.Parent) && item.IsSelected == true)
                    {
                        List<ChildMenuDto> childlist = new List<ChildMenuDto>();
                        var submenu = new SubMenuDto();
                        var filteredChilds1 = data.Where(x => x.Parent != null).ToList();
                        var filteredChilds = filteredChilds1.Where(x => x.Parent.ToLower().Trim() == item.Title.ToLower().Trim()
                                                                   && x.IsSelected == true).ToList();
                        foreach (var child in filteredChilds)
                        {
                            var childmenu = new ChildMenuDto()
                            {
                                Title = child.Title,
                                Page = child.Page
                            };
                            childlist.Add(childmenu);
                        }
                        submenu.Items = childlist;
                        var parent = new ParentMenuDto
                        {
                            Title = item.Title,
                            Icon = item.Icon,
                            Page = item.Page,
                            Submenu = submenu
                        };
                        parentlist.Add(parent);
                    }
                }
                mainmenu.Items = parentlist;
            }
            _userService.ManageUserAuthHistory(result.Id);
            return Ok(new LoginResult
            {
                UserName = result.UserName,
                UserId = result.Id,
                Roles = roles,
                OriginalUserName = result.UserName,
                AccessToken = jwtResult.AccessToken,
                RefreshToken = jwtResult.RefreshToken.TokenString,
                Location = location,
                DayOpen = dayopen,
                Menus = mainmenu,
                Quota = quota,
                Qoutient = qoutient != null ? qoutient.Qoutient : 0,
                BankId = qoutient != null ? qoutient.BankId : 0,
                BranchId = qoutient != null ? qoutient.BranchId : 0,
                Frieght = qoutient != null ? qoutient.Frieght : 0,
            });
        }
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> SignUp([FromBody] RegisterDto register)
        {
            var User = new ApplicationUser
            {
                UserName = register.email,
                Email = register.email,
                FirstName = register.firstName,
                LastName = register.lastName,
                Phone = register.phone,
                IsSync = false,
                LastActive = DateTime.Now

            };
            var result = await _authService.Register(User, register.password);
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("getverison")]
        public IActionResult GetVersion()
        {
            return Ok(new { version = _config.GetSection("Version:Number").Value });
        }
    }
}
