
using LPS_Context;
using LPS_DataModels.Setup;
using LPS_Dtos.Setup.QuotaDtos;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    public class QuotaController : ControllerBase
    {
        private readonly QuotaService _quotaService;
        private readonly LeafDbContext _context;

        public QuotaController(QuotaService quotaService, LeafDbContext context)
        {
            _quotaService = quotaService;
            _context = context;

        }

        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            try
            {

                var quota = _quotaService.Get(Id);
                if (quota != null)
                {
                    var dto = new QuotaDto
                    {
                        QuotaId = quota.QuotaId,
                        LocationId = quota.LocationId,
                        BaleMinimum = quota.BaleMinimum,
                        BaleMaximum = quota.BaleMaximum,
                    };
                    return Ok(quota);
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
            List<QuotaDto> quotadto = new List<QuotaDto>();
            try
            {
                var result = _quotaService.GetAll().ToList();
                foreach (var item in result)
                {
                    QuotaDto dto = new QuotaDto
                    {

                        QuotaId = item.QuotaId,
                        LocationId = item.LocationId,
                        BaleMinimum = item.BaleMinimum,
                        BaleMaximum = item.BaleMaximum,
                        LocationName = item.Location.Name

                    };
                    quotadto.Add(dto);
                }
                return Ok(quotadto);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] QuotaDto quotaDto)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var location = await _context.Quotas.
                        FirstOrDefaultAsync(x => x.LocationId == quotaDto.LocationId 
                        && x.IsActive == true && x.IsDeleted == false);
                    if (location == null)
                    {
                        var model = new Quota
                        {
                            LocationId = quotaDto.LocationId,
                            BaleMinimum = quotaDto.BaleMinimum,
                            BaleMaximum = quotaDto.BaleMaximum,
                            IsSync = false,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now
                        };
                        var result = await _quotaService.AddAsync(model);

                        if (result)
                        {
                            return Ok(new { message = "Quota Information Saved" });
                        }
                        else
                        {
                            return BadRequest(new { message = "Invalid Record" });
                        }
                    }else
                    {
                        return BadRequest(new { message = "Quota is already define against this location" });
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

        [HttpPut("updateQuota/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] QuotaDto quotaDto)
        {
            try
            {
                var result = _quotaService.Get(id);
                if (result == null)
                {
                    return NotFound(new { message = "Quota with the given id Not Found" });
                }
                else
                {
                    result.QuotaId = id;
                    result.LocationId = quotaDto.LocationId;
                    result.BaleMinimum = quotaDto.BaleMinimum;
                    result.BaleMaximum = quotaDto.BaleMaximum;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.IsSync = false;
                    var updated = await _quotaService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Quota Updated Successfully" });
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

        [HttpDelete("deleteQuota/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _quotaService.DeleteById(id);

                    return Ok(new { message = "Quota Deleted Successfully" });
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
