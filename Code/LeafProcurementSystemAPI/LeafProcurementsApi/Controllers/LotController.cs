using LPS_DataModels.Setup;
using LPS_Dtos.Setup.LotDtos;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class LotController : ControllerBase
    {

        public readonly LotService _lotService;
        public LotController(LotService lotService)
        {
            _lotService = lotService;
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            List<LotDto> lotDto = new List<LotDto>();
            try
            {
                var result = _lotService.GetAll().ToList();
                foreach (var item in result)
                {
                    var dto = new LotDto
                    {
                        LotId = item.LotId,
                        LotSize = item.LotSize,
                        BarcodeLength = item.BarcodeLength,
                        ActiveLotSize = item.ActiveLotSize,
                        Description = item.Description,
                        LocationId = item.LocationId,
                        LotDate = item.LotDate
                    };
                    lotDto.Add(dto);
                }
                return Ok(lotDto);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] LotDto lotDto)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var lot = await _lotService.GetLotByLocation(lotDto.LocationId);
                    if (lot != null)
                    {
                        if (lotDto.LotDate > lot.LotDate)
                        {
                            var model = new Lot
                            {
                                LotSize = lotDto.LotSize,
                                BarcodeLength = lotDto.BarcodeLength,
                                ActiveLotSize = lotDto.ActiveLotSize,
                                LocationId = lotDto.LocationId,
                                Description = lotDto.Description,
                                LotDate = lotDto.LotDate,
                                IsSync = false,
                                IsActive = true,
                                IsDeleted = false,
                                CreatedBy = GetLoggedUserId(),
                                CreatedOn = DateTime.Now
                            };
                            var result = await _lotService.AddAsync(model);

                            if (result)
                            {
                                return Ok(new { message = "Lot Information Saved" });
                            }
                            else
                            {
                                return BadRequest(new { message = "Lot Information Not Saved" });
                            }
                        }else
                        {
                            return StatusCode(403, new { message = "Lot Date Should be Greater Than Previous Lot Date Added at this Location" });
                        }
                    }else
                    {
                        var model = new Lot
                        {
                            LotSize = lotDto.LotSize,
                            BarcodeLength = lotDto.BarcodeLength,
                            ActiveLotSize = lotDto.ActiveLotSize,
                            LocationId = lotDto.LocationId,
                            Description = lotDto.Description,
                            LotDate = lotDto.LotDate,
                            IsSync = false,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now
                        };
                        var result = await _lotService.AddAsync(model);

                        if (result)
                        {
                            return Ok(new { message = "Lot Information Saved" });
                        }
                        else
                        {
                            return BadRequest(new { message = "Lot Information Not Saved" });
                        }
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

        [HttpGet("getlotByLocation/{Id:int}")]
        public async Task<IActionResult> GetLotByLocation(int Id)
        {
            try
            {
                var dto = new LotDto();
                var lot = await _lotService.GetLotByLocation(Id);
                if (lot != null)
                {
                    dto = new LotDto
                    {
                        LotId = lot.LotId,
                        LotSize = lot.LotSize,
                        BarcodeLength = lot.BarcodeLength,
                        ActiveLotSize = lot.ActiveLotSize,
                        Description = lot.Description,
                        LocationId = lot.LocationId,
                        LotDate = lot.LotDate
                    };
                    return Ok(dto);
                }else
                {
                    return Ok(dto = null);
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }            
        }
        [HttpGet("getActiveLotSize/{Id:int}")]
        public async Task<IActionResult> getActiveLotSize(int Id)
        {
            try
            {
                var dto = new LotDto();
                var lot = await _lotService.GetActiveLotSize(Id);
                if (lot != null)
                {
                    dto = new LotDto
                    {
                        LotId = lot.LotId,
                        LotSize = lot.LotSize,
                        BarcodeLength = lot.BarcodeLength,
                        ActiveLotSize = lot.ActiveLotSize,
                        Description = lot.Description,
                        LocationId = lot.LocationId,
                        LotDate = lot.LotDate
                    };
                    return Ok(dto);
                }else
                {
                    return Ok(dto);
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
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
