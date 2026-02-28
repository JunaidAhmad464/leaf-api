using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_Context;
using LPS_DataModels.Setup;
using LPS_Dtos.Setup.GLTDtos;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class GLTController : ControllerBase
    {
        private readonly GLTService _gLTService;
        private readonly LeafDbContext _context;

        public GLTController(GLTService gLTService, LeafDbContext context)
        {
            _gLTService = gLTService;
            _context = context;
        }

        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            try
            {

                var glt = _gLTService.Get(Id);
                if (glt != null)
                {
                    var dto = new GLTDto
                    {
                        Id = glt.Id,
                        GltCode = glt.GLTCode,
                        Name = glt.Name,
                        ContactPerson = glt.ContactPerson,
                        PhoneNumber = glt.PhoneNumber,
                        Address = glt.Address,
                        MaximumWeightLimit = glt.MaximumWeightLimit
                    };
                    return Ok(glt);
                }
                else
                {
                    return NotFound(new { message = "No Record Found" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            List<GLTDto> gltdtos = new List<GLTDto>();
            try
            {
                var result = _gLTService.GetAll().ToList();
                foreach (var item in result)
                {
                    var dto = new GLTDto
                    {
                        Id = item.Id,
                        GltCode = item.GLTCode,
                        Name = item.Name,
                        ContactPerson = item.ContactPerson,
                        PhoneNumber = item.PhoneNumber,
                        Address = item.Address,
                        MaximumWeightLimit = item.MaximumWeightLimit
                    };
                    gltdtos.Add(dto);
                }
                return Ok(gltdtos);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] GLTDto dto)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var found = await _context.GLTs.FirstOrDefaultAsync(
                        x => x.Name.ToLower().Trim() == dto.Name.ToLower().Trim()
                        && x.IsActive == true && x.IsDeleted == false);
                    if (found == null)
                    {
                        var model = new GLT
                        {
                            GLTCode = await GLTCode(),
                            Name = dto.Name,
                            ContactPerson = dto.ContactPerson,
                            PhoneNumber = dto.PhoneNumber,
                            Address = dto.Address,
                            IsSync = false,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now,
                            MaximumWeightLimit = dto.MaximumWeightLimit
                        };
                        var result = await _gLTService.AddGLTAsync(model);

                        if (result > 0)
                        {
                            var hub = new LocationHub
                            {
                                Type = "GLT",
                                Label = model.Name,
                                LocationId = result,
                                IsSync = false,
                            };
                            await _context.LocationHubs.AddAsync(hub);
                            await _context.SaveChangesAsync();
                            return Ok(new { message = "GLT Information Saved" });
                        }
                        return BadRequest(new { message = "Invalid Record" });
                    }
                    return BadRequest(new { message = "GLT with this name already exist" });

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

        [HttpPut("updateGLT/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] GLTDto dto)
        {
            try
            {
                var found = await _context.GLTs.FirstOrDefaultAsync(
                        x => x.Name.ToLower().Trim() == dto.Name.ToLower().Trim()
                        && x.IsActive == true && x.IsDeleted == false
                        && x.Id != id);
                if (found == null)
                {
                    var result = _gLTService.Get(id);
                    if (result == null)
                    {
                        return NotFound(new { message = "GLT with the given id Not Found" });
                    }
                    result.Id = id;
                    result.GLTCode = dto.GltCode;
                    result.Name = dto.Name;
                    result.ContactPerson = dto.ContactPerson;
                    result.PhoneNumber = dto.PhoneNumber;
                    result.Address = dto.Address;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.IsSync = false;
                    result.MaximumWeightLimit = dto.MaximumWeightLimit;
                    var updated = await _gLTService.UpdateAsync(result);
                    if (updated)
                    {
                        var hub = await _context.LocationHubs
                            .Where(x => x.LocationId == result.Id && x.Type == "GLT").FirstOrDefaultAsync();
                        hub.Type = "GLT";
                        hub.Label = result.Name;
                        hub.LocationId = result.Id;
                        hub.IsSync = false;
                        _context.LocationHubs.Update(hub);
                        await _context.SaveChangesAsync();
                        return Ok(new { message = "GLT Updated Successfully" });
                    }
                    return BadRequest(new { message = "Something Went Wrong" });
                }
                return BadRequest(new { message = "GLT with this name already exist" });

            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpDelete("deleteGLT/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _gLTService.DeleteById(id);
                    var hub = await _context.LocationHubs
                        .Where(x => x.LocationId == id && x.Type == "GLT").FirstOrDefaultAsync();
                    if (hub != null)
                    {
                        _context.LocationHubs.Remove(hub);
                        await _context.SaveChangesAsync();
                    }
                    return Ok(new { message = "GLT Deleted Successfully" });
                }
                else
                {
                    return BadRequest(new { message = "Something went Wrong" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpGet("getGLTCode")]
        public async Task<IActionResult> GetGLTCode()
        {
            try
            {
                string code = await GLTCode();
                return Ok(new { gltcode = code });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        private async Task<string> GLTCode()
        {
            string gltCode = "0";
            int code = 0;
            var glt = await _gLTService.GetLastGLT();
            if (glt != null)
            {
                string[] list = glt.GLTCode.Split("-");
                code = Convert.ToInt32(list[1]);
                code += 1;
                gltCode = "GLT" + "-" + code;
                return gltCode;
            }
            else
            {
                gltCode = "GLT-1";
                return gltCode;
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
