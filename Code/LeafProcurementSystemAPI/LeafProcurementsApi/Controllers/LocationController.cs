using LPS_Context;
using LPS_DataModels.Setup;
using LPS_Dtos.Setup;
using LPS_Dtos.Setup.LocationDtos;
using LPS_Services.Procurement;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {

        private readonly LocationService _locationService;
        private readonly ShedService _shedService;
        private readonly GrowerService _growerService;
        private readonly QuotaService _quotaService;
        private readonly LeafDbContext _context;
        private readonly BaleRegistrationService _baleRegistrationService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConfiguration _config;

        public LocationController(LocationService locationService, ShedService shedService,
            GrowerService growerService, QuotaService quotaService, LeafDbContext context,
            BaleRegistrationService baleRegistrationService, IWebHostEnvironment hostingEnvironment,
            IConfiguration config)
        {
            _locationService = locationService;
            _shedService = shedService;
            _growerService = growerService;
            _quotaService = quotaService;
            _context = context;
            _baleRegistrationService = baleRegistrationService;
            _hostingEnvironment = hostingEnvironment;
            _config = config;
        }

        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            Location location;

            location = _locationService.Get(Id);
            if (location != null)
            {
                LocationOneDto locationDto = new LocationOneDto
                {
                    LocationId = location.LocationId,
                    LocationCode = location.LocationCode,
                    Name = location.Name,
                    Phone = location.Phone,
                    ContactPerson = location.ContactPerson,
                    Village = location.Village,
                    ActivationDate = location.ActivationDate,
                    Address = location.Address,
                    CompanyId = location.CompanyId,
                    BankId = location.BankId,
                    BranchId = location.BranchId,
                    BankAccountId = location.BankAccountId,
                    BaseUrl = _config.GetSection("ImagePath:url").Value,
                    Signature = String.IsNullOrEmpty(location.Signature) ? "" : "LocationSignatures/" + location.Signature,
                    Qoutient = location.Qoutient,
                    Frieght = location.Frieght
                };
                return Ok(locationDto);
            }
            else
            {
                return NotFound(new { message = "No Record Found" });
            }
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            List<LocationDto> locationDtos = new List<LocationDto>();
            try
            {
                var result = _locationService.GetAll().ToList();
                foreach (var item in result)
                {
                    LocationDto locationDto = new LocationDto
                    {
                        LocationId = item.LocationId,
                        LocationCode = item.LocationCode,
                        Name = item.Name,
                        Phone = item.Phone,
                        ContactPerson = item.ContactPerson,
                        Village = item.Village,
                        ActivationDate = item.ActivationDate,
                        Address = item.Address,
                        BaseUrl = _config.GetSection("ImagePath:url").Value,
                        Signature = String.IsNullOrEmpty(item.Signature) ? "" : "LocationSignatures/" + item.Signature,
                        Qoutient = item.Qoutient,
                        Frieght = item.Frieght
                    };
                    locationDtos.Add(locationDto);
                }
                return Ok(locationDtos);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] IFormFile file, [FromForm] string location)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var data = JsonConvert.DeserializeObject<AddOrUpdateLocationDto>(location);
                    var found = await _context.Locations.FirstOrDefaultAsync(
                        x => x.Name.ToLower().Trim() == data.Name.ToLower().Trim() 
                        && x.IsActive == true && x.IsDeleted == false);
                    if (found == null)
                    {
                        var model = new Location
                        {
                            LocationCode = await LocationCode(),
                            Name = data.Name,
                            Phone = data.Phone,
                            ContactPerson = data.ContactPerson,
                            Village = data.Village,
                            ActivationDate = data.ActivationDate,
                            Address = data.Address,
                            CompanyId = data.CompanyId,
                            BankId = data.BankId,
                            BranchId = data.BranchId,
                            BankAccountId = data.BankAccountId,
                            Signature = file != null ? ProcessUploadLocatinSignature(file, data.LocationCode) : null,
                            IsSync = false,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now,
                            Qoutient = data.Qoutient,
                            Frieght = data.Frieght
                        };
                        var result = await _locationService.AddAsync(model);
                        if (result > 0)
                        {
                            var hub = new LocationHub
                            {
                                Type = "Procurement Center",
                                Label = model.Name,
                                LocationId = result,
                                IsSync = false
                            };
                            var grade = new Grade
                            {
                                GradeDescription = "Reject",
                                LocationId = result,
                                IsSync = false,
                                IsActive = true,
                                IsDeleted = false,
                                CreatedBy = GetLoggedUserId(),
                                CreatedOn = DateTime.Now
                            };
                            await _context.Grades.AddAsync(grade);
                            await _context.LocationHubs.AddAsync(hub);
                            await _context.SaveChangesAsync();
                            if (grade.GradeID > 0)
                            {
                                var subgrades = new List<SubGrade>();
                                var rbg = new SubGrade
                                {
                                    SubGradeDescription = "RBG",
                                    SubGradeRate = 0,
                                    GradeID = grade.GradeID,
                                    IsSync = false,
                                    IsActive = true,
                                    IsDeleted = false,
                                    CreatedBy = GetLoggedUserId(),
                                    CreatedOn = DateTime.Now
                                }; 
                                var rbc = new SubGrade
                                {
                                    SubGradeDescription = "RBC",
                                    SubGradeRate = 0,
                                    GradeID = grade.GradeID,
                                    IsSync = false,
                                    IsActive = true,
                                    IsDeleted = false,
                                    CreatedBy = GetLoggedUserId(),
                                    CreatedOn = DateTime.Now
                                };
                                subgrades.Add(rbg);
                                subgrades.Add(rbc);
                                await _context.SubGrades.AddRangeAsync(subgrades);
                                await _context.SaveChangesAsync();
                            }
                          
                            return Ok(new { message = "Location Information Saved" });
                        }
                        return BadRequest(new { message = "Invalid Record" });
                    }
                    return BadRequest(new { message = "Location with this name already exist" });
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

        [HttpPut("updatelocation/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromForm] IFormFile file, [FromForm] string location)
        {
            try
            {
                var data = JsonConvert.DeserializeObject<AddOrUpdateLocationDto>(location);
                var found = await _context.Locations.FirstOrDefaultAsync(
                        x => x.Name.ToLower().Trim() == data.Name.ToLower().Trim()
                        && x.IsActive == true && x.IsDeleted == false
                        && x.LocationId != id);
                if (found == null)
                {
                    var result = _locationService.Get(id);
                    if (result != null)
                    {
                        result.LocationId = id;
                        result.LocationCode = data.LocationCode;
                        result.Name = data.Name;
                        result.Phone = data.Phone;
                        result.ContactPerson = data.ContactPerson;
                        result.Village = data.Village;
                        result.ActivationDate = data.ActivationDate;
                        result.Address = data.Address;
                        result.CompanyId = data.CompanyId;
                        result.BankId = data.BankId;
                        result.BranchId = data.BranchId;
                        result.BankAccountId = data.BankAccountId;
                        result.UpdatedBy = GetLoggedUserId();
                        result.UpdatedOn = DateTime.Now;
                        result.IsSync = false;
                        result.Qoutient = data.Qoutient;
                        result.Frieght = data.Frieght;
                        if (file!= null)
                        {
                            if (!String.IsNullOrEmpty(data.Signature))
                            {
                                string fileUrl = Path.Combine(_hostingEnvironment.WebRootPath, "LocationSignatures", result.Signature);
                                System.IO.File.Delete(fileUrl);
                            }
                            result.Signature = ProcessUploadLocatinSignature(file, data.LocationCode);
                        }
                        var updated = await _locationService.UpdateAsync(result);
                        if (updated)
                        {
                            var hub = await _context.LocationHubs
                                .Where(x => x.LocationId == result.LocationId && x.Type == "Procurement Center")
                                .FirstOrDefaultAsync();
                            hub.Type = "Procurement Center";
                            hub.Label = result.Name;
                            hub.LocationId = result.LocationId;
                            hub.IsSync = false;
                            _context.LocationHubs.Update(hub);
                            await _context.SaveChangesAsync();
                            return Ok(new { message = "Location Updated Successfully" });
                        }
                        return BadRequest(new { message = "Something Went Wrong" });
                    }
                    return NotFound(new { message = "Location with the given id Not Found" });
                }
                return BadRequest(new { message = "Location with this name already exist" });

            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpDelete("deletelocation/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var check = await _shedService.GetbyShed(id);
                    var grower = await _growerService.GetByGrower(id);
                    var quota = await _quotaService.GetbyLocation(id);
                    var registration = await _baleRegistrationService.GetByLocation(id);
                    var grade = await _context.Grades.FirstOrDefaultAsync(x => x.LocationId == id);
                    if (check == null && grower == null 
                        && quota == null && registration == null
                        && grade == null)
                    {
                        var result = await _context.Locations.FirstOrDefaultAsync(x => x.LocationId == id);
                        if (result != null)
                        {
                            if (!String.IsNullOrEmpty(result.Signature))
                            {
                                string fileUrl = Path.Combine(_hostingEnvironment.WebRootPath, "LocationSignatures", result.Signature);
                                System.IO.File.Delete(fileUrl);
                            }
                        }
                        await _locationService.DeleteById(id);
                        var hub = await _context.LocationHubs
                            .Where(x => x.LocationId == id && x.Type == "Procurement Center").FirstOrDefaultAsync();
                        if (hub != null)
                        {
                            _context.LocationHubs.Remove(hub);
                            await _context.SaveChangesAsync();
                        }
                        return Ok(new { message = "Location Deleted Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Location Related To Others Please Remove Them First" });
                    }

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
        [HttpGet("getLocationCode")]
        public async Task<IActionResult> GetLocationCode()
        {
            try
            {
                string code = await LocationCode(); 
                return Ok(new { locationcode = code });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        private async Task<string> LocationCode()
        {
            string locationCode = "0";
            int code = 0;
            var location = await _locationService.GetLastLocation();
            if (location != null)
            {
                string[] list = location.LocationCode.Split("-");
                code = Convert.ToInt32(list[1]);
                code += 1;
                locationCode = "PC" + "-" + code;
                return locationCode;
            }
            else
            {
                locationCode = "PC-1";
                return locationCode;
            }
        }

        private string ProcessUploadLocatinSignature(IFormFile file, string locationCode)
        {
            string UniqueFileName = null;
            if (file != null)
            {
                string Folder = Path.Combine(_hostingEnvironment.WebRootPath, "LocationSignatures");
                UniqueFileName = locationCode + "_" + DateTime.Now.ToString("dd-MMM-yyyy_HH-mm-ss") + "_" + file.FileName;
                string filePath = Path.Combine(Folder, UniqueFileName);
                using (var filestream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(filestream);
                }
            }
            return UniqueFileName;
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
