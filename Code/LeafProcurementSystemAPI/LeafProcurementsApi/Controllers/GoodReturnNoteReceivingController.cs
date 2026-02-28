using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_Context;
using LPS_DataModels.Procurement;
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
    public class GoodReturnNoteReceivingController : ControllerBase
    {
        private readonly LeafDbContext _context;
        private readonly LocationService _locationService;
        public GoodReturnNoteReceivingController(LeafDbContext context, LocationService locationService)
        {
            _context = context;
            _locationService = locationService;
        }

        [HttpGet("getGoodReturnNoteReceivingCode/{id:int}")]
        public async Task<IActionResult> GetGoodReturnNoteReceivingCode(int id)
        {
            try
            {
                string grnCode = await GoodReturnNoteReceivingCode(id);
                return Ok(new { grncode = grnCode });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] GoodReturnNoteReceivingCreateDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var model = new GoodReturnNoteReceiving
                    {
                        GoodReturnNoteReceivingCode = await GoodReturnNoteReceivingCode(dto.ReceiveLocationId),
                        DispatchLocationFromId = dto.DispatchLocationId,
                        DispatchLocationFrom = dto.DispatchLocation,
                        ReceiveLocationIn = dto.ReceiveLocation,
                        ReceiveLocationInId = dto.ReceiveLocationId,
                        ReceivingDate = dto.ReceiveDate,
                        GoodReturnNoteId = dto.GoodReturnNoteId,
                        IsSync = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now,
                        IsActive = true,
                        IsDeleted = false
                    };
                    await _context.GoodReturnNoteReceivings.AddAsync(model);
                    await _context.SaveChangesAsync();
                    List<GoodReturnNoteReceivingDetail> list = new List<GoodReturnNoteReceivingDetail>();
                    if (model.GoodReturnNoteReceivingId > 0)
                    {
                        foreach (var item in dto.BarCodeList)
                        {
                            var c = new GoodReturnNoteReceivingDetail
                            {
                                BarCode = item.BarCode,
                                GoodReturnNoteReceivingId = model.GoodReturnNoteReceivingId,
                                IsSync = false,
                            };
                            list.Add(c);
                        }
                        await _context.GoodReturnNoteReceivingDetails.AddRangeAsync(list);
                        await _context.SaveChangesAsync();
                        var goodreturnnote = await _context.GoodReturnNotes
                                            .FirstOrDefaultAsync(x => x.GoodReturnNoteId == model.GoodReturnNoteId);
                        goodreturnnote.IsReceived = true;
                        goodreturnnote.IsSync = false;
                        _context.GoodReturnNotes.Update(goodreturnnote);
                        List<BaleRegistrationBarCode> barcodes = new List<BaleRegistrationBarCode>();
                        List<BaleRegistrationVoucherDetail> vouchers = new List<BaleRegistrationVoucherDetail>();
                        foreach (var item in dto.BarCodeList)
                        {
                            var barcode = await _context.BaleRegistrationBarCodes
                                    .FirstOrDefaultAsync(x => x.BaleBarcode == item.BarCode);
                            var voucher = await _context.BaleRegistrationVoucherDetails
                                    .FirstOrDefaultAsync(x => x.BaleBarCode == item.BarCode);
                            if (barcode != null)
                            {
                                barcode.Status = "Returned";
                                barcode.IsSync = false;
                                barcodes.Add(barcode);
                            } 
                            if (voucher != null)
                            {
                                var mainvoucher = await _context.BaleRegisterationVouchers.FindAsync(voucher.BaleRegistrationVoucherId);
                                if (mainvoucher != null)
                                {
                                    mainvoucher.TotalAmount = mainvoucher.TotalAmount - voucher.Amount;
                                    mainvoucher.IsSync = false;
                                    _context.BaleRegisterationVouchers.Update(mainvoucher);
                                    voucher.Amount = 0;
                                    vouchers.Add(voucher);
                                }
                            }

                        }
                        _context.BaleRegistrationBarCodes.UpdateRange(barcodes);
                        _context.BaleRegistrationVoucherDetails.UpdateRange(vouchers);
                        await _context.SaveChangesAsync();
                        foreach (var item in dto.BarCodeList)
                        {
                            var barcode = await _context.BaleRegistrationBarCodes
                                    .FirstOrDefaultAsync(x => x.BaleBarcode == item.BarCode);
                            if (barcode != null)
                            {
                                var baleregistered = await _context.BaleRegistrations
                                                       .Include(x => x.BaleRegistrationBarCodes)
                                                       .FirstOrDefaultAsync(x => x.BaleRegistrationId == barcode.BaleRegistrationId);
                                if (baleregistered != null)
                                {
                                    var returned = baleregistered.BaleRegistrationBarCodes.Count();
                                    var count = baleregistered.BaleRegistrationBarCodes.Where(x => x.Status == "Returned").Count();
                                    if (returned == count)
                                    {
                                        baleregistered.Status = "Returned";
                                        baleregistered.IsSync = false;
                                        _context.BaleRegistrations.Update(baleregistered);
                                        await _context.SaveChangesAsync();
                                    }
                                }
                            }
                        }
                        return Ok(new { message = model.GoodReturnNoteReceivingCode });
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


        private async Task<string> GoodReturnNoteReceivingCode(int id)
        {
            try
            {
                string grnCode = "0";
                int code = 0;
                var location = _locationService.Get(id);
                string[] locationsplit = location.LocationCode.Split("-");
                var year = GetCurrentFinacialYear();
                var grn = await _context.GoodReturnNoteReceivings
                                .OrderByDescending(x => x.GoodReturnNoteReceivingId)
                                .FirstOrDefaultAsync(x => x.ReceiveLocationInId == id);
                if (grn != null)
                {
                    string[] list = grn.GoodReturnNoteReceivingCode.Split("-");
                    if (list.Length == 4)
                    {
                        code = Convert.ToInt32(list[3]);
                    }
                    else
                    {
                        code = Convert.ToInt32(list[4]);
                    }
                    code += 1;
                    grnCode = "RCR" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                    return grnCode;
                }
                code += 1;
                grnCode = "RCR" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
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
