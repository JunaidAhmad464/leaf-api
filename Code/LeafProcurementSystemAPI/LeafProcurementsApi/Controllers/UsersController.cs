using LeafProcurementsApi.Helpers;
using LPS_Context;
using LPS_DataModels.UserPermissions;
using LPS_DataModels.Users;
using LPS_Dtos.UserPermissions;
using LPS_Dtos.Users;
using LPS_Services.Users.Interfaces;
using LPS_Services.Users.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _usermanager;
        private readonly IUserService _userService;
        private readonly LeafDbContext _context;

        public UsersController(UserManager<ApplicationUser> userManager, IUserService userService,
                               LeafDbContext context)
        {
            _usermanager = userManager;
            _userService = userService;
            _context = context;
        }

        [Authorize]
        [HttpGet("getallusers")]
        public IActionResult GetAllUsers()
        {
            try
            {
                List<UsersDto> usersDto = new List<UsersDto>();
                var users = _userService.GetAllUsers().ToList();
                foreach (var user in users)
                {
                    var roles = _userService.GetUserRole(user.Id);
                    var appuser = new UsersDto()
                    {
                        Id = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        Phone = user.Phone,
                        Roles = roles,
                        IsActive = user.LockoutEnabled
                    };
                    usersDto.Add(appuser);
                }
                return Ok(usersDto);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [Authorize]
        [HttpGet("getLocations")]
        public async Task<IActionResult> GetLocations([FromQuery] string data)
        {
            try
            {
                if (data == "Ware House")
                {
                    List<LocationHubDto> list = new List<LocationHubDto>();
                    var locations = await _context.LocationHubs
                        .Where(x => x.Type.ToLower().Trim() == data.ToLower().Trim()).ToListAsync();
                    foreach (var item in locations)
                    {
                        var warehouse = await _context.WareHouses.FindAsync(item.LocationId);
                        if (warehouse != null)
                        {
                            var loc = new LocationHubDto
                            {
                                Id = item.Id,
                                Type = item.Type,
                                Label = warehouse.GLTId > 0 ? item.Label + " - " + "GLT" : item.Label + " - " + "Main",
                                LocationId = item.LocationId
                            };
                            list.Add(loc);
                        }
                    }
                    return Ok(list);
                }
                else
                {
                    var locations = await _context.LocationHubs
                        .Where(x => x.Type.ToLower().Trim() == data.ToLower().Trim())
                        .Select(x => new LocationHubDto
                        {
                            Id = x.Id,
                            Type = x.Type,
                            Label = x.Label,
                            LocationId = x.LocationId
                        }).ToListAsync();
                    return Ok(locations);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [Authorize]
        [HttpGet("manageUserAuthHistory/{id:int}")]
        public IActionResult ManageUserAuthHistory(int id)
        {
            try
            {
                _userService.ManageUserAuthHistoryOnSignOut(id);
                return Ok();
            }
            catch (Exception)
            {
                throw;
            }
        }

        [Authorize]
        [HttpGet("getuserbyid/{id:int}")]
        public IActionResult GetUserbyId(int Id)
        {

            try
            {
                List<UsersDto> usersDto = new List<UsersDto>();
                var user = _userService.GetUsersById(Id);
                if (user != null)
                {
                    var appuser = new UsersDto()
                    {
                        Id = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        Phone = user.Phone
                    };
                    usersDto.Add(appuser);
                }
                return Ok(usersDto);
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [Authorize]
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] UsersDto usersDto)
        {
            try
            {
                if (!await _userService.UserExist(usersDto.Email))
                {

                    var user = new ApplicationUser
                    {
                        UserName = usersDto.Email,
                        FirstName = usersDto.FirstName,
                        LastName = usersDto.LastName,
                        Email = usersDto.Email,
                        Phone = usersDto.Phone,
                        LastActive = usersDto.LastActive,
                        LocationId = usersDto.location,
                        IsSync = false

                    };
                    var result = _usermanager.CreateAsync(user, usersDto.Password);
                    if (result.Result.Succeeded)
                    {
                        List<UserPermission> permissions = new List<UserPermission>();
                        List<string> roles = new List<string>();
                        List<int> rolesIds = new List<int>();
                        foreach (var item in usersDto.RolesList)
                        {
                            roles.Add(item.RoleName);
                            rolesIds.Add(item.RoleId);
                        }
                        await _usermanager.AddToRolesAsync(user, roles);
                        var ids = string.Join(",", rolesIds.ToArray());

                        SQLHelper.PostSql(_context, @"sp_InsertUserPermission", new Dictionary<string, object>
                        {
                            {@"RoleId",ids },
                            {@"UserId", user.Id},
                            {@"CreatedBy",GetLoggedUserId() }
                        });
                        return Ok(new { message = "New User Created Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Something Went Wrong" });
                    }
                }
                else
                {
                    return BadRequest(new { message = "User " + usersDto.Email + " is Already Exist" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [Authorize]
        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UsersDto usersDto)
        {
            try
            {
                var checkuser = _userService.GetUsersById(id);

                if (checkuser != null)
                {
                    checkuser.Id = id;
                    checkuser.FirstName = usersDto.FirstName;
                    checkuser.LastName = usersDto.LastName;
                    checkuser.Phone = usersDto.Phone;
                    checkuser.IsSync = false;

                    var updateuser = await _userService.UpdateUsers(checkuser);
                    if (updateuser)
                    {
                        return Ok(new { message = "User Updated Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Something Went Wrong" });
                    }
                }
                else
                {
                    return NotFound(new { message = "User with the given id Not Found" });
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }

        }

        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var checkuser = _userService.GetUsersById(id);

                if (checkuser != null)
                {
                    checkuser.Id = id;
                    checkuser.LockoutEnabled = true;
                    checkuser.IsSync = false;

                    var updateuser = await _userService.UpdateUsers(checkuser);
                    if (updateuser)
                    {
                        return Ok(new { message = "User has been InActive Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Something Went Wrong" });
                    }
                }
                else
                {
                    return NotFound(new { message = "User with the given id Not Found" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpGet("activate/{id:int}")]
        public async Task<IActionResult> Activate(int id)
        {
            try
            {
                var checkuser = _userService.GetUsersById(id);

                if (checkuser != null)
                {
                    checkuser.Id = id;
                    checkuser.LockoutEnabled = false;
                    checkuser.IsSync = false;

                    var updateuser = await _userService.UpdateUsers(checkuser);
                    if (updateuser)
                    {
                        return Ok(new { message = "User has been Activated Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Something Went Wrong" });
                    }
                }
                else
                {
                    return NotFound(new { message = "User with the given id Not Found" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        } 
        [HttpPost("resetPassowrd")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            try
            {
                var checkuser = _userService.GetUsersById(dto.UserId);

                if (checkuser != null)
                {
                    var token = await _usermanager.GeneratePasswordResetTokenAsync(checkuser);
                    var result = await _usermanager.ResetPasswordAsync(checkuser, token, dto.Password);
                    if (result.Succeeded)
                    {
                        return Ok(new { message = "Password has been Reset Successfully" });
                    }else
                    {
                        return BadRequest(new { message = "Password Not Reset, Please try again" });
                    }
                }
                else
                {
                    return NotFound(new { message = "User with the given id Not Found" });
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


