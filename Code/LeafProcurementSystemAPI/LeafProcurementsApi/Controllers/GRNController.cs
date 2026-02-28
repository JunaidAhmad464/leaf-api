using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_Context;
using LPS_DataModels.Procurement;
using LPS_DataModels.WareHouseMgt;
using LPS_Dtos.warehouse;
using LPS_Services.Procurement;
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
    public class GRNController : ControllerBase
    {
        private readonly LeafDbContext _context;
        private readonly GRNService _gRNService;
        private readonly WareHouseService _wareHouseService;
        private readonly BaleRegistrationService _baleRegistrationService;

        public GRNController(LeafDbContext context, GRNService gRNService,
            WareHouseService wareHouseService, BaleRegistrationService baleRegistrationService)
        {
            _context = context;
            _gRNService = gRNService;
            _wareHouseService = wareHouseService;
            _baleRegistrationService = baleRegistrationService;
        }


        [HttpGet("getGRNCode/{id:int}")]
        public async Task<IActionResult> GetGRNCode(int id)
        {
            try
            {
                string grnCode = await GRNCode(id);
                return Ok(new { grncode = grnCode });

            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("getgrnlistbylocation")]
        public async Task<IActionResult> GetGrnListByLocation([FromBody] GRNSearchDto dto)
        {
            try
            {
                var grns = await _gRNService.GetGRNByLocation(dto);
                var list = grns.Select(grn => new GRNListDto
                {
                    GrnId = grn.GRNId,
                    GrnCode = grn.GRNCode,
                    GrnDate = grn.GRNDate,
                    DriverName = grn.GTN.DriverName,
                    DriverCnic = grn.GTN.DriverCnic,
                    FromLocation = grn.FromLocation,
                    ToLocation = grn.CurrentLocation,
                    TruckNumber = grn.GTN.TruckNumber,
                    TotalBales = grn.GRNDetails.Count(),
                    TotalWeight = Convert.ToDecimal(grn.GTN.GTNDetails.Sum(x => x.Weight))
                }).ToList();
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] GRNCreateDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var gtnobject = await _context.GTNs.
                        FirstOrDefaultAsync(x => x.GTNId == dto.GtnId 
                        && x.IsActive == true && x.IsDeleted == false);
                    if (gtnobject.WareHouseId != dto.CurrentLocationId)
                    {
                        return BadRequest(new { message = "GTN not related to this Receiving Location, Please select correct receiving Location" });
                    }
                    var grncreated = await _context.GRNs
                        .Include(x => x.GRNDetails)
                        .FirstOrDefaultAsync(x => x.GTNId == dto.GtnId);
                    if (grncreated == null)
                    {
                        var model = new GRN
                        {
                            GRNCode = await GRNCode(dto.CurrentLocationId),
                            GRNDate = dto.GrnDate,
                            FromLocation = dto.FromLocation,
                            FromLocationId = dto.FromLocationId,
                            CurrentLocation = dto.CurrentLocation,
                            CurrentLocationId = dto.CurrentLocationId,
                            GTNId = dto.GtnId,
                            IsSync = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now,
                            IsActive = true,
                            IsDeleted = false
                        };
                        var id = await _gRNService.AddGRNAsync(model);
                        List<GRNDetail> list = new List<GRNDetail>();
                        List<BaleRegistrationBarCode> barcodeslist = new List<BaleRegistrationBarCode>();
                        if (id > 0)
                        {
                            foreach (var item in dto.ScannedBarCodes)
                            {
                                var c = new GRNDetail
                                {
                                   BarCode = item.BarCode,
                                   GRNId = id,
                                   ReWeightment = item.Reweightment,
                                   IsSync = false
                                };
                                list.Add(c);
                                var bc = await _context.BaleRegistrationBarCodes.FirstOrDefaultAsync(x => x.BaleBarcode == item.BarCode);
                                if (bc != null)
                                {
                                    bc.Status = "InStock";
                                    bc.IsSync = false;
                                    barcodeslist.Add(bc);
                                }
                            }
                            await _context.GRNDetails.AddRangeAsync(list);
                            await _context.SaveChangesAsync();
                            await _baleRegistrationService.UpdateBarCodeAsync(barcodeslist);
                            var gtn = await _context.GTNs
                                        .Include(x => x.GTNDetails)
                                        .FirstOrDefaultAsync(x => x.GTNId == dto.GtnId);
                            if (gtn != null)
                            {
                                int gtndetailscount = gtn.GTNDetails.Count();
                                int grndetailscount = await _context.GRNDetails.Where(x => x.GRNId == id).CountAsync();
                                if (grndetailscount == gtndetailscount)
                                {
                                    gtn.IsGRNCreated = true;
                                    gtn.IsSync = false;
                                    _context.GTNs.Update(gtn);
                                    await _context.SaveChangesAsync();
                                }
                            }
                        
                            foreach (var item in gtn.GTNDetails)
                            {
                                int count1 = await _context.BaleRegistrationBarCodes
                                                .Include(x => x.BaleRegistration)
                                                .CountAsync(x => x.BaleRegistration.RegistrationCode == item.LotCode);
                                int count2 = await _context.GTNDetails.CountAsync(x => x.LotCode == item.LotCode);
                                if ((count1 - count2) == 0)
                                {
                                    var baleregistraiton = await _context.BaleRegistrations
                                                            .FirstOrDefaultAsync(x => x.RegistrationCode == item.LotCode);
                                    if (baleregistraiton.Status != "InStock")
                                    {
                                        baleregistraiton.Status = "InStock";
                                        baleregistraiton.IsSync = false;
                                        _context.BaleRegistrations.Update(baleregistraiton);
                                        await _context.SaveChangesAsync();
                                    }
                                }
                            }

                            return Ok(new { message = model.GRNCode });
                        }
                        return BadRequest(new { message = "Invalid Record " });
                    }else
                    {
                        List<GRNDetail> list = new List<GRNDetail>();
                        List<BaleRegistrationBarCode> barcodeslist = new List<BaleRegistrationBarCode>();
                        foreach (var item in dto.ScannedBarCodes)
                        {
                            var c = new GRNDetail
                            {
                                BarCode = item.BarCode,
                                GRNId = grncreated.GRNId,
                                ReWeightment = item.Reweightment,
                                IsSync = false
                            };
                            list.Add(c);
                            var bc = await _context.BaleRegistrationBarCodes.FirstOrDefaultAsync(x => x.BaleBarcode == item.BarCode);
                            if (bc != null)
                            {
                                bc.Status = "InStock";
                                bc.IsSync = false;
                                barcodeslist.Add(bc);
                            }
                        }
                        await _context.GRNDetails.AddRangeAsync(list);
                        await _context.SaveChangesAsync();
                        await _baleRegistrationService.UpdateBarCodeAsync(barcodeslist);
                        var gtn = await _context.GTNs
                                    .Include(x => x.GTNDetails)
                                    .FirstOrDefaultAsync(x => x.GTNId == dto.GtnId);
                        if (gtn != null)
                        {
                            int gtndetailscount = gtn.GTNDetails.Count();
                            int grndetailscount = await _context.GRNDetails.Where(x => x.GRNId == grncreated.GRNId).CountAsync();
                            if (grndetailscount == gtndetailscount)
                            {
                                gtn.IsGRNCreated = true;
                                gtn.IsSync = false;
                                _context.GTNs.Update(gtn);
                                await _context.SaveChangesAsync();
                            }
                        }

                        foreach (var item in gtn.GTNDetails)
                        {
                            int count1 = await _context.BaleRegistrationBarCodes
                                            .Include(x => x.BaleRegistration)
                                            .CountAsync(x => x.BaleRegistration.RegistrationCode == item.LotCode);
                            int count2 = await _context.GTNDetails.CountAsync(x => x.LotCode == item.LotCode);
                            if ((count1 - count2) == 0)
                            {
                                var baleregistraiton = await _context.BaleRegistrations
                                                        .FirstOrDefaultAsync(x => x.RegistrationCode == item.LotCode);
                                if (baleregistraiton.Status != "InStock")
                                {
                                    baleregistraiton.Status = "InStock";
                                    baleregistraiton.IsSync = false;
                                    _context.BaleRegistrations.Update(baleregistraiton);
                                    await _context.SaveChangesAsync();
                                }
                            }
                        }

                        return Ok(new { message = "GTN Bales Received and GRN Updated Successfully" });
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

        private async Task<string> GRNCode(int id)
        {
            try
            {
                string grnCode = "0";
                int code = 0;
                var location = _wareHouseService.Get(id);
                //var year = DateTime.Now.ToString("yy");
                var year = GetCurrentFinacialYear();
                var grn = await _context.GRNs
                                .OrderByDescending(x => x.GRNId)
                                .FirstOrDefaultAsync(x => x.CurrentLocationId == id);
                if (grn != null)
                {
                    string[] list = grn.GRNCode.Split("-");
                    string cropYear = "";
                    if (list.Length == 4)
                    {
                        code = Convert.ToInt32(list[3]);
                        cropYear = list[1] + "-" + "22";
                    }
                    else
                    {
                        code = Convert.ToInt32(list[4]);
                        cropYear = list[1] + "-" + list[2];
                    }
                    if (cropYear.ToLower().Trim() == year.ToLower().Trim())
                    {
                        code += 1;
                        string[] locationsplit = location.WareHouseCode.Split("-");
                        grnCode = "GRN" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                        return grnCode;
                    }
                    else
                    {
                        code = 1;
                        string[] locationsplit = location.WareHouseCode.Split("-");
                        grnCode = "GRN" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                        return grnCode;
                    }
                }
                else
                {
                    code += 1;
                    string[] locationsplit = location.WareHouseCode.Split("-");
                    grnCode = "GRN" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                    return grnCode;
                }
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
