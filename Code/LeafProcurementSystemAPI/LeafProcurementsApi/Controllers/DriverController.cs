using LPS_DataModels.Setup;
using LPS_Dtos.Setup.DriverDto;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
    public class DriverController : ControllerBase
    {
        private readonly LocationService _locationService;
        public readonly DriverService _driverService;
        public DriverController(DriverService driverService, LocationService locationService)
        {
            _locationService = locationService;
            _driverService = driverService;
        }

        [HttpPost("getbyid")]
        public IActionResult GetByID([FromBody] DriverDto dto)
        {
            try
            {
                var driver = _driverService.GetByLocation(dto.DriverId, dto.LocationId);
                if (driver != null)
                {
                    return Ok(driver);
                }
                else
                {
                    return NotFound(new { message = "No Record Found" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpGet("getall/{id:int}")]
        public IActionResult GetAll(int id)
        {
            List<DriverDto> driverDto = new List<DriverDto>();
            try
            {
                var result = new List<Driver>();
                if (id > 0)
                {
                    result = _driverService.GetAllByLocation(id).ToList();
                }
                else
                {
                    result = _driverService.GetAll().ToList();
                }
                foreach (var item in result)
                {
                    DriverDto dto = new DriverDto
                    {
                        DriverId = item.DriverId,
                        DriverCode = item.DriverCode,
                        Name = item.Name,
                        CNIC = item.CNIC,
                        Mobile = item.Mobile,
                        VehicleType = item.VehicleType,
                        CarrierContractor = item.CarrierContractor,
                        FreightTobePaid = item.FreightTobePaid,
                        TruckNumber = item.TruckNumber,
                        LocationId = item.LocationId,
                        Location = item.Location.Name,
                        LocationCode = item.Location.LocationCode
                    };
                    driverDto.Add(dto);
                }
                return Ok(driverDto);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("searchDriver")]
        public async Task<IActionResult> SearchDriver(DriverSearchDto driverSearchDto)
        {
            try
            {
                var result = await _driverService.SearchDriver(driverSearchDto);
                if (result.Count > 0)
                {
                    var list = result.Select(x => new DriverDto
                    {
                        DriverId = x.DriverId,
                        DriverCode = x.DriverCode,
                        Name = x.Name,
                        CNIC = x.CNIC,
                        Mobile = x.Mobile,
                        VehicleType = x.VehicleType,
                        CarrierContractor = x.CarrierContractor,
                        FreightTobePaid = x.FreightTobePaid,
                        TruckNumber = x.TruckNumber
                    }).ToList();

                    return Ok(list);
                }
                else
                {
                    return NotFound(new { message = "Driver Record Not Found" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] DriverDto driverDto)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var found = await _driverService.GetDriverByCNIC(driverDto.CNIC);
                    if (found == null)
                    {
                        var model = new Driver
                        {
                            DriverCode = await DriverCode(driverDto.LocationId),
                            Name = driverDto.Name.ToUpper(),
                            CNIC = driverDto.CNIC,
                            Mobile = driverDto.Mobile,
                            VehicleType = driverDto.VehicleType,
                            CarrierContractor = driverDto.CarrierContractor,
                            FreightTobePaid = driverDto.FreightTobePaid,
                            TruckNumber = driverDto.TruckNumber,
                            LocationId = driverDto.LocationId,
                            IsSync = false,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now
                        };
                        var result = await _driverService.AddAsync(model);

                        if (result)
                        {
                            return Ok(new { message = "Driver Information Saved" });
                        }
                        else
                        {
                            return BadRequest(new { message = "Invalid Record" });
                        }
                    }
                    else
                    {
                        return BadRequest(new { message = "Driver with the CNIC Or Phone Number already Exist" });
                    }

                }
                else
                {
                    return StatusCode(403, new { message = "Invalid Record" });
                }
            }
            catch (Exception e)
            {

                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPut("updateDriver/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] DriverDto driverDto)
        {
            try
            {
                var result = _driverService.Get(id);
                if (result == null)
                {
                    return NotFound(new { message = "Driver with the given id Not Found" });
                }
                else
                {
                    result.DriverId = id;
                    result.DriverCode = driverDto.DriverCode;
                    result.Name = driverDto.Name;
                    result.CNIC = driverDto.CNIC;
                    result.Mobile = driverDto.Mobile;
                    result.VehicleType = driverDto.VehicleType;
                    result.CarrierContractor = driverDto.CarrierContractor;
                    result.FreightTobePaid = driverDto.FreightTobePaid;
                    result.TruckNumber = driverDto.TruckNumber;
                    result.LocationId = driverDto.LocationId;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.IsSync = false;
                    var updated = await _driverService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Driver Updated Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Something Went Wrong" });
                    }
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpDelete("deleteDriver/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _driverService.DeleteById(id);

                    return Ok(new { message = "Driver Deleted Successfully" });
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

        [HttpGet("getDriverCode/{id:int}")]
        public async Task<IActionResult> GetDriverCode(int id)
        {
            try
            {
                string code = await DriverCode(id);
                return Ok(new { drivercode = code });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        private async Task<string> DriverCode(int id)
        {
            string driverCode = "";
            int code = 0;
            string year = GetCurrentFinacialYear();
            var location = _locationService.Get(id);
            var grower = await _driverService.GetLastDriver(id);
            if (grower != null)
            {
                string[] list = grower.DriverCode.Split("-");
                code = Convert.ToInt32(list[4]);
                code += 1;
                string[] locationsplit = location.LocationCode.Split("-");
                driverCode = "DR" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                return driverCode;
            }
            else
            {
                code += 1;
                string[] locationsplit = location.LocationCode.Split("-");
                driverCode = "DR" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                return driverCode;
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
