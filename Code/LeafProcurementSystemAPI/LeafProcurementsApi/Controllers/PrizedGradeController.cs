using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_Context;
using LPS_DataModels.GLTManagement;
using LPS_Dtos.GLTManagement;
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
    public class PrizedGradeController : ControllerBase
    {
        private readonly LeafDbContext _context;

        public PrizedGradeController(LeafDbContext context)
        {
            _context = context;
        }

        [HttpGet("getbyid/{Id:int}")]
        public async Task<IActionResult> GetByID(int Id)
        {
            var grade = await _context.PrizedGrades.FirstOrDefaultAsync(x => x.Id == Id);
            if (grade != null)
            {
                return Ok(grade);
            }
            else
            {
                return NotFound(new { message = "No Record Found" });
            }
        }

        [HttpGet("getall")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _context.PrizedGrades.ToListAsync();
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] PrizedGradeDto dto)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var found = await _context.PrizedGrades.FirstOrDefaultAsync(
                       x => x.Name.ToLower().Trim() == dto.Name.ToLower().Trim());
                    if (found == null)
                    {
                        var model = new PrizedGrade
                        {
                           Name = dto.Name,
                           IsSync = false
                        };
                        await _context.PrizedGrades.AddAsync(model);
                        await _context.SaveChangesAsync();
                        return Ok(new { message = "Prized Grade Saved Successfully" });
                    }
                    return BadRequest(new { message = "Prized Grade with this name already exist" });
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

        [HttpPut("updatePrizedGrade/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] PrizedGradeDto dto)
        {
            try
            {
                var found = await _context.PrizedGrades.FirstOrDefaultAsync(
                       x => x.Name.ToLower().Trim() == dto.Name.ToLower().Trim()
                       && x.Id != id);
                if (found == null)
                {
                    var result = await _context.PrizedGrades.FirstOrDefaultAsync(x => x.Id == id);
                    if (result == null)
                    {
                        return NotFound(new { message = "Prized Grade with the given id Not Found" });
                    }
                    result.Id = id;
                    result.Name = dto.Name;
                    result.IsSync = false;
                    var updated = _context.PrizedGrades.Update(result);
                    await _context.SaveChangesAsync();
                    return Ok(new { message = "Prized Grade Updated Successfully" });
                }
                return BadRequest(new { message = "Prized Grade with this name already exist" });

            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpDelete("deletePrizedGrade/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _context.PrizedGrades.FindAsync(id);
                    if (result != null)
                    {
                        _context.Remove(result);
                        await _context.SaveChangesAsync();
                        return Ok(new { message = "Prized Grade Deleted Successfully" });
                    }
                    return BadRequest(new { message = "Prized Grade With The Given Id Not Found" });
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

        public int GetLoggedUserId()
        {
            if (!User.Identity.IsAuthenticated)
                throw new AuthenticationException();

            string userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;

            return int.Parse(userId);
        }
    }
}
