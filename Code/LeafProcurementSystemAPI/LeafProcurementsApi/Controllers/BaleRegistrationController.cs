using LPS_Context;
using LPS_DataModels.Procurement;
using LPS_Dtos.Procurement;
using LPS_Dtos.Procurement.BalePurchaseDtos;
using LPS_Dtos.Procurement.BaleRegistrationBarCodeDtos;
using LPS_Dtos.Procurement.BaleRegistrationDtos;
using LPS_Services.Procurement;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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
    public class BaleRegistrationController : ControllerBase
    {
        private BaleRegistrationService _baleRegistrationService;
        private readonly LocationService _locationService;
        private readonly LeafDbContext _context;
        private readonly IConfiguration _configuration;

        public BaleRegistrationController(BaleRegistrationService baleRegistrationService,
            LocationService locationService, LeafDbContext context, IConfiguration configuration)
        {
            _baleRegistrationService = baleRegistrationService;
            _locationService = locationService;
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("getall")]
        public async Task<IActionResult> GetAll([FromBody] BaleSearchDto dto)
        {
            List<BaleBySearchListDto> list = new List<BaleBySearchListDto>();
            try
            {
                if (!String.IsNullOrEmpty(dto.Status) && String.IsNullOrEmpty(dto.RegisterationCode)
                    && String.IsNullOrEmpty(dto.GrowerCnic))
                {
                    var result = await _baleRegistrationService.GetAllByStatus(dto);
                    foreach (var item in result)
                    {
                        BaleBySearchListDto model = new BaleBySearchListDto
                        {
                            Id = item.BaleRegistrationId,
                            RegistrationCode = item.RegistrationCode,
                            PurchaseDate = item.BusinessDay,
                            Location = item.Location.Name,
                            Grower = item.Grower.Name,
                            Status = item.Status
                        };
                        list.Add(model);
                    }
                }else if (String.IsNullOrEmpty(dto.Status) && (!String.IsNullOrEmpty(dto.RegisterationCode)
                    || !String.IsNullOrEmpty(dto.GrowerCnic)))
                {
                    var result = await _baleRegistrationService.GetAllByRegistrationCode(dto);
                    foreach (var item in result)
                    {
                        BaleBySearchListDto model = new BaleBySearchListDto
                        {
                            Id = item.BaleRegistrationId,
                            RegistrationCode = item.RegistrationCode,
                            PurchaseDate = item.BusinessDay,
                            Location = item.Location.Name,
                            Grower = item.Grower.Name,
                            Status = item.Status
                        };
                        list.Add(model);
                    }
                }
                else 
                {
                    var result = await _baleRegistrationService.GetAllBySearch(dto);
                    foreach (var item in result)
                    {
                        BaleBySearchListDto model = new BaleBySearchListDto
                        {
                            Id = item.BaleRegistrationId,
                            RegistrationCode = item.RegistrationCode,
                            PurchaseDate = item.BusinessDay,
                            Location = item.Location.Name,
                            Grower = item.Grower.Name,
                            Status = item.Status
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
        [HttpGet("getbyId/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            List<BarCodeRegisteredListDto> list = new List<BarCodeRegisteredListDto>();
            try
            {
                var result = await _baleRegistrationService.GetById(id);
                foreach (var item in result)
                {
                    var model = new BarCodeRegisteredListDto
                    {
                        BarCode = item.BaleBarcode,
                        Weight = item.Weight,
                        GradeRate = item.GradeRate,
                        Grade = item.Grade
                    };
                    list.Add(model);
                }
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        } 
        [HttpPost("getBalesInLot")]
        public async Task<IActionResult> GetBalesInLot(BaleSearchDto dto)
        {
            try
            {
                var result = await _context.BaleRegistrations
                    .Include(x => x.BaleRegistrationBarCodes)
                    .FirstOrDefaultAsync(x => x.RegistrationCode == dto.RegisterationCode);
                if (result != null)
                {
                    var list = result.BaleRegistrationBarCodes.Select(x => new
                    {
                        BarCode = x.BaleBarcode,
                        Status = x.Status
                    }).ToList();
                    return Ok(list);
                }
                return BadRequest(new { message = "Lot Not Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] BaleRegistrationDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var barcodes = dto.BaleRegistrationBarCodes.Select(x => x.BarCode).ToList();
                    bool exist = await _context.BaleRegistrationBarCodes.Where(x => barcodes.Contains(x.BaleBarcode)).AnyAsync();
                    if (exist)
                    {
                        return BadRequest(new { message = "Found duplicate barcode." });
                    }
                    var code = new RegistrationCodeDto
                    {
                        LocationId = dto.LocationId,
                        CurrentDate = dto.CurrentDate,
                        LocationHubId = dto.LocationHubId
                    };
                    var model = new BaleRegistration
                    {
                        RegistrationCode = await getCode(code),
                        BalesInLot = dto.BalesInLot,
                        GrowerID = dto.GrowerId,
                        LocationId = dto.LocationId,
                        BusinessDay = dto.CurrentDate,
                        DayOpenId = dto.DayOpenId,
                        Status = "Registered",
                        IsSync = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now,
                        IsActive = true,
                        IsDeleted = false                    
                    };
                    var result = await _baleRegistrationService.AddRegistrationAsync(model);
                    List<BaleRegistrationBarCode> list = new List<BaleRegistrationBarCode>();
                    if (result > 0)
                    {
                        foreach (var item in dto.BaleRegistrationBarCodes)
                        {
                            var c = new BaleRegistrationBarCode
                            {
                                BaleBarcode = item.BarCode,
                                BaleRegistrationId = result,
                                Status = "Registered",
                                IsSync = false,
                            };
                            list.Add(c);
                        }
                        await _context.BaleRegistrationBarCodes.AddRangeAsync(list);
                        await _context.SaveChangesAsync();
                        return Ok(new { message = "Bale Registration Save Sucessful" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Invalid Record " });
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

        [HttpPost("getRegistrationCode")]
        public async Task<IActionResult> GetRegistrationCode([FromBody] RegistrationCodeDto dto)
        {
            try
            {
                if (dto.LocationId > 0)
                {
                    string registrationCode = await getCode(dto);
                    return Ok(new { registrationcode = registrationCode });
                }else
                {
                    return Ok(new { registrationcode = "" });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        } 
        [HttpPost("getBaleCurrentStatus")]
        public async Task<IActionResult> GetBaleCurrentStatus([FromBody] BarCodeDto dto)
        {
            try
            {
                var bale = await _context.BaleRegistrationBarCodes
                                           .Include(x => x.BaleRegistration)
                                                .ThenInclude(y => y.Grower)
                                                .ThenInclude(x => x.Location)
                                           .FirstOrDefaultAsync(x => x.BaleBarcode == dto.BarCode);
                if(bale != null)
                {
                    var voucherCode = await _context.BaleRegistrationVoucherDetails.Include(x => x.BaleRegisterationVoucher).Where(x => x.BaleBarCode == bale.BaleBarcode).FirstOrDefaultAsync();
                    switch (bale.Status)
                    {
                        case "Registered":
                            var model = new BarCodeCurrentStatusDto
                            {
                                BaleStatus = bale.Status,
                                BaleWeight = bale.Weight,
                                BaleGrade = bale.Grade,
                                Location = bale.BaleRegistration.Location.Name,
                                BaleAmount = Convert.ToDecimal(bale.GradeRate * bale.Weight),
                                CurrentLocation = bale.BaleRegistration.Location.Name,
                                GrowerName = bale.BaleRegistration.Grower.Name,
                                FatherName = bale.BaleRegistration.Grower.FatherName,
                                CNIC = bale.BaleRegistration.Grower.CNIC,
                                Contact = bale.BaleRegistration.Grower.Contact,
                                Address = bale.BaleRegistration.Grower.Address,
                                VoucherCode = voucherCode != null ? voucherCode.BaleRegisterationVoucher.VoucherCode : ""
                            };
                            return Ok(model); 
                        case "Returned":
                            var modell = new BarCodeCurrentStatusDto
                            {
                                BaleStatus = bale.Status,
                                BaleWeight = bale.Weight,
                                BaleGrade = bale.Grade,
                                Location = bale.BaleRegistration.Location.Name,
                                BaleAmount = Convert.ToDecimal(bale.GradeRate * bale.Weight),
                                CurrentLocation = bale.BaleRegistration.Location.Name,
                                GrowerName = bale.BaleRegistration.Grower.Name,
                                FatherName = bale.BaleRegistration.Grower.FatherName,
                                CNIC = bale.BaleRegistration.Grower.CNIC,
                                Contact = bale.BaleRegistration.Grower.Contact,
                                Address = bale.BaleRegistration.Grower.Address,
                                VoucherCode = voucherCode != null ? voucherCode.BaleRegisterationVoucher.VoucherCode : ""
                            };
                            return Ok(modell);
                        case "InProcess":
                            var model1 = new BarCodeCurrentStatusDto
                            {
                                BaleStatus = bale.Status,
                                BaleWeight = bale.Weight,
                                BaleGrade = bale.Grade,
                                Location = bale.BaleRegistration.Location.Name,
                                BaleAmount = Convert.ToDecimal(bale.GradeRate * bale.Weight),
                                CurrentLocation = bale.BaleRegistration.Location.Name,
                                GrowerName = bale.BaleRegistration.Grower.Name,
                                FatherName = bale.BaleRegistration.Grower.FatherName,
                                CNIC = bale.BaleRegistration.Grower.CNIC,
                                Contact = bale.BaleRegistration.Grower.Contact,
                                Address = bale.BaleRegistration.Grower.Address,
                                VoucherCode = voucherCode != null ? voucherCode.BaleRegisterationVoucher.VoucherCode : ""
                            };
                            return Ok(model1);
                        case "Completed":
                            var model2 = new BarCodeCurrentStatusDto
                            {
                                BaleStatus = bale.Status,
                                BaleWeight = bale.Weight,
                                BaleGrade = bale.Grade,
                                Location = bale.BaleRegistration.Location.Name,
                                BaleAmount = Convert.ToDecimal(bale.GradeRate * bale.Weight),
                                CurrentLocation = bale.BaleRegistration.Location.Name,
                                GrowerName = bale.BaleRegistration.Grower.Name,
                                FatherName = bale.BaleRegistration.Grower.FatherName,
                                CNIC = bale.BaleRegistration.Grower.CNIC,
                                Contact = bale.BaleRegistration.Grower.Contact,
                                Address = bale.BaleRegistration.Grower.Address,
                                VoucherCode = voucherCode != null ? voucherCode.BaleRegisterationVoucher.VoucherCode : ""
                            };
                            return Ok(model2);
                        case "Shipped":
                            var bale1 = await _context.GTNDetails
                                           .Include(x => x.GTN)
                                           .FirstOrDefaultAsync(x => x.BaleBarCode == dto.BarCode);
                            var model3 = new BarCodeCurrentStatusDto
                            {
                                BaleStatus = bale.Status,
                                BaleWeight = bale.Weight,
                                BaleGrade = bale1.Grade,
                                Location = bale1.GTN.DispatchFrom,
                                BaleAmount = Convert.ToDecimal(bale.GradeRate * bale.Weight),
                                CurrentLocation = bale1.GTN.ReceiveIn,
                                GrowerName = bale.BaleRegistration.Grower.Name,
                                FatherName = bale.BaleRegistration.Grower.FatherName,
                                CNIC = bale.BaleRegistration.Grower.CNIC,
                                Contact = bale.BaleRegistration.Grower.Contact,
                                Address = bale.BaleRegistration.Grower.Address,
                                VoucherCode = voucherCode != null ? voucherCode.BaleRegisterationVoucher.VoucherCode : ""
                            };
                            return Ok(model3);
                        case "InStock":
                            var bale2 = await _context.GRNDetails
                                           .Include(x => x.GRN)
                                           .FirstOrDefaultAsync(x => x.BarCode == dto.BarCode);
                            var model4 = new BarCodeCurrentStatusDto
                            {
                                BaleStatus = bale.Status,
                                BaleWeight = bale.Weight,
                                BaleGrade = bale.Grade,
                                Location = bale2.GRN.FromLocation,
                                BaleAmount = Convert.ToDecimal(bale.GradeRate * bale.Weight),
                                CurrentLocation = bale2.GRN.CurrentLocation,
                                GrowerName = bale.BaleRegistration.Grower.Name,
                                FatherName = bale.BaleRegistration.Grower.FatherName,
                                CNIC = bale.BaleRegistration.Grower.CNIC,
                                Contact = bale.BaleRegistration.Grower.Contact,
                                Address = bale.BaleRegistration.Grower.Address,
                                VoucherCode = voucherCode != null ? voucherCode.BaleRegisterationVoucher.VoucherCode : ""
                            };
                            return Ok(model4);
                        case "Issued":
                            var bale3 = await _context.GreenLeafIssueDetails
                                           .Include(x => x.GreenLeafIssue)
                                           .FirstOrDefaultAsync(x => x.BarCode == dto.BarCode);
                            var model5 = new BarCodeCurrentStatusDto
                            {
                                BaleStatus = bale.Status,
                                BaleWeight = bale.Weight,
                                BaleGrade = bale.Grade,
                                Location = bale3.GreenLeafIssue.IssuedBy,
                                BaleAmount = Convert.ToDecimal(bale.GradeRate * bale.Weight),
                                CurrentLocation = bale3.GreenLeafIssue.IssuedBy,
                                GrowerName = bale.BaleRegistration.Grower.Name,
                                FatherName = bale.BaleRegistration.Grower.FatherName,
                                CNIC = bale.BaleRegistration.Grower.CNIC,
                                Contact = bale.BaleRegistration.Grower.Contact,
                                Address = bale.BaleRegistration.Grower.Address,
                                VoucherCode = voucherCode != null ? voucherCode.BaleRegisterationVoucher.VoucherCode : ""
                            };
                            return Ok(model5);
                    }

                }
                return BadRequest(new { message = "Bale with the given Bar Code not Found" });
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
                int baleWeight = Convert.ToInt32(_configuration.GetSection("BaleWeight").Value);
                var grower = await _context.Growers.Where(x => x.GrowerID == dto.GrowerId).FirstOrDefaultAsync();
                var barcode = await _context.BaleRegistrationBarCodes
                            .Where(x => x.BaleBarcode == dto.BarCode)
                            .FirstOrDefaultAsync();
                var totalBaleWeight = baleWeight * dto.BarCodeCount;
                var remainingWeight = grower.MaxWeight - totalBaleWeight;
                if (remainingWeight > 0 || remainingWeight == 0)
                {
                    if (barcode == null)
                    {
                        return Ok(remainingWeight);
                    }
                    else
                    {
                        return BadRequest(new { message = "Bar Code Already Assigned" });
                    }
                }
                else
                {
                    return BadRequest(new { message = "Bale Weight Exceeded from Grower Max Weight." });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("checkBarcodeExistance")]
        public async Task<IActionResult> CheckBarCodeExistance([FromBody] BarCodeDto dto)
        {
            try
            {
                var barcode = await _context.BaleRegistrationBarCodes
                            .Where(x => x.BaleBarcode == dto.BarCode)
                            .FirstOrDefaultAsync();
                if (barcode == null)
                {
                    return Ok(new { message = "Not Exist"});
                }
                else
                {
                    return Ok(new { message = "Bar Code Already Assigned" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("registeredBaleInfo")]
        public async Task<IActionResult> RegisteredBaleInfo([FromBody] BarCodeExistDto dto)
        {
            try
            {
                if (!String.IsNullOrEmpty(dto.RegistrationCode))
                {
                    var registrationcode = await _context.BaleRegistrationBarCodes
                                            .Include(x => x.BaleRegistration)
                                            .Where(x => x.BaleRegistration.RegistrationCode
                                            == dto.RegistrationCode && x.BaleRegistration.Status
                                            == "Registered" && x.BaleBarcode == dto.BarCode)
                                            .FirstOrDefaultAsync();
                    if (registrationcode != null)
                    {
                        var barcode = await _context.BaleRegistrationBarCodes
                                    .Include(x => x.BaleRegistration)
                                        .ThenInclude(x => x.Grower)
                                    .Include(x => x.BaleRegistration)
                                        .ThenInclude(x => x.Location)
                                    .Include(x => x.BaleRegistration)
                                        .ThenInclude(x => x.DayOpen)
                                    .Where(x => x.BaleBarcode == dto.BarCode
                                           && x.BaleRegistration.LocationId == dto.LocationId
                                           && x.BaleRegistration.DayOpenId == dto.DayOpenId)
                                    .FirstOrDefaultAsync();
                        if (barcode != null)
                        {
                            if (barcode.GradeId > 0)
                            {
                                return BadRequest(new { message = "Bale with  given BarCode  " + dto.BarCode + " has been already scanned" });
                            }
                            else
                            {
                                var info = await _context.BaleRegistrations
                                                .Include(x => x.BaleRegistrationBarCodes)
                                                .Where(x => x.BaleRegistrationId == barcode.BaleRegistration.BaleRegistrationId
                                                        && x.Status == "Registered")
                                                .FirstOrDefaultAsync();
                                if (info != null)
                                {
                                    var nextGrower = _context.BaleRegistrations.Include(y => y.Grower).Where(x => x.BaleRegistrationId > barcode.BaleRegistration.BaleRegistrationId).FirstOrDefault();
                                    var model = new RegisteredBaleInfoDto
                                    {
                                        Id = barcode.BaleRegistration.BaleRegistrationId,
                                        BusinessDay = barcode.BaleRegistration.BusinessDay,
                                        DueDate = barcode.BaleRegistration.DayOpen.DueDate,
                                        DayOpenId = barcode.BaleRegistration.DayOpenId,
                                        LocationId = barcode.BaleRegistration.LocationId,
                                        LocationName = barcode.BaleRegistration.Location.Name,
                                        GrowerId = barcode.BaleRegistration.GrowerID,
                                        GrowerName = barcode.BaleRegistration.Grower.Name,
                                        GrowerFatherName = barcode.BaleRegistration.Grower.FatherName,
                                        RegistrationCode = barcode.BaleRegistration.RegistrationCode,
                                        TotalBales = info.BaleRegistrationBarCodes.Count(),
                                        BarCodeId = barcode.BaleBarCodeId,
                                        BarCode = barcode.BaleBarcode,
                                        NextGrowerName = nextGrower != null ? nextGrower.Grower.Name : ""
                                    };
                                    return Ok(model);
                                }
                                else
                                {
                                    return BadRequest(new { message = "Registered Lot with the given Bar Code not Found" });
                                }
                            }
                   
                        }
                        else
                        {
                            return NotFound(new { message = "Registered Bale with the given Bar Code not Found on this Location" });
                        }
                    }else
                    {
                        return BadRequest(new { message = "Bar Code Not Related To This Lot" });
                    }

                }else
                {
                    var barcode = await _context.BaleRegistrationBarCodes
                                   .Include(x => x.BaleRegistration)
                                       .ThenInclude(x => x.Grower)
                                   .Include(x => x.BaleRegistration)
                                       .ThenInclude(x => x.Location)
                                   .Include(x => x.BaleRegistration)
                                       .ThenInclude(x => x.DayOpen)
                                   .Where(x => x.BaleBarcode == dto.BarCode
                                          && x.BaleRegistration.LocationId == dto.LocationId
                                          && x.BaleRegistration.DayOpenId == dto.DayOpenId)
                                   .FirstOrDefaultAsync();
                    if (barcode != null)
                    {
                        if (barcode.GradeId > 0)
                        {
                            return BadRequest(new { message = "Bale with  given BarCode  " + dto.BarCode + " has been already scanned" });
                        }
                        else
                        {
                            var info = await _context.BaleRegistrations
                                            .Include(x => x.BaleRegistrationBarCodes)
                                            .Where(x => x.BaleRegistrationId == barcode.BaleRegistration.BaleRegistrationId
                                                    && x.Status == "Registered")
                                            .FirstOrDefaultAsync();
                            if (info != null)
                            {
                                var model = new RegisteredBaleInfoDto
                                {
                                    Id = barcode.BaleRegistration.BaleRegistrationId,
                                    BusinessDay = barcode.BaleRegistration.BusinessDay,
                                    DueDate = barcode.BaleRegistration.DayOpen.DueDate,
                                    DayOpenId = barcode.BaleRegistration.DayOpenId,
                                    LocationId = barcode.BaleRegistration.LocationId,
                                    LocationName = barcode.BaleRegistration.Location.Name,
                                    GrowerId = barcode.BaleRegistration.GrowerID,
                                    GrowerName = barcode.BaleRegistration.Grower.Name,
                                    GrowerFatherName = barcode.BaleRegistration.Grower.FatherName,
                                    RegistrationCode = barcode.BaleRegistration.RegistrationCode,
                                    TotalBales = info.BaleRegistrationBarCodes.Count(),
                                    BarCodeId = barcode.BaleBarCodeId,
                                    BarCode = barcode.BaleBarcode
                                };
                                return Ok(model);
                            }
                            else
                            {
                                return BadRequest(new { message = "Registered Lot with the given Bar Code not Found" });
                            }
                        }

                    }
                    else
                    {
                        return NotFound(new { message = "Registered Bale with the given Bar Code not Found on this Location" });
                    }
                }

            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        private async Task<string> getCode(RegistrationCodeDto dto)
        {
            string registrationCode = "";
            int code = 0;
            string businessdate = GetCurrentFinacialYear(dto.LocationHubId);
            string buisnessDay = dto.CurrentDate.ToString("ddMMyyyy");
            var location = _locationService.Get(dto.LocationId);
            var lastRegistration = await _baleRegistrationService.GetLastRegistration(dto.LocationId, dto.CurrentDate);
            if (lastRegistration != null)
            {
                string[] list = lastRegistration.RegistrationCode.Split("-");
                if (list.Length == 3)
                {
                    code = Convert.ToInt32(list[2]);
                }
                else if(list.Length == 4)
                {
                    code = Convert.ToInt32(list[3]);
                }
                else
                {
                    code = Convert.ToInt32(list[4]);
                }
                code += 1;
                string[] locationsplit = location.LocationCode.Split("-");
                registrationCode = locationsplit[0] + locationsplit[1] + "-" + buisnessDay + "-" + businessdate + "-" + code.ToString().PadLeft(6, '0');
                return  registrationCode;
            }
            else
            {
                code += 1;
                string[] locationsplit = location.LocationCode.Split("-");
                registrationCode = locationsplit[0] + locationsplit[1] + "-" + buisnessDay + "-" + businessdate + "-" + code.ToString().PadLeft(6, '0');
                return registrationCode;
            }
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

        public int GetLoggedUserId()
        {
            if (!User.Identity.IsAuthenticated)
                throw new AuthenticationException();

            string userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;

            return int.Parse(userId);
        }
    }
}
