using LPS_Context;
using LPS_DataModels.Setup;
using LPS_Dtos.Common;
using LPS_Dtos.Setup.GradeDtos;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
    public class GradeController : ControllerBase
    {

        private readonly GradeService _gradeService;
        private readonly SubGradeService _subGradeService;
        public GradeController(GradeService gradeService, SubGradeService subGradeService)
        {
            _gradeService = gradeService;
            _subGradeService = subGradeService;
        }

        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            Grade grade;

            grade = _gradeService.Get(Id);
            if (grade != null)
            {
                return Ok(grade);
            }
            else
            {
                return NotFound(new { message = "No Record Found" });
            }
        }

        [HttpPost("checkduplicate")]
        public async Task<IActionResult> CheckDuplicate([FromBody] DuplicateName data)
        {
            try
            {
                var grade = await _gradeService.CheckDuplicate(data.id, data.Name, data.LocationId);
                if (grade != null)
                {
                    return BadRequest(new { message = "Grade with this Name already exist" });
                }
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went wrong" });
            }
        }

        [HttpGet("getall/{id:int}")]
        public IActionResult GetAll(int id)
        {
            try
            {
                var result = new List<Grade>();
                if (id > 0)
                {
                    result = _gradeService.GetAllByLocation(id).ToList();
                }else
                {
                    result = _gradeService.GetAll().ToList();
                }
                
                var list = result.Select(x => new GradeDto
                {
                    GradeID = x.GradeID,
                    GradeDescription = x.GradeDescription,
                    Location = x.Location.Name,
                    LocationId = x.LocationId
                }).ToList();
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getallByLocation/{id:int}")]
        public IActionResult GetAllByLocation(int id)
        {
            try
            {
                var result = _gradeService.GetAllByLocation(id).ToList();
                var list = result.Select(x => new GradeDto
                {
                    GradeID = x.GradeID,
                    GradeDescription = x.GradeDescription,
                    Location = x.Location.Name,
                    LocationId = x.LocationId
                }).ToList();
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] GradeDto gradeDto)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var model = new Grade
                    {
                        GradeDescription = gradeDto.GradeDescription,
                        LocationId = gradeDto.LocationId,
                        IsSync = false,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now
                    };
                    var result = await _gradeService.AddAsync(model);

                    if (result)
                    {
                        return Ok(new { message = "Grade Information Saved" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Invalid Record" });
                    }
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

        [HttpPut("updateGrade/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] GradeDto gradeDto)
        {
            try
            {
                var result = _gradeService.Get(id);
                if (result != null)
                {
                    result.GradeID = id;
                    result.GradeDescription = gradeDto.GradeDescription;
                    result.LocationId = gradeDto.LocationId;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.IsSync = false;
                    var updated = await _gradeService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Grade Updated Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Something Went Wrong" });
                    }

                }
                else
                {
                    return NotFound(new { message = "Grade with the given id Not Found" });
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpDelete("deleteGrade/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    var check = await _subGradeService.GetByGrade(id);
                    if (check == null)
                    {
                        var result = await _gradeService.DeleteById(id);
                        return Ok(new { message = "Grade Deleted Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Please Delete Sub Grades First" });
                    }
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
