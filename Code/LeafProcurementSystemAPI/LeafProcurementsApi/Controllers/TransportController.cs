using LPS_DataModels.Administration;
using LPS_Dtos.Administration;
using LPS_Services.Administration;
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
    public class TransportController : ControllerBase
    {
        #region Properties
        private TransportService _transportService;
        #endregion

        #region Contructor
        public TransportController(TransportService transportService)
        {
            _transportService = transportService;
        }
        #endregion

        #region Get

        [HttpGet("getbyid/{id:int}")]
        public IActionResult GetbyID(int id)
        {
            try
            {
                Transport transport;
                transport = _transportService.Get(id);
                if (transport != null)
                {
                    var transportDto = new TransportDto
                    {
                        Id = transport.Id,
                        TransportMode = transport.TransportMode
                    };
                    return Ok(transportDto);
                }
                else
                {
                    return NotFound(new { message = "No Transport Record Found" });
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Wrong with Server" });
            }
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            try
            {
                List<TransportDto> transportDtos = new List<TransportDto>();
                var result = _transportService.GetAll().ToList();

                foreach (var item in result)
                {
                    TransportDto transportDto = new TransportDto
                    {
                        Id = item.Id,
                        TransportMode = item.TransportMode
                    };
                    transportDtos.Add(transportDto);
                }
                return Ok(transportDtos);
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });

            }
        }

        #endregion

        #region Post
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] TransportDto transportDto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var model = new Transport
                    {
                        Id = transportDto.Id,
                        TransportMode = transportDto.TransportMode,
                        IsSync = false,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetLoggedUserId(),
                    };
                    var result = await _transportService.AddAsync(model);
                    if (result)
                    {
                        return Ok(new { message = "Transport Record Inserted" });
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

                return BadRequest("Something Went Wrong");
            }
        }
        #endregion

        #region Put
        [HttpPut("updatetransport/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TransportDto transportDto)
        {

            try
            {
                if (ModelState.IsValid)
                {

                    var result = _transportService.Get(id);
                    if (result != null)
                    {
                        result.Id = id;
                        result.TransportMode = transportDto.TransportMode;
                        result.UpdatedBy = GetLoggedUserId();
                        result.UpdatedOn = DateTime.Now;
                        result.IsSync = false;
                        var update = await _transportService.UpdateAsync(result);
                        if (update)
                        {
                            return Ok(new { message = "Transport Updated Successfully" });
                        }
                        else
                        {
                            return BadRequest(new { message = "Something Went Wrong" });
                        }
                    }
                    else
                    {
                        return NotFound(new { message = "No Record Found" });
                    }

                }
                else
                {
                    return BadRequest(new { message = "Something Went Wrong" });
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        #endregion

        #region Delete
        [HttpDelete("deletetransport/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _transportService.DeleteById(id);
                    return Ok(new { message = "Transport Deleted Successfully" });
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

        #endregion

        public int GetLoggedUserId()
        {
            if (!User.Identity.IsAuthenticated)
                throw new AuthenticationException();

            string userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;

            return int.Parse(userId);
        }


    }
}
