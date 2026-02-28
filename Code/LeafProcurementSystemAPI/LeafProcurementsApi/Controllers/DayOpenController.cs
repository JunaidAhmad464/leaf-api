using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_Context;
using LPS_DataModels.Administration;
using LPS_DataModels.Procurement;
using LPS_DataModels.WareHouseMgt;
using LPS_Dtos.Administration;
using LPS_Dtos.Procurement.BaleRegistrationBarCodeDtos;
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
    public class DayOpenController : ControllerBase
    {
        private readonly LeafDbContext _context;

        public DayOpenController(LeafDbContext context)
        {
            _context = context;
        }

        [HttpGet("getall/{id:int}")]
        public IActionResult GetAll(int id)
        {
            try
            {
                var result = _context.DayOpen
                    .Include(x => x.LocationHub)
                    .Include(x => x.PaymentMode)
                    .Where(x => x.LocationHubId == id)
                    .OrderByDescending(x => x.Id)
                    .Select(x => new DayOpenDto
                    {
                        Id = x.Id,
                        CurrentDate = x.CurrentDate,
                        DueDate = x.DueDate,
                        IsOpen = x.IsOpen,
                        OpenBy = x.OpenBy,
                        CloseBy = x.CloseBy,
                        LocationHubId = x.LocationHubId,
                        PaymentModeId = x.PaymentModeId,
                        LocationHubName = x.LocationHub.Label,
                        PaymentMode = x.PaymentMode.Mode

                    })
                    .ToList();
               
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] DayOpenDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (dto.LocationType == "Procurement Center")
                    {
                        var alreadyOpen = await _context.DayOpen
                                          .Where(x => x.LocationHubId == dto.LocationHubId 
                                          && x.IsOpen == true)
                                          .FirstOrDefaultAsync();
                        if (alreadyOpen == null)
                        {
                            var isDayExist = await _context.DayOpen
                                          .Where(x => x.LocationHubId == dto.LocationHubId && x.CurrentDate == dto.CurrentDate)
                                          .FirstOrDefaultAsync();
                            if (isDayExist == null)
                            {
                                var model = new DayOpen
                                {
                                    CurrentDate = dto.CurrentDate,
                                    DueDate = dto.DueDate,
                                    IsOpen = true,
                                    OpenBy = GetLoggedUserId(),
                                    CloseBy = 0,
                                    LocationHubId = dto.LocationHubId,
                                    PaymentModeId = dto.PaymentModeId,
                                    IsSync = false,
                                    BankId = dto.BankId,
                                    BranchId = dto.BranchId,
                                    AccountId = dto.AccountId
                                };
                                var result = await _context.DayOpen.AddAsync(model);
                                await _context.SaveChangesAsync();
                                if (result != null)
                                {
                                    return Ok(new { message = "Day Opened Successfully" });
                                }
                                return BadRequest(new { message = "Invalid Record" });
                            }
                            return BadRequest(new { message = "You cannot Open Day at this Buiseness Day" });
                        }
                        return BadRequest(new { message = "Day is Already Open at this Location, Please Close First" });
                    }
                    return BadRequest(new { message = "You Cannot Open a Day at Your Location" });
                }
                return StatusCode(403, new { message = "Invalid Record" });
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpGet("getpaymentmodes")]
        public IActionResult GetPaymentModes()
        {
            try
            {
                var result = _context.PaymentMode.ToList();
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("closeday/{id:int}")]
        public async Task<IActionResult> CloseDay(int id)
        {
            try
            {
                var found = await _context.DayOpen.FirstOrDefaultAsync(x => x.Id == id);
                if (found != null)
                {
                    List<GTNDetail> list = new List<GTNDetail>();
                    List<BarCodeRegisteredListDto> notdispatched = new List<BarCodeRegisteredListDto>();
                    var baleregisteredlist = await _context.BaleRegistrationBarCodes
                        .Include(x => x.BaleRegistration)
                        .Where(x => x.BaleRegistration.DayOpenId == found.Id && x.ReClassifiedGrade != "RBG" 
                            && x.ReClassifiedGrade != "RBC"
                        ).ToListAsync();
                    foreach (var item in baleregisteredlist)
                    {
                        var match = await _context.GTNDetails.FirstOrDefaultAsync(x => x.BaleBarCode == item.BaleBarcode);
                        if (match != null)
                        {
                            list.Add(match);
                        }
                        else
                        {
                            var barcode = new BarCodeRegisteredListDto
                            {
                                BarCode = item.BaleBarcode,
                                Grade = item.Grade,
                                GradeRate = item.GradeRate,
                                Weight = item.Weight
                            };
                            notdispatched.Add(barcode);
                        }
                    }
                    if(list.Count() == baleregisteredlist.Count())
                    {
                        found.IsOpen = false;
                        found.IsSync = false;
                        found.CloseBy = GetLoggedUserId();
                        _context.DayOpen.Update(found);
                        await _context.SaveChangesAsync();
                        return Ok(new { message = "Closed" });
                    }
                    return Ok(notdispatched);
                }
                return NotFound(new { message = "Buiseness Day Not Found" });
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
