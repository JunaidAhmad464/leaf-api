using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LeafProcurementsApi.Helpers;
using LPS_Context;
using LPS_DataModels.UserPermissions;
using LPS_Dtos.UserPermissions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class UserPermissionController : ControllerBase
    {
        private readonly LeafDbContext _context;

        public UserPermissionController(LeafDbContext context)
        {
            _context = context;
        }

        [HttpGet("getallMenus/{id:int}")]
        public IActionResult GetAll(int id)
        {
            try
            {
                var listdata = SQLHelper.PostSql(_context, @"sp_GetRolePermission",
                new Dictionary<string, object> {
                    {"@RoleId", id}
                });
                List<MenuDto> data = JsonConvert.DeserializeObject<List<MenuDto>>(listdata);
                List<MenuDto> menus = new List<MenuDto>();
                foreach (var item in data)
                {
                    if (String.IsNullOrEmpty(item.Parent))
                    {
                        var parent = new MenuDto
                        {
                            MenuId = item.MenuId,
                            Title = item.Title,
                            Icon = item.Icon,
                            Page = item.Page,
                            IsRead = item.IsRead,
                            IsWrite = item.IsWrite,
                            IsPrint = item.IsPrint,
                            RoleId = item.RoleId,
                            Parent = item.Parent,
                            IsSelected = item.IsSelected
                        };
                        menus.Add(parent);
                        var filteredChilds1 = data.Where(x => x.Parent != null).ToList();
                        var filteredChilds = filteredChilds1.Where(x => x.Parent.ToLower().Trim() == item.Title.ToLower().Trim()).ToList();
                        foreach (var child in filteredChilds)
                        {
                            var chil = new MenuDto
                            {
                                MenuId = child.MenuId,
                                Title = child.Title, 
                                Icon = child.Icon,
                                Page = child.Page,
                                IsRead = child.IsRead,
                                IsWrite = child.IsWrite,
                                IsPrint = child.IsPrint,
                                RoleId  = child.RoleId,
                                Parent = child.Parent,
                                IsSelected = child.IsSelected
                            };
                            menus.Add(chil);
                        }
                    }
                }
                return Ok(menus);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpGet("getallUserPermission/{id:int}")]
        public IActionResult GetAllUserPermission(int id)
        {
            try
            {
                var listdata = SQLHelper.PostSql(_context, @"sp_GetUserPermission", new Dictionary<string, object>
                {
                    {@"UserId",id }
                });
                List<UserMenuDto> data = JsonConvert.DeserializeObject<List<UserMenuDto>>(listdata);
                List<UserMenuDto> menus = new List<UserMenuDto>();
                foreach (var item in data)
                {
                    if (String.IsNullOrEmpty(item.Parent))
                    {
                        var parent = new UserMenuDto
                        {
                            MenuId = item.MenuId,
                            Title = item.Title,
                            Icon = item.Icon,
                            Page = item.Page,
                            IsRead = item.IsRead,
                            IsWrite = item.IsWrite,
                            IsPrint = item.IsPrint,
                            UserId = item.UserId,
                            Parent = item.Parent,
                            IsSelected = item.IsSelected
                        };
                        menus.Add(parent);
                        var filteredChilds1 = data.Where(x => x.Parent != null).ToList();
                        var filteredChilds = filteredChilds1.Where(x => x.Parent.ToLower().Trim() == item.Title.ToLower().Trim()).ToList();
                        foreach (var child in filteredChilds)
                        {
                            var chil = new UserMenuDto
                            {
                                MenuId = child.MenuId,
                                Title = child.Title,
                                Icon = child.Icon,
                                Page = child.Page,
                                IsRead = child.IsRead,
                                IsWrite = child.IsWrite,
                                IsPrint = child.IsPrint,
                                UserId = child.UserId,
                                Parent = child.Parent,
                                IsSelected = child.IsSelected
                            };
                            menus.Add(chil);
                        }
                    }
                }
                return Ok(menus);
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("addRolePermissions")]
        public async Task<IActionResult> AddRolePermissions([FromBody] RolePermissionDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var roles = _context.RolePermissions.Where(x => x.RoleId == dto.RoleId).ToList();
                    _context.RolePermissions.RemoveRange(roles);
                    List<RolePermission> permissions = new List<RolePermission>();
                    foreach (var item in dto.RolePermissions)
                    {
                        var model = new RolePermission
                        {
                            MenuId = item.MenuId,
                            RoleId = item.RoleId,
                            IsRead = item.IsRead,
                            IsWrite = item.IsWrite,
                            IsPrint = item.IsPrint,
                            IsSelected = item.IsSelected,
                            IsSync = false,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now
                        };
                        permissions.Add(model);
                    }
                    await _context.RolePermissions.AddRangeAsync(permissions);
                    await _context.SaveChangesAsync();

                    return Ok(new { message = "Role Permissions Updated Successfully" });
                }
                else
                {
                    return StatusCode(403, new { message = "Invalid Record" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("addUserPermissions")]
        public async Task<IActionResult> AddUserPermissions([FromBody] UserPermissionDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var users = _context.UserPermissions.Where(x => x.UserId == dto.UserId).ToList();
                    _context.UserPermissions.RemoveRange(users);
                    List<UserPermission> permissions = new List<UserPermission>();
                    foreach (var item in dto.UserPermissions)
                    {
                        var model = new UserPermission
                        {
                            MenuId = item.MenuId,
                            UserId = item.UserId,
                            IsRead = item.IsRead,
                            IsWrite = item.IsWrite,
                            IsPrint = item.IsPrint,
                            IsSelected = item.IsSelected,
                            IsSync = false,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now
                        };
                        permissions.Add(model);
                    }
                    await _context.UserPermissions.AddRangeAsync(permissions);
                    await _context.SaveChangesAsync();

                    return Ok(new { message = "User Permissions Updated Successfully" });
                }
                else
                {
                    return StatusCode(403, new { message = "Invalid Record" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }
        public int GetLoggedUserId()
        {
            if (!User.Identity.IsAuthenticated)
                throw new AuthenticationException();

            string userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;

            return int.Parse(userId);
        }
    }
}
