using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LeafProcurementsApi.Helpers;
using LPS_Context;
using LPS_DataModels.Procurement;
using LPS_DataModels.WareHouseMgt;
using LPS_Dtos.Procurement.BaleVoucherDtos;
using LPS_Services.Procurement;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class BaleVoucherController : ControllerBase
    {
        private readonly BaleRegistrationService _baleRegistrationService;
        private readonly LeafDbContext _context;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly LocationService _locationService;

        public BaleVoucherController(BaleRegistrationService baleRegistrationService,
            LeafDbContext context, IConfiguration config, IWebHostEnvironment hostingEnvironment, LocationService locationService)
        {
            _baleRegistrationService = baleRegistrationService;
            _context = context;
            _config = config;
            _hostingEnvironment = hostingEnvironment;
            _locationService = locationService;
        }
        [HttpGet("getLocationImage/{id:int}")]
        public async Task<IActionResult> GetLocationImage(int id)
        {
            try
            {
                var location = await _context.Locations.FindAsync(id);
                var path  = Path.Combine(_hostingEnvironment.WebRootPath, "LocationSignatures",
                    location != null ? location.Signature : "");
                var imageFileStream = System.IO.File.OpenRead(path);
                return File(imageFileStream, "image/png");               
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("getall")]
        public async Task<IActionResult> GetAll([FromBody]BaleVoucherSearchDto dto)
        {
            List<BaleVoucherListDto> list = new List<BaleVoucherListDto>();
            try
            {
                if (!String.IsNullOrEmpty(dto.PurchaseCenter) && String.IsNullOrEmpty(dto.GrowerCnic)
                    && String.IsNullOrEmpty(dto.GrowerCnic))
                {
                    var result = await _baleRegistrationService.GetAllVoucherByLocation(dto);
                   if (result.Count > 0)
                    {
                        for (int i = 0; i < result.Count(); i++)
                        {
                            List<BaleVoucherDetailDto> detailslist = new List<BaleVoucherDetailDto>();
                            foreach (var item in result[i].BaleRegistrationVoucherDetails)
                            {
                                var gradefound = await _context.SubGrades
                                    .Include(x => x.Grade)
                                    .FirstOrDefaultAsync(x => x.SubGradeDescription == item.Grade);
                                var detail = new BaleVoucherDetailDto
                                {
                                    BarCode = item.BaleBarCode,
                                    Grade = gradefound != null ? gradefound.Grade.GradeDescription : "",
                                    GradeRate = item.GradeRate,
                                    NetWeight = item.NetWeight,
                                    Amount = item.Amount
                                };
                                detailslist.Add(detail);
                            }
                            var location = await _context.Locations
                                .FirstOrDefaultAsync(x => x.Name.Trim() == result[i].PurchaseCenter.Trim());
                            //var bankAccount = _context.ban
                            var model = new BaleVoucherListDto
                            {
                                Id = result[i].Id,
                                GrowerName = result[i].GrowerName,
                                FatherName = result[i].GrowerFather,
                                GrowerCnic = result[i].GrowerCnic,
                                VoucherCode = result[i].VoucherCode,
                                PurchaseDate = result[i].PurchaseDate,
                                PaymentMode = result[i].PaymentMode == "Bank" ? result[i].Bank.BankName : result[i].PaymentMode,
                                DueDate = result[i].DueDate,
                                LotCode = result[i].LotNo,
                                PurchaseCenter = result[i].PurchaseCenter,
                                CompanyName = result[i].CompanyName,
                                Village = result[i].Village,
                                Status = result[i].Status,
                                TotalAmount = Math.Round(result[i].TotalAmount),
                                TotalBales = detailslist.Count(),
                                LocationSignature = location != null ?
                                _config.GetSection("ImagePath:url").Value + "LocationSignatures/" + location.Signature : "",
                                LocationId = location != null ? location.LocationId : 0,
                                BankName = result[i].PaymentMode == "Bank" ? result[i].Bank.BankName : result[i].PaymentMode,
                                BankAccount = result[i].PaymentMode == "Bank" ? result[i].BankAccount.AccountNumber : "",
                                TransportCharges = result[i].TransportCharges == null ? 0 : result[i].TransportCharges,
                                BaleVoucherDetails = detailslist
                            };
                            list.Add(model);
                        }
                    }else
                    {
                        return BadRequest(new { message = "Not Found Data" });
                    }
                }else
                {
                    var result = await _baleRegistrationService.GetAllBaleVouchers(dto);
                    if (result.Count > 0)
                    {
                        for (int i = 0; i < result.Count(); i++)
                        {
                            List<BaleVoucherDetailDto> detailslist = new List<BaleVoucherDetailDto>();
                            foreach (var item in result[i].BaleRegistrationVoucherDetails)
                            {
                                var gradefound = await _context.SubGrades
                                    .Include(x => x.Grade)
                                    .FirstOrDefaultAsync(x => x.SubGradeDescription == item.Grade);
                                var detail = new BaleVoucherDetailDto
                                {
                                    BarCode = item.BaleBarCode,
                                    Grade = gradefound != null ? gradefound.Grade.GradeDescription : "",
                                    GradeRate = item.GradeRate,
                                    NetWeight = item.NetWeight,
                                    Amount = item.Amount
                                };
                                detailslist.Add(detail);
                            }
                            var location = await _context.Locations
                               .FirstOrDefaultAsync(x => x.Name.Trim() == result[i].PurchaseCenter.Trim());
                            var model = new BaleVoucherListDto
                            {
                                Id = result[i].Id,
                                GrowerName = result[i].GrowerName,
                                FatherName = result[i].GrowerFather,
                                GrowerCnic = result[i].GrowerCnic,
                                VoucherCode = result[i].VoucherCode,
                                PurchaseDate = result[i].PurchaseDate,
                                PaymentMode = result[i].PaymentMode,
                                DueDate = result[i].DueDate,
                                LotCode = result[i].LotNo,
                                PurchaseCenter = result[i].PurchaseCenter,
                                CompanyName = result[i].CompanyName,
                                Village = result[i].Village,
                                Status = result[i].Status,
                                TotalAmount = Math.Round(result[i].TotalAmount),
                                TotalBales = detailslist.Count(),
                                LocationSignature = location != null ?
                                _config.GetSection("ImagePath:url").Value + "LocationSignatures/" + location.Signature : "",
                                LocationId = location != null ? location.LocationId : 0,
                                BankName = result[i].PaymentMode == "Bank" ? result[i].Bank.BankName : result[i].PaymentMode,
                                BankAccount = result[i].PaymentMode == "Bank" ? result[i].BankAccount.AccountNumber : "",
                                TransportCharges = result[i].TransportCharges == null ? 0 : result[i].TransportCharges,
                                BaleVoucherDetails = detailslist
                            };
                            list.Add(model);
                        }
                    }
                    else
                    {
                        return BadRequest(new { message = "Not Found Data" });
                    }
                }
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        } 
        [HttpPost("paymentslist")]
        public async Task<IActionResult> PaymentsList([FromBody]PaymentSearchDto dto)
        {
            try
            {
                if (!String.IsNullOrEmpty(dto.PurchaseCenter) && dto.PaymentDate != null)
                {
                    var result = await _baleRegistrationService.PaymentVouchersByPurchaseCenterandDate(dto);
                    var list = result.Select(x => new VoucherPaymentListDto
                    {
                        VoucherId = x.Id,
                        VoucherCode = x.VoucherCode,
                        PurchaseCenter = x.PurchaseCenter,
                        AmountDue = x.TotalAmount,
                        AmountPaid = x.AmountPaid,
                        Varience = x.Variance,
                        DueDate = x.DueDate,
                        EncashementDate = x.EncashmentDate
                    }).ToList();
                    return Ok(list);
                }else if (!String.IsNullOrEmpty(dto.PurchaseCenter))
                {
                    var result1 = await _baleRegistrationService.PaymentVouchersByPurchaseCenter(dto);
                    var list1 = result1.Select(x => new VoucherPaymentListDto
                    {
                        VoucherId = x.Id,
                        VoucherCode = x.VoucherCode,
                        PurchaseCenter = x.PurchaseCenter,
                        AmountDue = x.TotalAmount,
                        AmountPaid = x.AmountPaid,
                        Varience = x.Variance,
                        DueDate = x.DueDate,
                        EncashementDate = x.EncashmentDate
                    }).ToList();
                    return Ok(list1);
                }

                var result2 = await _baleRegistrationService.PaymentVouchersByPaymentDate(dto);
                var list2 = result2.Select(x => new VoucherPaymentListDto
                {
                    VoucherId = x.Id,
                    VoucherCode = x.VoucherCode,
                    PurchaseCenter = x.PurchaseCenter,
                    AmountDue = x.TotalAmount,
                    AmountPaid = x.AmountPaid,
                    Varience = x.Variance,
                    DueDate = x.DueDate,
                    EncashementDate = x.EncashmentDate
                }).ToList();
                return Ok(list2);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("searchvoucher")]
        public async Task<IActionResult> SearchVoucher([FromBody] SearchVoucherDto dto)
        {
            try
            {
                var found = await _context.BaleRegisterationVouchers
                                  .Include(x => x.BaleRegistrationVoucherDetails)
                                  .FirstOrDefaultAsync(x => x.VoucherCode == dto.VoucherCode
                                    && x.IsDeleted == false && x.IsActive == true);
                if (found != null)
                {
                    switch (found.Status)
                    {
                        case "Cancelled":
                            return BadRequest(new { message = "Voucher with Voucher Code" + " " + dto.VoucherCode + " " + "has already been Cancelled" });
                        case "Paid":
                            return BadRequest(new { message = "Voucher with Voucher Code" + " " + dto.VoucherCode + " " + "has already been Paid" });
                        default:
                            var voucher = new VoucherForPaymentDto
                            {
                                VoucherId = found.Id,
                                VoucherCode = found.VoucherCode,
                                PurchaseDate = found.PurchaseDate,
                                GrowerName = found.GrowerName,
                                DueDate = found.DueDate,
                                TotalAmount = Math.Round(found.TotalAmount + Convert.ToDecimal((found.TransportCharges != null ? found.TransportCharges : 0)))
                            };
                            return Ok(voucher);
                    }
                    
                }
                return NotFound(new { message = "Voucher with Voucher Code" + " " + dto.VoucherCode + " " + "Not Found" });
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpPost("payVoucher")]
        public IActionResult PayVoucher([FromBody] VoucherPaymentDto dto)
        {
            try
            {
                var listdata = SQLHelper.PostSql(_context, @"sp_PaymentVoucher", new Dictionary<string, object>
                {
                    {"@VoucherIds", dto.VoucherIds },
                    {"@CashirName", dto.CashierName },
                    {"@CashirId", dto.CashierId },
                    {"@EncashmentDate", dto.EncashmentDate }
                });
                return Ok(new { message = "Vouchers Paid Successfully" });
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpPost("voucherPrint")]
        public async Task<IActionResult> PrintVoucher([FromBody] PrintVoucherDto data)
        {
            try
            {
                var result = _context.BaleRegisterationVouchers.Find(data.Id);
                var duplicateStationaryNo = _context.BaleRegisterationVouchers.Where(x => x.StationaryNo.ToLower().Trim() == data.StationaryNo.ToLower().Trim()).FirstOrDefault();
                if (result == null)
                {
                    return NotFound(new { message = "Voucher with the given id Not Found" });
                }
                if (duplicateStationaryNo != null)
                {
                    return BadRequest(new { message = "Duplicate Stationary Number not Allowed." });
                }
                result.StationaryNo = data.StationaryNo;
                result.Status = "Printed";
                result.IsSync = false;
                result.UpdatedBy = GetLoggedUserId();
                result.UpdatedOn = DateTime.Now;
                _context.BaleRegisterationVouchers.Update(result);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Voucher Printed Successfully" });
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpPost("voucherRePrint")]
        public async Task<IActionResult> RePrintVoucher([FromBody] ReprintVoucherDto dto)
        {
            try
            {
                var result = _context.BaleRegisterationVouchers.Find(dto.VoucherId);
                var duplicateStationaryNo = _context.BaleRegisterationVouchers.Where(x => x.StationaryNo.ToLower().Trim() == dto.StationaryNo.ToLower().Trim()).FirstOrDefault();
                if (result == null)
                {
                    return NotFound(new { message = "Voucher with the given id Not Found" });
                }
                if (duplicateStationaryNo != null)
                {
                    return BadRequest(new { message = "Duplicate Stationary Number not Allowed." });
                }
                result.StationaryNo = dto.StationaryNo;
                result.Status = "Re-Printed";
                result.IsSync = false;
                result.UpdatedBy = GetLoggedUserId();
                result.UpdatedOn = DateTime.Now;
                _context.BaleRegisterationVouchers.Update(result);
                var reprint = new VoucherReprintReason
                {
                    Reason = dto.Reason,
                    RePrintedOn = DateTime.Now,
                    PrintedBy = GetLoggedUserId(),
                    IsSync = false,
                    VoucherId = dto.VoucherId,
                };
                await _context.VoucherReprintReasons.AddAsync(reprint);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Voucher Re-Printed Successfully" });
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getRePrintVoucherReasons/{id:int}")]
        public async Task<IActionResult> GetRePrintVoucher(int id)
        {
            try
            {
                List<ReprintVoucherList> list = new List<ReprintVoucherList>();
                var result = await _context.VoucherReprintReasons
                    .Where(x => x.VoucherId == id)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();
                foreach (var item in result)
                {
                    var user = await _context.AspNetUsers.FirstOrDefaultAsync(x => x.Id == item.PrintedBy);
                    if (user != null)
                    {
                        var model = new ReprintVoucherList
                        {
                            Id = item.Id,
                            Reason = item.Reason,
                            RePrintedOn = item.RePrintedOn,
                            PrintedBy = user.FirstName + " " + user.LastName,
                        };
                        list.Add(model);
                    }
                }
                return Ok(list);
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpPost("voucherCancel")]
        public async Task<IActionResult> CancelVoucher([FromBody] VoucherCancelReasonDto dto)
        {
            try
            {
                List<GTNDetail> list = new List<GTNDetail>();
                List<BaleRegistrationVoucherDetail> voucherlist = new List<BaleRegistrationVoucherDetail>();
                List<BaleRegistrationBarCode> registerdlist = new List<BaleRegistrationBarCode>();
                var result =await _context.BaleRegisterationVouchers.Include(x => x.BaleRegistrationVoucherDetails)
                    .FirstOrDefaultAsync(x => x.Id == dto.VoucherId);
                if (result == null)
                {
                    return NotFound(new { message = "Voucher with the given id Not Found" });
                }

                foreach (var item in result.BaleRegistrationVoucherDetails)
                {
                    var found = await _context.GTNDetails.FirstOrDefaultAsync(x => x.BaleBarCode == item.BaleBarCode);
                    if (found != null)
                    {
                        list.Add(found);
                    }
                }
                if (list.Count > 0)
                {
                    return BadRequest(new { message = "You cannot cancel voucher, GTN has been created against this voucher" });
                }
                var rejectgrade = await _context.SubGrades.FirstOrDefaultAsync(x => x.SubGradeDescription == "RBC");
                foreach (var item in result.BaleRegistrationVoucherDetails)
                {
                    var detail = await _context.BaleRegistrationVoucherDetails
                        .FirstOrDefaultAsync(x => x.BaleBarCode == item.BaleBarCode);
                    if (detail != null)
                    {
                        detail.Grade = rejectgrade != null ? rejectgrade.SubGradeDescription : "RBC";
                        detail.GradeRate = rejectgrade != null ? rejectgrade.SubGradeRate : 0;
                        detail.NetWeight = 0;
                        detail.Amount = 0;
                        detail.IsSync = false;
                        voucherlist.Add(detail);
                    }
                    var registered = await _context.BaleRegistrationBarCodes
                        .FirstOrDefaultAsync(x => x.BaleBarcode == item.BaleBarCode);
                    if (registered != null)
                    {
                        registered.Weight = 0;
                        registered.Grade = rejectgrade != null ? rejectgrade.SubGradeDescription : "RBC";
                        registered.GradeId = rejectgrade != null ? rejectgrade.SubGradeID : 0;
                        registered.GradeRate = rejectgrade != null ? rejectgrade.SubGradeRate : 0;
                        registered.ReClassifiedGrade = rejectgrade != null ? rejectgrade.SubGradeDescription : "RBC";
                        registered.IsSync = false;
                        registerdlist.Add(registered);
                    }

                }
                result.CancelReason = dto.Reason;
                result.TotalAmount = 0;
                result.AmountPaid = 0;
                result.Status = "Cancelled";
                result.IsSync = false;
                result.UpdatedBy = GetLoggedUserId();
                result.UpdatedOn = DateTime.Now;
                _context.BaleRegistrationVoucherDetails.UpdateRange(voucherlist);
                _context.BaleRegistrationBarCodes.UpdateRange(registerdlist);
                _context.BaleRegisterationVouchers.Update(result);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Voucher Cancelled Successfully" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpGet("getStationaryNoPrefix/{id:int}")]
        public IActionResult GetStationaryNoPrefix(int id)
        {
            try
            {
                var location = _locationService.Get(id);
                string[] locationsplit = location.LocationCode.Split("-");
                string prefix = locationsplit[1] + "-";
                return Ok(new { prefix = prefix});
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
