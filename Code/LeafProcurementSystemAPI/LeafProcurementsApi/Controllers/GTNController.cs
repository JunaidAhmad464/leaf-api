using LPS_Context;
using LPS_Dtos.Procurement.BalePurchaseDtos;
using LPS_Dtos.warehouse;
using LPS_Services.Procurement;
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
using LPS_DataModels.WareHouseMgt;
using LPS_DataModels.Procurement;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class GTNController : ControllerBase
    {
        private readonly LeafDbContext _context;
        private readonly BaleRegistrationService _baleRegistrationService;
        private readonly GTNService _gTNService;
        private readonly LocationService _locationService;

        public GTNController(LeafDbContext context, BaleRegistrationService baleRegistrationService,
            GTNService gTNService, LocationService locationService)
        {
            _context = context;
            _baleRegistrationService = baleRegistrationService;
            _gTNService = gTNService;
            _locationService = locationService;
        }

        [HttpGet("getgtnbyid/{id:int}")]
        public async Task<IActionResult> GetGtnById(int id)
        {
            try
            {
                List<GTNDetailByIdDto> gtnlist = new List<GTNDetailByIdDto>();
                var gtn = _gTNService.Get(id);
                if (gtn != null)
                {
                    var grndetails = await _context.GRNDetails.Include(x => x.GRN)
                                     .Where(x => x.GRN.GTNId == id).ToListAsync();
                    foreach (var item in gtn.GTNDetails)
                    {
                        var found = grndetails.Where(x => x.BarCode == item.BaleBarCode).FirstOrDefault();
                        if (found == null)
                        {
                            var detail = new GTNDetailByIdDto
                            {
                                Id = item.Id,
                                BarCode = item.BaleBarCode,
                                LotCode = item.LotCode,
                                Grade = item.Grade,
                                ReclassifiedGrade = item.ReClassifiedGrade,
                                Weight = item.Weight,
                                IsScanned = false
                            };
                            gtnlist.Add(detail);
                        }
                    }
                    var model = new GTNDto
                    {
                        GTNId = gtn.GTNId,
                        GTNCode = gtn.GTNCode,
                        GTNDate = gtn.GTNDate,
                        DriverName = gtn.DriverName == null ? gtn.Driver.Name : gtn.DriverName,
                        DriverCnic = gtn.DriverCnic == null ? gtn.Driver.CNIC : gtn.DriverCnic,
                        DispatchFrom = gtn.DispatchFrom,
                        ReceiveIn  = gtn.ReceiveIn,
                        DriverMobile = gtn.DriverMobile == null ? gtn.Driver.Mobile : gtn.DriverMobile,
                        VehicleType = gtn.VehicleType == null ? gtn.Driver.VehicleType : gtn.VehicleType,
                        FreightTobePaid = gtn.FreightTobePaid == null ? gtn.Driver.FreightTobePaid : gtn.FreightTobePaid,
                        TruckNumber = gtn.TruckNumber == null ? gtn.Driver.TruckNumber : gtn.TruckNumber,
                        LocationId = gtn.LocationId,
                        WareHouseId = gtn.WareHouseId,
                        Transport = gtn.Transport.TransportMode,
                        GTNDetails  = gtnlist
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
        [HttpPost("getgtnlistbylocation")]
        public async Task<IActionResult> GetGtnListByLocation([FromBody] GTNSearchDto dto)
        {
            try
            {
                var gtns = await _gTNService.GTNByLocation(dto);
                var list = gtns.Select(gtn => new GTNListByLocationDto
                {
                    GtnId = gtn.GTNId,
                    GtnCode = gtn.GTNCode,
                    GtnDate = gtn.GTNDate,
                    DriverName = gtn.DriverName == null ? gtn.Driver.Name : gtn.DriverName,
                    DriverCnic = gtn.DriverCnic == null ? gtn.Driver.CNIC : gtn.DriverCnic,
                    DispatchFrom = gtn.DispatchFrom,
                    ReceiveIn = gtn.ReceiveIn,
                    DriverMobile = gtn.DriverMobile == null ? gtn.Driver.Mobile : gtn.DriverMobile,
                    VehicleType = gtn.VehicleType == null ? gtn.Driver.VehicleType : gtn.VehicleType,
                    FreightTobePaid = gtn.FreightTobePaid == null ? gtn.Driver.FreightTobePaid : gtn.FreightTobePaid,
                    TruckNumber = gtn.TruckNumber == null ? gtn.Driver.TruckNumber : gtn.TruckNumber,
                    LocationId = gtn.LocationId,
                    WareHouseId = gtn.WareHouseId,
                    Transport = gtn.Transport.TransportMode,
                    CarrierContractor = gtn.CarrierContractor == null ? gtn.Driver.CarrierContractor : gtn.CarrierContractor,
                    TransportId = gtn.TransportId,
                    TotalBalesCount = gtn.GTNDetails.Count()
                }).ToList();
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        } 
        [HttpGet("getgtnauditbyid/{id:int}")]
        public IActionResult GetGtnAuditById(int id)
        {
            try
            {
                var gtn = _gTNService.GetAuditById(id);
                if (gtn != null)
                {
                    var gtns = gtn.GTNDetails.Select(x => new GTNDetailByIdDto
                    {
                        Id = x.Id,
                        BarCode = x.BaleBarCode,
                        LotCode = x.LotCode,
                        Grade = x.Grade,
                        ReclassifiedGrade = x.ReClassifiedGrade,
                        Weight = x.Weight,
                        IsScanned = false
                    }).ToList();
                    var model = new GTNDto
                    {
                        GTNId = gtn.GTNId,
                        GTNCode = gtn.GTNCode,
                        GTNDate = gtn.GTNDate,
                        DriverName = gtn.DriverName == null ? gtn.Driver.Name : gtn.DriverName,
                        DriverCnic = gtn.DriverCnic == null ? gtn.Driver.CNIC : gtn.DriverCnic,
                        DispatchFrom = gtn.DispatchFrom,
                        ReceiveIn  = gtn.ReceiveIn,
                        DriverMobile = gtn.DriverMobile == null ? gtn.Driver.Mobile : gtn.DriverMobile,
                        VehicleType = gtn.VehicleType == null ? gtn.Driver.VehicleType : gtn.VehicleType,
                        FreightTobePaid = gtn.FreightTobePaid == null ? gtn.Driver.FreightTobePaid : gtn.FreightTobePaid,
                        TruckNumber = gtn.TruckNumber == null ? gtn.Driver.TruckNumber : gtn.TruckNumber,
                        LocationId = gtn.LocationId,
                        WareHouseId = gtn.WareHouseId,
                        Transport = gtn.Transport.TransportMode,
                        GTNDetails  = gtns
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
        [HttpGet("getgtnsbylocation/{id:int}")]
        public async Task<IActionResult> GetGtnsByLocation(int id)
        {
            try
            {
                var gtns = await _context.GTNs
                    .Where(x => x.WareHouseId == id && x.IsGRNCreated == false 
                    && x.IsActive == true && x.IsDeleted == false)
                    .Select(x => new GTNByLocationDto
                    {
                        GtnId = x.GTNId,
                        GtnCode = x.GTNCode
                    }).ToListAsync();
                return Ok(gtns);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getgtnsforaudit/{id:int}")]
        public async Task<IActionResult> GetGtnsForAudit(int id)
        {
            try
            {
                var gtns = await _context.GTNs
                    .Where(x => x.WareHouseId == id && x.IsAudited == false 
                    && x.IsActive == true && x.IsDeleted == false)
                    .Select(x => new GTNByLocationDto
                    {
                        GtnId = x.GTNId,
                        GtnCode = x.GTNCode
                    }).ToListAsync();
                return Ok(gtns);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getgtns")]
        public async Task<IActionResult> GetGtns()
        {
            try
            {
                var gtns = await _context.GTNs.Where(x => x.IsGRNCreated == false)
                    .Select(x => new GTNByLocationDto
                    {
                        GtnId = x.GTNId,
                        GtnCode = x.GTNCode
                    }).ToListAsync();
                return Ok(gtns);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] GTNCreateDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var wh = await _context.WareHouses.FirstOrDefaultAsync(x => x.WareHouseId == dto.Receivinglocation);
                    var dayOpen = await _context.DayOpen.FirstOrDefaultAsync(x => x.LocationHubId == dto.LocationHubId && x.IsOpen == true);
                    var model = new GTN
                    {
                        GTNCode = await GTNCode(dto.LocationId, dto.LocationHubId),
                        DriverId = dto.DriverId,
                        DriverName = dto.Drivername,
                        DriverCnic = dto.Drivercnic,
                        DriverMobile = dto.Drivermobile,
                        VehicleType = dto.VehicleType,
                        CarrierContractor = dto.Carrier,
                        FreightTobePaid = dto.Freight,
                        TruckNumber = dto.Trucknumber,
                        GTNDate = dto.Gtndate,
                        DispatchFrom = dto.DispatchLocation,
                        ReceiveIn = wh.Name,
                        ReceiverMobile = dto.Receivermobile,
                        LocationId = dto.LocationId,
                        WareHouseId = dto.Receivinglocation,
                        TransportId = dto.TransportMode,
                        DispatchTime = DateTime.Now,
                        ReceivingTime = dto.ReceivingTime,
                        TSANumber = dto.TsaNumber,
                        ReverseConfirmationMobile = dto.ReverseConfirmationMobile,
                        IsSync = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now,
                        IsActive = true,
                        IsDeleted = false,
                        BusinessDay = dayOpen.CurrentDate 
                    };
                    var id = await _gTNService.AddGTNAsync(model);
                    List<GTNDetail> list = new List<GTNDetail>();
                    List<BaleRegistrationBarCode> barcodeslist = new List<BaleRegistrationBarCode>();
                    if (id > 0)
                    {
                        foreach (var item in dto.ScannedBarCodes)
                        {
                            var c = new GTNDetail
                            {
                                BaleBarCode = item.BarCode,
                                LotCode = item.LotCode,
                                Grade = item.Grade,
                                ReClassifiedGrade = item.ReclassifiedGrade,
                                Weight = item.weight,
                                GTNId = id,
                                IsSync = false
                            };
                            list.Add(c);
                            var bc = await _context.BaleRegistrationBarCodes.FirstOrDefaultAsync(x => x.BaleBarcode == item.BarCode);
                            if (bc != null)
                            {
                                bc.Status = "Shipped";
                                bc.IsSync = false;
                                barcodeslist.Add(bc);
                            }
                        }
                        await _context.GTNDetails.AddRangeAsync(list);
                        await _context.SaveChangesAsync();
                        await _baleRegistrationService.UpdateBarCodeAsync(barcodeslist);
                        foreach (var item in dto.ScannedBarCodes)
                        {
                            int count1 = await _context.BaleRegistrationBarCodes.CountAsync(x => x.BaleRegistrationId == item.BaleRegistarionId);
                            int count2 = await _context.GTNDetails.CountAsync(x => x.LotCode == item.LotCode);
                            if ((count1 - count2) == 0)
                            {
                                var baleregistraiton = await _context.BaleRegistrations.FirstOrDefaultAsync(x => x.BaleRegistrationId == item.BaleRegistarionId);
                                if (baleregistraiton.Status != "Shipped")
                                {
                                    baleregistraiton.Status = "Shipped";
                                    baleregistraiton.IsSync = false;
                                    _context.BaleRegistrations.Update(baleregistraiton);
                                    await _context.SaveChangesAsync();
                                }
                            }
                        }
                        return Ok(new { message =  model.GTNCode });
                    }
                   return BadRequest(new { message = "Invalid Record " });
                }
               return StatusCode(403, new { message = "Invalid Record" });
            }
            catch (Exception e)
            {

                return BadRequest(new { message = e.Message });
            }
        }

        [HttpPut("updategtn/{id:int}")]
        public async Task<IActionResult> UpdateGTN(int id, [FromBody] UpdateGTNDto dto)
        {
            try
            {
                var result = _gTNService.GetById(id);
                if (result == null)
                {
                    return NotFound(new { message = "GTN with the given id Not Found" });
                }
                result.GTNId = id;
                result.DriverId = dto.DriverId;
                result.UpdatedBy = GetLoggedUserId();
                result.UpdatedOn = DateTime.Now;
                result.IsSync = false;
                var updated = await _gTNService.UpdateAsync(result);
                if (updated)
                {
                    return Ok(new { message = "GTN Updated Successfully" });
                }
                 return BadRequest(new { message = "Something Went Wrong" });
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        } 
        [HttpPut("updateroutegtn/{id:int}")]
        public async Task<IActionResult> UpdateRouteGTN(int id, [FromBody] UpdateRouteGTNDto dto)
        {
            try
            {
                var wh = await _context.WareHouses.FirstOrDefaultAsync(x => x.WareHouseId == dto.ReceiveLocationId);
                var result = _gTNService.GetById(id);
                if (result == null)
                {
                    return NotFound(new { message = "GTN with the given id Not Found" });
                }
                if (result.IsGRNCreated != true)
                {
                    result.GTNId = id;
                    result.WareHouseId = dto.ReceiveLocationId;
                    result.IsSync = false;
                    result.ReceiveIn = wh != null ? wh.Name : "";
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    var updated = await _gTNService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "GTN Re-Route Successfully" });
                    }
                    return BadRequest(new { message = "Something Went Wrong" });
                }
                return BadRequest(new { message = "GRN has been Created against this GTN, So you cannot Re-Route" });
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("getbybarcode")]
        public async Task<IActionResult> GetByBarCode(SearchBarCodeDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var alreadyexist = await _context.GTNDetails.FirstOrDefaultAsync(x => x.BaleBarCode == dto.BarCode);
                    if (alreadyexist == null)
                    {
                        var bale = await _baleRegistrationService.GetByBarCodeForGTN(dto.BarCode, dto.LocationId, dto.DayOpenId);
                        if (bale != null)
                        {
                            if (bale.ReClassifiedGrade != "RBG" && bale.ReClassifiedGrade != "RBC")
                            {
                                if (bale.BaleRegistration.Status != "Completed")
                                {
                                    return BadRequest(new { message = "You Cannot Make GTN Of This Bale Because This Bale Is In '" + bale.BaleRegistration.Status + "' status " });
                                }
                                var model = new GetBaleForGTNDto
                                {
                                    BaleRegistrationId = bale.BaleRegistrationId,
                                    BaleBarCodeId = bale.BaleBarCodeId,
                                    BaleBarCode = bale.BaleBarcode,
                                    LotCode = bale.BaleRegistration.RegistrationCode,
                                    Grade = bale.Grade,
                                    ReclassifiedGrade = bale.ReClassifiedGrade,
                                    Weight = bale.Weight
                                };
                                return Ok(model);
                            }
                            return BadRequest(new { message = "Bale with the given BarCode  " + dto.BarCode + " has been Rejected By Grower Or Company" });
                        }                       
                       return NotFound(new { message = "Bale with the given BarCode  " + dto.BarCode + " not found" });
                    }
                    return BadRequest(new { message = "Bale with the given BarCode  " + dto.BarCode + " Already Scanned" });
                }
                return BadRequest(new { message = "Invalid Record" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpGet("getGTNCode/{id:int}/{hubId:int}")]
        public async Task<IActionResult> GetGTNCode(int id, int hubId)
        {
            try
            {
                string gtnCode = await GTNCode(id, hubId);
                return Ok(new { gtncode = gtnCode });

            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        private async Task<string> GTNCode(int id, int hubId)
        {
            try
            {
                string voucherCode = "0";
                int code = 0;
                var location = _locationService.Get(id);
                string[] locationsplit = location.LocationCode.Split("-");
                //var year = DateTime.Now.ToString("yy");
                var year = GetCurrentFinacialYear(hubId);
                var gtn = await _context.GTNs
                                .OrderByDescending(x => x.GTNId)
                                .FirstOrDefaultAsync(x => x.LocationId == location.LocationId);
                string cropYear = "";
                if (gtn != null)
                {
                    string[] list = gtn.GTNCode.Split("-");
                    if (list.Length == 4)
                    {
                        code = Convert.ToInt32(list[3]);
                        cropYear = list[1] + "-" + "22";
                    }
                    else
                    {
                        cropYear = list[1] + "-" + list[2];
                        code = Convert.ToInt32(list[4]);
                    }
                    if (cropYear.ToLower().Trim() == year.ToLower().Trim())
                    {
                        code += 1;
                        voucherCode = "GTN" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                        return voucherCode;
                    }
                    else
                    {
                        code = 1;
                        voucherCode = "GTN" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                        return voucherCode;
                    }
                }
                else
                {
                    code += 1;
                    voucherCode = "GTN" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                    return voucherCode;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public int GetLoggedUserId()
        {
            if (!User.Identity.IsAuthenticated)
                throw new AuthenticationException();

            string userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;

            return int.Parse(userId);
        }

        private string GetCurrentFinacialYear(int hubId)
        {
            var dayOpen = _context.DayOpen.Where(x => x.LocationHubId == hubId && x.IsOpen == true).FirstOrDefault();
            DateTime buissnessDay = dayOpen != null ? dayOpen.CurrentDate : DateTime.Now;
            if (buissnessDay.Month >= 7)
            {
                DateTime startDate = new DateTime(buissnessDay.Year, 7, 1); // 1st July this year
                DateTime endDate = new DateTime(buissnessDay.Year + 1, 7, 1).AddDays(-1); // Last day in June next year
                return startDate.ToString("yy") + "-" + endDate.ToString("yy");
            }
            else
            {
                DateTime startDate = new DateTime(buissnessDay.Year - 1, 7, 1); // 1st July this year
                DateTime endDate = new DateTime(buissnessDay.Year, 7, 1).AddDays(-1); // Last day in June next year
                return startDate.ToString("yy") + "-" + endDate.ToString("yy");
            }
        }
    }
}
