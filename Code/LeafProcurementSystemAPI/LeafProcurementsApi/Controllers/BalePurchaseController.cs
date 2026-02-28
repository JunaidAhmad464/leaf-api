using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LeafProcurementsApi.Helpers;
using LPS_Context;
using LPS_DataModels.Procurement;
using LPS_DataModels.Setup;
using LPS_Dtos.Procurement.BalePurchaseDtos;
using LPS_Dtos.Procurement.BaleRegistrationBarCodeDtos;
using LPS_Services.Procurement;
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
    public class BalePurchaseController : ControllerBase
    {
        private readonly BaleRegistrationService _baleRegistrationService;
        private readonly LeafDbContext _context;

        public BalePurchaseController(BaleRegistrationService baleRegistrationService, LeafDbContext context)
        {
            _baleRegistrationService = baleRegistrationService;
            _context = context;
        }
        [HttpPost("getall")]
        public IActionResult GetAll(BalePurchaseSearchDto dto)
        {
            try
            {
                var result = _baleRegistrationService.GetAllByLocation(dto)
                    .Select(x => new BalePurchaseDto
                    {
                        Id = x.BaleRegistrationId,
                        BaleBarCode = x.BaleBarcode,
                        BaleRegistrationCode = x.BaleRegistration.RegistrationCode,
                        Location = x.BaleRegistration.Location.Name,
                        Grower = x.BaleRegistration.Grower.Name,
                        BusinessDay = x.BaleRegistration.DayOpen.CurrentDate,
                        SubGrade = x.Grade,
                        SubGradeRate = x.GradeRate
                    }).ToList();
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpPost("getallbyweight")]
        public IActionResult GetAllByWeight(BalePurchaseSearchDto dto)
        {
            try
            {
                var result = _baleRegistrationService.GetAllByWeight(dto)
                    .Select(x => new BaleByWeightDto
                    {
                        Id = x.BaleRegistrationId,
                        BaleBarCode = x.BaleBarcode,
                        BaleRegistrationCode = x.BaleRegistration.RegistrationCode,
                        Location = x.BaleRegistration.Location.Name,
                        Grower = x.BaleRegistration.Grower.Name,
                        BusinessDay = x.BaleRegistration.DayOpen.CurrentDate,
                        SubGrade = x.Grade,
                        SubGradeRate = x.GradeRate,
                        Weight = x.Weight
                    }).ToList();
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] List<AddBalePurchaseDto> dtos)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    List<BaleRegistrationBarCode> list = new List<BaleRegistrationBarCode>();
                    foreach (var item in dtos)
                    {
                        var barcode = _baleRegistrationService.GetBarCode(item.BarCodeId);
                        barcode.GradeId = item.GradeId;
                        barcode.Grade = item.Grade;
                        barcode.GradeRate = item.GradeRate;
                        barcode.ReClassifiedGrade = item.ReClassifiedGrade;
                        barcode.Status = "InProcess";
                        barcode.IsSync = false;
                        list.Add(barcode);
                    }
                    await _baleRegistrationService.UpdateBarCodeAsync(list);
                    var dto = dtos.FirstOrDefault();
                    var bale = _baleRegistrationService.Get(dto.RegistrationId);
                    int barcodescanned = bale.BaleRegistrationBarCodes.Where(x => x.GradeId == 0).Count();
                    if (bale != null)
                    {                       
                        if (barcodescanned == 0)
                        {
                            bale.Status = "InProcess";
                            bale.PurchaseDate = DateTime.Now;
                            bale.IsSync = false;
                            await _baleRegistrationService.UpdateAsync(bale);
                            return Ok(new { message = "Bale Purchase Information Saved Fully" });
                        }

                    }
                    else
                    {
                        return NotFound(new { message = "Lot with the given id not found" });
                    }
                    return Ok(new { message = "Bale Purchase Information Saved Partially" });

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
        [HttpPost("getbybarcode")]
        public async Task<IActionResult> GetByBarCode(BalePurchaseExistDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var bale = await _baleRegistrationService.GetByBarCode(dto.BarCode, dto.RegistrationCode);
                    if (bale != null)
                    {
                        if (bale.IsWeighted == true)
                        {
                            return BadRequest(new { message = "Bale with the barcode "+ dto.BarCode +" has been already weighted" });
                        }
                        else
                        {
                            BalePurchaseDto model = new BalePurchaseDto
                            {
                                Id = bale.BaleBarCodeId,
                                BaleBarCode = bale.BaleBarcode,
                                BaleRegistrationCode = bale.BaleRegistration.RegistrationCode,
                                Location = bale.BaleRegistration.Location.Name,
                                Grower = bale.BaleRegistration.Grower.Name,
                                BusinessDay = bale.BaleRegistration.DayOpen.CurrentDate,
                                SubGrade = bale.Grade,
                                SubGradeRate = bale.GradeRate,
                                GrowerFather = bale.BaleRegistration.Grower.FatherName,
                                ReClassifiedGrade = bale.ReClassifiedGrade
                            };
                            return Ok(model);
                        }
                    }
                    else
                    {
                        return NotFound(new { message = "Bale the given BarCode  " + dto.BarCode + " not found in this Lot" });
                    }
                }
                else
                {
                    return BadRequest(new { message = "Invalid Record" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("startNewLot")]
        public async Task<IActionResult> StartNewLot(BalePurchaseSearchDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var bale = await _baleRegistrationService.NewLot(dto);
                    if (bale != null)
                    {
                        var bales = await _context.BaleRegistrationBarCodes
                            .Where(x => x.BaleRegistrationId == bale.BaleRegistrationId
                                    && ( x.ReClassifiedGrade == "RBC" || x.ReClassifiedGrade == "RBG"))
                            .ToListAsync();
                        if (bales.Count > 0)
                        {
                            foreach (var b in bales)
                            {
                                var barcode = await _baleRegistrationService.GetByBarCodeId(b.BaleBarCodeId);
                                if (barcode != null)
                                {
                                    barcode.Weight = 0;
                                    barcode.IsWeighted = true;
                                    barcode.IsSync = false;
                                    barcode.Status = "Completed";
                                    _context.BaleRegistrationBarCodes.Update(barcode);
                                    await _context.SaveChangesAsync();
                                    int weightedbalecount = await _context.BaleRegistrationBarCodes
                                                        .Where(x => x.IsWeighted != true && x.BaleRegistrationId == barcode.BaleRegistrationId)
                                                        .CountAsync();
                                    if (weightedbalecount == 0)
                                    {
                                        var baleregistered = await _context.BaleRegistrations
                                                            .Include(x => x.Grower)
                                                            .Include(x => x.Location)
                                                                .ThenInclude(x => x.Company)
                                                            .Include(x => x.DayOpen)
                                                                .ThenInclude(x => x.PaymentMode)
                                                            .Include(x => x.BaleRegistrationBarCodes)
                                                            .Where(x => x.BaleRegistrationId == barcode.BaleRegistrationId)
                                                            .FirstOrDefaultAsync();
                                        decimal totalamount = 0;
                                        string voucherCode = "";
                                        foreach (var item in baleregistered.BaleRegistrationBarCodes)
                                        {
                                            totalamount += Convert.ToDecimal(item.GradeRate * item.Weight);
                                        }
                                        if (baleregistered != null)
                                        {
                                            baleregistered.Status = "Completed";
                                            baleregistered.IsSync = false;
                                            await _baleRegistrationService.UpdateAsync(baleregistered);
                                            var voucher = new BaleRegisterationVoucher
                                            {
                                                VoucherCode = await GetVoucherCode(baleregistered.LocationId, dto.LocationHubId),
                                                GrowerCode = baleregistered.Grower.GrowerCode,
                                                GrowerName = baleregistered.Grower.Name,
                                                GrowerFather = baleregistered.Grower.FatherName,
                                                GrowerCnic = baleregistered.Grower.CNIC,
                                                CompanyName = baleregistered.Location.Company.CompanyName,
                                                Village = baleregistered.Grower.Address,
                                                PurchaseDate = baleregistered.DayOpen.CurrentDate,
                                                DueDate = baleregistered.DayOpen.DueDate,
                                                PurchaseCenter = baleregistered.Location.Name,
                                                PaymentMode = baleregistered.DayOpen.PaymentMode.Mode,
                                                LotNo = baleregistered.RegistrationCode,
                                                TotalAmount = totalamount,
                                                IsSync = false,
                                                Status = "NotPrinted",
                                                CreatedBy = GetLoggedUserId(),
                                                CreatedOn = DateTime.Now,
                                                IsActive = true,
                                                IsDeleted = false,
                                                Freight = baleregistered.Location.Frieght == null ? 0 : baleregistered.Location.Frieght
                                            };
                                            var voucherId = await _baleRegistrationService.AddBaleRegisterationVoucher(voucher);
                                            voucherCode = voucherId.VoucherCode;
                                            if (voucherId != null)
                                            {
                                                List<BaleRegistrationVoucherDetail> listdetails = new List<BaleRegistrationVoucherDetail>();
                                                foreach (var item in baleregistered.BaleRegistrationBarCodes)
                                                {
                                                    var voudetail = new BaleRegistrationVoucherDetail
                                                    {
                                                        BaleBarCode = item.BaleBarcode,
                                                        Grade = item.Grade,
                                                        GradeRate = item.GradeRate,
                                                        NetWeight = item.Weight,
                                                        Amount = Convert.ToDecimal(item.GradeRate * item.Weight),
                                                        BaleRegistrationVoucherId = voucherId.Id,
                                                        IsSync = false
                                                    };
                                                    listdetails.Add(voudetail);
                                                }
                                                await _context.BaleRegistrationVoucherDetails.AddRangeAsync(listdetails);
                                                await _context.SaveChangesAsync();
                                            }
                                            else
                                            {
                                                return BadRequest(new { message = "Something Went Wrong" });
                                            }

                                        }
                                    }
                                }
                                else
                                {
                                    return NotFound(new { message = "Bale with the given id not found" });
                                }
                            }

                        }

                        // check lot section
                        int totalbales = await _context.BaleRegistrationBarCodes
                                            .CountAsync(x => x.BaleRegistrationId == bale.BaleRegistrationId);
                        int weightedbales = await _context.BaleRegistrationBarCodes
                                            .CountAsync(x => x.BaleRegistrationId == bale.BaleRegistrationId
                                                && x.Weight > 0);
                        return Ok(new
                        {
                            registerationCode = bale.RegistrationCode,
                            totalBales = totalbales,
                            weightedBales = weightedbales
                        });

                    }
                    else
                    {
                        return BadRequest(new { message = "No Any Bale Graded Yet" });
                    }

                }
                else
                {
                    return BadRequest(new { message = "Invalid Record" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpPost("addBaleWeight")]
        public async Task<IActionResult> AddBaleWeight(AddWeightDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var voucherAlreadyExist = await _context.BaleRegisterationVouchers
                        .FirstOrDefaultAsync(x => x.LotNo == dto.RegisterationCode);
                    if (voucherAlreadyExist == null)
                    {
                        var bale =  await _baleRegistrationService.GetByBarCodeId(dto.Id);
                        if (bale != null)
                        {
                            float weight = 0;
                            float growerallowdweight = bale.BaleRegistration.Grower.MaxWeight;
                            int growerId = bale.BaleRegistration.GrowerID;
                            var registrationlist = await _context.BaleRegistrations
                                .Include(x => x.BaleRegistrationBarCodes)
                                .Where(x => x.GrowerID == growerId).ToListAsync();
                            foreach (var growerbale in registrationlist)
                            {
                                weight += growerbale.BaleRegistrationBarCodes.Sum(x => x.Weight);
                            }
                            weight += dto.Weight;
                            if (weight <= growerallowdweight)
                            {
                                bale.Weight = dto.Weight;
                                bale.IsWeighted = true;
                                bale.IsSync = false;
                                bale.Status = "Completed";
                                if (!String.IsNullOrEmpty(dto.ReclassficationGrade))
                                {
                                    if (dto.ReclassficationGrade == "RBC" || dto.ReclassficationGrade == "RBG")
                                    {
                                        var rejectedgrade = new SubGrade();
                                        if (dto.ReclassficationGrade == "RBC")
                                        {
                                            rejectedgrade = await _context.SubGrades.FirstOrDefaultAsync(x => x.SubGradeDescription == "RBC");

                                        }else
                                        {
                                            rejectedgrade = await _context.SubGrades.FirstOrDefaultAsync(x => x.SubGradeDescription == "RBG");
                                        }
                                        bale.Weight = 0;
                                        bale.Grade = dto.ReclassficationGrade;
                                        bale.GradeRate = 0;
                                        bale.GradeId = rejectedgrade.SubGradeID;
                                    }
                                    bale.ReClassifiedGrade = dto.ReclassficationGrade;
                                }
                                _context.BaleRegistrationBarCodes.Update(bale);
                                await _context.SaveChangesAsync();
                                int weightedbales = await _context.BaleRegistrationBarCodes
                                                    .Where(x => x.IsWeighted == false && x.BaleRegistrationId == bale.BaleRegistrationId)
                                                    .CountAsync();
                                if (weightedbales == 0)
                                {
                                    var baleregistered = await _context.BaleRegistrations
                                                        .Include(x => x.Grower)
                                                        .Include(x => x.Location)
                                                            .ThenInclude(x => x.Company)
                                                        .Include(x => x.DayOpen)
                                                            .ThenInclude(x => x.PaymentMode)
                                                        .Include(x => x.BaleRegistrationBarCodes)
                                                        .FirstOrDefaultAsync(x => x.BaleRegistrationId == bale.BaleRegistrationId);
                                    decimal totalamount = Convert.ToDecimal(baleregistered.BaleRegistrationBarCodes.Sum(x => x.GradeRate * x.Weight));
                                    string voucherCode = "";  
                                    if (baleregistered != null)
                                    {
                                        baleregistered.Status = "Completed";
                                        baleregistered.IsSync = false;
                                        await _baleRegistrationService.UpdateAsync(baleregistered);
                                        var voucher = new BaleRegisterationVoucher
                                        {
                                            VoucherCode = await GetVoucherCode(baleregistered.LocationId, dto.LocationHubId),
                                            GrowerCode = baleregistered.Grower.GrowerCode,
                                            GrowerName = baleregistered.Grower.Name,
                                            GrowerFather = baleregistered.Grower.FatherName,
                                            GrowerCnic = baleregistered.Grower.CNIC,
                                            CompanyName = baleregistered.Location.Company.CompanyName,
                                            Village = baleregistered.Grower.Address,
                                            PurchaseDate = baleregistered.DayOpen.CurrentDate,
                                            DueDate = baleregistered.DayOpen.DueDate,
                                            PurchaseCenter = baleregistered.Location.Name,
                                            PaymentMode = baleregistered.DayOpen.PaymentMode.Mode,
                                            BankId = baleregistered.DayOpen.BankId,
                                            BranchId = baleregistered.DayOpen.BranchId,
                                            AccountId = baleregistered.DayOpen.AccountId,
                                            LotNo = baleregistered.RegistrationCode,
                                            TotalAmount = totalamount,
                                            CancelReason = null,
                                            IsSync = false,
                                            Status = "NotPrinted",
                                            CreatedBy = GetLoggedUserId(),
                                            CreatedOn = DateTime.Now,
                                            IsActive = true,
                                            IsDeleted = false,
                                            Freight = baleregistered.Location.Frieght == null ? 0 : baleregistered.Location.Frieght,
                                            TransportCharges = Convert.ToDecimal(baleregistered.BaleRegistrationBarCodes?.Sum(x => x.Weight)) * baleregistered.Location.Frieght
                                        };
                                        var voucherId = await _baleRegistrationService.AddBaleRegisterationVoucher(voucher);
                                        voucherCode = voucherId.VoucherCode;
                                        if (voucherId != null)
                                        {
                                            List<BaleRegistrationVoucherDetail> listdetails = new List<BaleRegistrationVoucherDetail>();
                                            foreach (var item in baleregistered.BaleRegistrationBarCodes)
                                            {
                                                var voudetail = new BaleRegistrationVoucherDetail
                                                {
                                                    BaleBarCode = item.BaleBarcode,
                                                    Grade = item.Grade,
                                                    GradeRate = item.GradeRate,
                                                    NetWeight = item.Weight,
                                                    Amount = Convert.ToDecimal(item.GradeRate * item.Weight),
                                                    BaleRegistrationVoucherId = voucherId.Id,
                                                    IsSync = false
                                                };
                                                listdetails.Add(voudetail);
                                            }
                                            await _context.BaleRegistrationVoucherDetails.AddRangeAsync(listdetails);
                                            await _context.SaveChangesAsync();
                                        }
                                        else
                                        {
                                            return BadRequest(new { message = "Something Went Wrong" });
                                        }

                                    }
                                    return Ok(new { message = "voucher", vouchercode = voucherCode });
                                }
                                else if (weightedbales == 1)
                                {
                                    return Ok(new { message = "LastBale"});
                                }
                                else
                                {
                                    return Ok(new { message = "Bale Weighted Successfully" });
                                }
                            }
                            return BadRequest(new { 
                                message = "Grower Max Allowed Weight Exceeding..." + " : " + "Allowed: " + growerallowdweight + "kg"});

                        }
                        else
                        {
                            return NotFound(new { message = "Bale with the given id not found" });
                        }
                    }
                    return BadRequest(new { message = "Voucher Already Created Against this Lot" });
                }
                else
                {
                    return BadRequest(new { message = "Invalid Record" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("getCode/{locationId:int}/{locationHubId:int}")]
        public async Task<IActionResult> getCode(int locationId, int locationHubId)
        {
            string code = await GetVoucherCode(locationId, locationHubId);
            return Ok(new { code = code});
        }
        private async Task<string> GetVoucherCode(int locationId, int locationHubId)
        {
            try
            {
                string voucherCode = "0";
                int code = 0;
                var financialyear = GetCurrentFinacialYear(locationHubId);
                var location = await _context.Locations.FirstOrDefaultAsync(x => x.LocationId == locationId);
                var voucher = await _context.BaleRegisterationVouchers
                                .OrderByDescending(x => x.Id)
                                .FirstOrDefaultAsync(x => x.PurchaseCenter.ToLower().Trim() 
                                    == (location != null ? location.Name.ToLower().Trim() : ""));
                if (voucher != null)
                {
                    string[] list = voucher.VoucherCode.Split("-");
                    string cropYear = list[1] + "-" + list[2];
                    if (cropYear.ToLower().Trim() == financialyear.ToLower().Trim())
                    {
                        code = Convert.ToInt32(list[3]);
                        code += 1;
                        string[] locationsplit = location.LocationCode.Split("-");
                        voucherCode = locationsplit[0] + locationsplit[1] + "-" + financialyear + "-" + code.ToString().PadLeft(3, '0');
                        return voucherCode;
                    }
                    else
                    {
                        code = 1;
                        string[] locationsplit = location.LocationCode.Split("-");
                        voucherCode = locationsplit[0] + locationsplit[1] + "-" + financialyear + "-" + code.ToString().PadLeft(3, '0');
                        return voucherCode;
                    }
                }
                else
                {
                    code += 1;
                    string[] locationsplit = location.LocationCode.Split("-");
                    voucherCode = locationsplit[0] + locationsplit[1] + "-" + financialyear + "-" + code.ToString().PadLeft(3, '0');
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
