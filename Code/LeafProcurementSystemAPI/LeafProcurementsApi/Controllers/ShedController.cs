using LPS_DataModels.Setup;
using LPS_Dtos.Setup.Shed;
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
    public class ShedController : ControllerBase
    {

        private readonly ShedService _shedService;
        public ShedController(ShedService shedService)
        {
            _shedService = shedService;
        }


        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            try
            {
                Shed shed;
                shed = _shedService.Get(Id);
                if (shed != null)
                {
                    var shedDto = new ShedDto
                    {
                        ShedId = shed.ShedId,
                        ShedCode = shed.ShedCode,
                        ShedDescription = shed.ShedDescription,
                        LocationId = shed.LocationId
                    };
                    return Ok(shed);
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

        [HttpGet("getallbyLocation/{id:int}")]
        public IActionResult GetAll(int id)
        {
            List<ShedDto> shedDtos = new List<ShedDto>();
            try
            {
                var result = _shedService.GetAllByLocation(id).ToList();
                foreach (var item in result)
                {
                    ShedDto shedDto = new ShedDto
                    {
                        ShedId = item.ShedId,
                        ShedCode = item.ShedCode,
                        ShedDescription = item.ShedDescription,
                        LocationId = item.LocationId
                    };
                    shedDtos.Add(shedDto);
                }
                return Ok(shedDtos);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] ShedDto shedDtos)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var model = new Shed
                    {
                        ShedCode = shedDtos.ShedCode,
                        ShedDescription = shedDtos.ShedDescription,
                        LocationId = shedDtos.LocationId,
                        IsSync = false,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now

                    };
                    var result = await _shedService.AddAsync(model);

                    if (result)
                    {
                        return Ok(new { message = "Sub Grade Information Saved" });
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
            catch (Exception ex)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }
        [HttpPut("updateShed/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ShedDto dto)
        {
            try
            {
                var result = _shedService.Get(id);
                if (result != null)
                {
                    result.LocationId = dto.LocationId;
                    result.ShedId = id;
                    result.ShedCode = dto.ShedCode;
                    result.ShedDescription = dto.ShedDescription;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.IsSync = false;
                    var updated = await _shedService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Shed Updated Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Something Went Wrong" });
                    }
                }
                else
                {
                    return NotFound(new { message = "Shed with the given id Not Found" });
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpDelete("deleteShed/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _shedService.DeleteById(id);
                    return Ok(new { message = "Shed Deleted Successfully" });

                }
                else
                {
                    return BadRequest(new { message = "Something went Wrong" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpGet("getShedCode/{id:int}")]
        public async Task<IActionResult> GetShedCode(int id)
        {
            try
            {
                var code = await _shedService.GetShedCode(id);
                code += 1;
                var shedCode = code.ToString().PadLeft(3, '0');
                return Ok(new { shedcode = shedCode });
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
