using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_DataModels.GLTManagement;
using LPS_Dtos.Common;
using LPS_Dtos.Setup;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class GLTSubGradeController : ControllerBase
    {
        private readonly GLTSubGradeService _subGradeService;
        public GLTSubGradeController(GLTSubGradeService subGradeService)
        {
            _subGradeService = subGradeService;
        }

        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            GLTSubGrade subGrade;

            subGrade = _subGradeService.Get(Id);
            if (subGrade != null)
            {
                var subGradeDto = new GLTSubGradeDto
                {
                    SubGradeId = subGrade.SubGradeId,
                    SubGradeRate = subGrade.SubGradeRate,
                    SubGradeDescription = subGrade.SubGradeDescription
                };
                return Ok(subGradeDto);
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
                var subgrade = await _subGradeService.CheckDuplicate(data.id, data.Name, data.LocationId);
                if (subgrade != null)
                {
                    return BadRequest(new { message = "SubGrade with this Name already exist" });
                }
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went wrong" });
            }
        }

        [HttpGet("getallbyGrade/{id:int}")]
        public IActionResult GetAllbyGrade(int id)
        {
            List<GLTSubGradeDto> subGradelist = new List<GLTSubGradeDto>();
            try
            {
                var result = _subGradeService.GetAllByGrade(id).ToList();
                foreach (var item in result)
                {
                    GLTSubGradeDto subGradeDto = new GLTSubGradeDto
                    {
                        SubGradeId = item.SubGradeId,
                        SubGradeRate = item.SubGradeRate,
                        SubGradeDescription = item.SubGradeDescription
                    };
                    subGradelist.Add(subGradeDto);
                }
                return Ok(subGradelist);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            List<GLTSubGradeDto> subGradelist = new List<GLTSubGradeDto>();
            try
            {
                var result = _subGradeService.GetAll().ToList();
                foreach (var item in result)
                {
                    GLTSubGradeDto subGradeDto = new GLTSubGradeDto
                    {
                        SubGradeId = item.SubGradeId,
                        SubGradeRate = item.SubGradeRate,
                        SubGradeDescription = item.SubGradeDescription,
                        GradeId = item.GradeId
                    };
                    subGradelist.Add(subGradeDto);
                }
                return Ok(subGradelist);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getallbyglt/{id:int}")]
        public IActionResult GetAllByGLT(int id)
        {
            try
            {
                var result = _subGradeService.GetAllByLocation(id).ToList();
                var list = result.Select(x => new GLTSubGradeDto
                {
                    SubGradeId = x.SubGradeId,
                    SubGradeRate = x.SubGradeRate,
                    SubGradeDescription = x.SubGradeDescription,
                    GradeId = x.GradeId
                }).ToList();
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] GLTSubGradeDto subGradeDto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var model = new GLTSubGrade
                    {
                        SubGradeDescription = subGradeDto.SubGradeDescription,
                        SubGradeRate = subGradeDto.SubGradeRate,
                        GradeId = subGradeDto.GradeId,
                        IsSync = false,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now
                    };
                    var result = await _subGradeService.AddAsync(model);

                    if (result)
                    {
                        return Ok(new { message = "Sub Grade Information Saved" });
                    }
                    return BadRequest(new { message = "Invalid Record" });
                }
                return StatusCode(403, new { message = "Invalid Record" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPut("updateSubGrade/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] GLTSubGradeDto subGradeDto)
        {
            try
            {
                var result = _subGradeService.Get(id);
                if (result != null)
                {
                    result.SubGradeId = id;
                    result.GradeId = subGradeDto.GradeId;
                    result.SubGradeDescription = subGradeDto.SubGradeDescription;
                    result.SubGradeRate = subGradeDto.SubGradeRate;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.IsSync = false;
                    var updated = await _subGradeService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Sub Grade Updated Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Something Went Wrong" });
                    }
                }
                else
                {
                    return NotFound(new { message = "Sub Grade with the given id Not Found" });
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpDelete("deleteSubGrade/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _subGradeService.DeleteById(id);
                    return Ok(new { message = "Sub Grade Deleted Successfully" });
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
