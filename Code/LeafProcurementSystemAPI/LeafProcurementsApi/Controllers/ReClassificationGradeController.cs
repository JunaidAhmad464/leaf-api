
using LPS_DataModels.Setup;
using LPS_Dtos.Common;
using LPS_Dtos.Setup.ReClassificationGradeDtos;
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
    public class ReClassificationGradeController : ControllerBase
    {
        private readonly ReClassificationGradeService _reClassificationGradeService;

        public ReClassificationGradeController(ReClassificationGradeService reClassificationGradeService)
        {
            _reClassificationGradeService = reClassificationGradeService;
        }

        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            try
            {
                var reClassificationGrade = _reClassificationGradeService.Get(Id);
                if (reClassificationGrade != null)
                {
                    ReClassificationGradeDto reClassificationGradeDto = new ReClassificationGradeDto
                    {
                        GradeId = reClassificationGrade.GradeId,
                        GradeDescription = reClassificationGrade.GradeDescription
                    };
                    return Ok(reClassificationGrade);
                }
                else
                {
                    return NotFound(new { Message = "No Record Found" });
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpPost("checkduplicate")]
        public async Task<IActionResult> CheckDuplicate([FromBody] DuplicateName data)
        {
            try
            {
                var reclassified = await _reClassificationGradeService.CheckDuplicate(data.id, data.Name);
                if (reclassified != null)
                {
                    return BadRequest(new { message = "Re-Classified with this Name already exist" });
                }
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went wrong" });
            }
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            try
            {
                var RCG = _reClassificationGradeService.GetAll();
                var data = RCG.Select(x => new ReClassificationGradeDto
                           {
                               GradeId = x.GradeId,
                               GradeDescription = x.GradeDescription
                           }).ToList();
                return Ok(data);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("rejectreclassifiedgrades")]
        public IActionResult RejectGrades()
        {
            try
            {
                var RCG = _reClassificationGradeService.GetAll();
                var data = RCG.Where(x => x.GradeDescription == "RBC" || x.GradeDescription == "RBG")
                            .Select(x => new ReClassificationGradeDto
                            {
                                GradeId = x.GradeId,
                                GradeDescription = x.GradeDescription
                            }).ToList();               
                return Ok(data);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] ReClassificationGradeDto reClassificationGradeDto)
        {

            try
            {
                if (ModelState.IsValid)
                {
                    var model = new ReClassificationGrade
                    {
                        GradeId = reClassificationGradeDto.GradeId,
                        GradeDescription = reClassificationGradeDto.GradeDescription,
                        IsSync = false,
                        CreatedBy = GetLoggedUserId(),
                        IsActive = true,
                        IsDeleted = false,
                        CreatedOn = DateTime.Now
                    };

                    var result = await _reClassificationGradeService.AddAsync(model);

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
        public async Task<IActionResult> Update(int Id, [FromBody] ReClassificationGradeDto reClassificationGradeDto)
        {
            try
            {
                var result =  _reClassificationGradeService.Get(Id);
                if (result != null)
                {

                    result.GradeId = Id;
                    result.GradeDescription = reClassificationGradeDto.GradeDescription;
                    result.IsSync = false;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    var updated = await _reClassificationGradeService.UpdateAsync(result);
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
                return BadRequest(new { message = "Grade with the given id Not Found" });

            }


        }

        [HttpDelete("DeleteGrade/{id:int}")]
        public async Task<IActionResult> Delete(int Id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _reClassificationGradeService.DeleteById(Id);
                    return Ok(new { message = "Grade Deleted Successfully" });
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
