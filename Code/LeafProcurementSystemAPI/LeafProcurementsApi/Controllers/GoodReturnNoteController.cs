using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_Context;
using LPS_DataModels.WareHouseMgt;
using LPS_Dtos.Procurement.BaleRegistrationBarCodeDtos;
using LPS_Dtos.warehouse;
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
    public class GoodReturnNoteController : ControllerBase
    {
        private readonly LeafDbContext _context;
        private readonly WareHouseService _wareHouseService;

        public GoodReturnNoteController(LeafDbContext context, WareHouseService wareHouseService)
        {
            _context = context;
            _wareHouseService = wareHouseService;
        }

        [HttpGet("getgoodreturnnotebyid/{id:int}")]
        public async Task<IActionResult> GetGoodReturNoteById(int id)
        {
            try
            {
                var data = await _context.GoodReturnNotes
                                .Include(x => x.GoodReturnNoteDetails)
                                .FirstOrDefaultAsync(x => x.GoodReturnNoteId == id);
                if (data != null)
                {
                    var model = new GoodReturnNoteOneDto
                    {
                        GoodReturnNoteId = data.GoodReturnNoteId,
                        GoodReturnNoteCode = data.GoodReturnNoteCode,
                        DispatchLocation  = data.DispatchLocation,
                        ReceiveLocation = data.ReceiveLocation,
                        DispatchDate = data.DispatchDate,
                        DispatchLocationId = data.DispatchLocationId,
                        ReceiveLocationId = data.ReceiveLocationId,
                        Details = data.GoodReturnNoteDetails.Select(x => new GoodReturnNoteDetailDto
                        {
                            Id = x.Id,
                            BarCode = x.BarCode,
                            IsScanned = false
                        }).ToList()
                    };
                    return Ok(model);
                }
                return NotFound(new { message = "Not Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpGet("goodReturnNotesByLocation/{id:int}")]
        public async Task<IActionResult> GetGtnListByLocation(int id)
        {
            try
            {
                var list = await _context.GoodReturnNotes
                           .Where(x => x.ReceiveLocationId == id && x.IsReceived == false && 
                           x.IsActive == true && x.IsDeleted == false)
                           .Select(x => new GoodReturnNoteDto
                           {
                               Id = x.GoodReturnNoteId,
                               GoodReturnNoteCode = x.GoodReturnNoteCode
                           }).ToListAsync();
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpGet("getGoodReturnNoteCode/{id:int}")]
        public async Task<IActionResult> GetGoodReturnNoteCode(int id)
        {
            try
            {
                string grnCode = await GoodReturnNoteCode(id);
                return Ok(new { grncode = grnCode });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("barCodeExist")]
        public async Task<IActionResult> BarCodeExist([FromBody] BarCodeExistDto dto)
        {
            try
            {
                var barcode = await _context.BaleRegistrationBarCodes
                            .FirstOrDefaultAsync(x => x.BaleBarcode == dto.BarCode);
                if (barcode != null)
                {
                    var isBarCodeexist = await _context.GoodReturnNoteDetails.FirstOrDefaultAsync(x => x.BarCode == dto.BarCode);
                    if (isBarCodeexist == null)
                    {
                        var isgrncreated = await _context.GRNDetails.Include(x => x.GRN)
                                           .FirstOrDefaultAsync(x => x.BarCode == dto.BarCode
                                            && x.GRN.FromLocationId == dto.LocationId);
                        if (isgrncreated != null)
                        {
                            var voucherpaid = await _context.BaleRegistrationVoucherDetails
                                           .Include(x => x.BaleRegisterationVoucher)
                                           .FirstOrDefaultAsync(x => x.BaleBarCode == dto.BarCode);
                            if (voucherpaid.BaleRegisterationVoucher.Status == "Paid")
                            {
                                return BadRequest(new { message = "You cannot return the bale because the voucher has been paid" });
                            }
                            return Ok();
                        }
                        return BadRequest(new { message = "This Bar Code Not Received From That Location You have Selected" });
                    }
                    return BadRequest(new { message = "This Bar Code has been Already Returned" });
                }
                return BadRequest(new { message = "Bar Code Not Registered yet!" });

            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] GoodReturnNoteCreateDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var model = new GoodReturnNote
                    {
                        GoodReturnNoteCode = await GoodReturnNoteCode(dto.DispatchLocationId),
                        DispatchLocationId = dto.DispatchLocationId,
                        DispatchLocation = dto.DispatchLocation,
                        ReceiveLocation = dto.ReceiveLocation,
                        ReceiveLocationId = dto.ReceiveLocationId,
                        DispatchDate = dto.DispatchDate,
                        IsSync = false,
                        IsReceived = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now,
                        IsActive = true,
                        IsDeleted = false
                    };
                    await _context.GoodReturnNotes.AddAsync(model);
                    await _context.SaveChangesAsync();
                    List<GoodReturnNoteDetail> list = new List<GoodReturnNoteDetail>();
                    if (model.GoodReturnNoteId > 0)
                    {
                        foreach (var item in dto.BarCodeList)
                        {
                            var c = new GoodReturnNoteDetail
                            {
                                BarCode = item.BarCode,
                                GoodReturnNoteId = model.GoodReturnNoteId,
                                IsSync = false
                            };
                            list.Add(c);
                        }
                        await _context.GoodReturnNoteDetails.AddRangeAsync(list);
                        await _context.SaveChangesAsync();
                        return Ok(new { message = model.GoodReturnNoteCode});
                    }
                    return BadRequest(new { message = "Invalid Record " });
                }
                return StatusCode(403, new { message = "Invalid Record" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }


        private async Task<string> GoodReturnNoteCode(int id)
        {
            try
            {
                string grnCode = "0";
                int code = 0;
                var location = _wareHouseService.Get(id);
                string[] locationsplit = location.WareHouseCode.Split("-");
                var year = GetCurrentFinacialYear();
                var grn = await _context.GoodReturnNotes
                                .OrderByDescending(x => x.GoodReturnNoteId)
                                .FirstOrDefaultAsync(x => x.DispatchLocationId == id);
                if (grn != null)
                {
                    string[] list = grn.GoodReturnNoteCode.Split("-");
                    if (list.Length == 4)
                    {
                        code = Convert.ToInt32(list[3]);
                    }
                    else
                    {
                        code = Convert.ToInt32(list[4]);
                    }
                    code += 1;                   
                    grnCode = "RC" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                    return grnCode;
                }
                code += 1;
                grnCode = "RC" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                return grnCode;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private string GetCurrentFinacialYear()
        {
            if (DateTime.Now.Month >= 7)
            {
                DateTime startDate = new DateTime(DateTime.Today.Year, 7, 1); // 1st July this year
                DateTime endDate = new DateTime(DateTime.Today.Year + 1, 7, 1).AddDays(-1); // Last day in June next year
                return startDate.ToString("yy") + "-" + endDate.ToString("yy");
            }
            else
            {
                DateTime startDate = new DateTime(DateTime.Today.Year - 1, 7, 1); // 1st July this year
                DateTime endDate = new DateTime(DateTime.Today.Year, 7, 1).AddDays(-1); // Last day in June next year
                return startDate.ToString("yy") + "-" + endDate.ToString("yy");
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
