using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LPS_DataModels.Users;
using LPS_Dtos.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        public RoleController(RoleManager<ApplicationRole> roleManager)
        {
            _roleManager = roleManager;
        }

        [Authorize]
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] RoleDto role)
        {
            try
            {
                if (!await _roleManager.RoleExistsAsync(role.RoleName))
                {
                    var model = new ApplicationRole
                    {
                        Name = role.RoleName,
                        IsSync = false
                    };
                    var result = await _roleManager.CreateAsync(model);
                    if (result.Succeeded)
                    {
                        return Ok(new { message = "New Role Created Successfully" });
                    }else
                    {
                        return BadRequest(new { message = "Something Went Wrong" });
                    }
                }else
                {
                    return BadRequest(new { message = "Role " + role.RoleName + " is Already Exist" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [Authorize]
        [HttpGet("getroles")]
        public IActionResult GetRoles()
        {
            try
            {
                List<RoleDto> roles = new List<RoleDto>();
                var result = _roleManager.Roles.ToList();
                foreach (var role in result)
                {
                    var rol = new RoleDto
                    {
                        RoleId = role.Id,
                        RoleName = role.Name
                    };
                    roles.Add(rol);
                }
                return Ok(roles);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }

        }
        [Authorize]
        [HttpGet("getbyid/{id:int}")]
        public async Task<IActionResult> GetRole(int id)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id.ToString());
                var model = new RoleDto
                {
                    RoleId = role.Id,
                    RoleName = role.Name
                };
                return Ok(model);
            }
            catch (Exception)
            {

                return BadRequest(new {message =  "Something Went Wrong"});
            }
        }
        [Authorize]
        [HttpPut("updateRole/{id:int}")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] RoleDto role)
        {
            try
            {
                var result = await _roleManager.FindByIdAsync(id.ToString());
                if (result == null)
                {
                    return NotFound(new { message = "Role with the given id Not Found" });
                }else
                {
                    result.Name = role.RoleName;
                    result.IsSync = false;
                    var updated = await _roleManager.UpdateAsync(result);
                    if (updated.Succeeded)
                    {
                        return Ok(new { message = "Role Updated Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Something Went Wrong" });
                    }
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [Authorize]
        [HttpDelete("deleteRole/{id:int}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            try
            {
                var result = await _roleManager.FindByIdAsync(id.ToString());
                if (result == null)
                {
                    return NotFound(new { message = "Role with the given id Not Found" });
                }
                else
                {
                    var updated = await _roleManager.DeleteAsync(result);
                    if (updated.Succeeded)
                    {
                        return Ok(new { message = "Role Deleted Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Something Went Wrong" });
                    }
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        
    }
}
