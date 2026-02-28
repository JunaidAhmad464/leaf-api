using LPS_Context;
using LPS_DataModels.Setup;
using LPS_Dtos.Setup.GrowerDtos;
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
    public class GrowerController : ControllerBase
    {
        private readonly LocationService _locationService;
        public readonly GrowerService _growerService;
        private readonly LeafDbContext _context;
        public GrowerController(GrowerService growerService, LocationService locationService, LeafDbContext context)
        {
            _locationService = locationService;
            _growerService = growerService;
            _context = context;
        }

        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            try
            {
                
                var grower = _growerService.Get(Id);
                if (grower != null)
                {
                    var dto = new GrowerDto
                    {
                        GrowerID = grower.GrowerID,
                        GrowerCode = grower.GrowerCode,
                        Name = grower.Name,
                        FatherName = grower.FatherName,
                        CNIC = grower.CNIC,
                        Contact = grower.Contact,
                        MaxWeight = grower.MaxWeight,
                        Address = grower.Address,
                        LocationId = grower.LocationId

                    };
                    return Ok(grower);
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
            List<GrowerDto> growerDto = new List<GrowerDto>();
            try
            {
                var result = new List<Grower>();
                if (id > 0)
                {
                    result = _growerService.GetAllByLocation(id).ToList();
                }else
                {
                    result = _growerService.GetAll().ToList();
                }
                foreach (var item in result)
                {
                    GrowerDto dto = new GrowerDto
                    {
                        GrowerID = item.GrowerID,
                        GrowerCode = item.GrowerCode,
                        Name = item.Name,
                        FatherName = item.FatherName,
                        CNIC = item.CNIC,
                        Contact = item.Contact,
                        MaxWeight = item.MaxWeight,
                        Address = item.Address,
                        LocationId = item.LocationId,
                        Location = item.Location.Name,
                        LocationCode = item.Location.LocationCode,
                        DeActivate = item.DeActivate
                    };
                    growerDto.Add(dto);
                }
                return Ok(growerDto);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("searchGrower")]
        public async Task<IActionResult> SearchGrower(GrowerSearchDto growerSearchDto)
        {
            try
            {
                var result =await _growerService.SearchGrower(growerSearchDto);
                if (result.Count > 0)
                {
                    var list = result.Select(x => new GrowerDto
                    {
                        GrowerID = x.GrowerID,
                        GrowerCode = x.GrowerCode,
                        Name = x.Name,
                        FatherName = x.FatherName,
                        CNIC = x.CNIC,
                        Contact = x.Contact,
                        DeActivate = x.DeActivate
                    }).ToList();
                    
                    return Ok(list);             
                }else
                {
                    return NotFound(new { message = "Grower Record Not Found" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] GrowerDto growerDto)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var found = await _growerService.GetGrowerByCNIC(growerDto.CNIC, growerDto.LocationId);
                    if (found == null)
                    {
                        var model = new Grower
                        {
                            GrowerCode = await GrowerCode(growerDto.LocationId, growerDto.LocationHubId),
                            Name = growerDto.Name.ToUpper(),
                            FatherName = growerDto.FatherName.ToUpper(),
                            CNIC = growerDto.CNIC,
                            Contact = growerDto.Contact,
                            MaxWeight = growerDto.MaxWeight,
                            Address = growerDto.Address,
                            LocationId = growerDto.LocationId,
                            IsSync = false,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now,
                            DeActivate = false
                        };
                        var result = await _growerService.AddAsync(model);

                        if (result)
                        {
                            return Ok(new { message = "Grower Information Saved" });
                        }
                        else
                        {
                            return BadRequest(new { message = "Invalid Record" });
                        }
                    }else
                    {
                        return BadRequest(new { message = "Grower with the CNIC Or Phone Number already Exist on this Location" });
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

        [HttpPut("updateGrower/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] GrowerDto growerDto)
        {
            try
            {
                var result = _growerService.Get(id);
                if (result == null)
                {
                    return NotFound(new { message = "Grower with the given id Not Found" });
                }
                else
                {
                    result.GrowerID = id;
                    result.GrowerCode = growerDto.GrowerCode;
                    result.Name = growerDto.Name;
                    result.FatherName = growerDto.FatherName;
                    result.CNIC = growerDto.CNIC;
                    result.Contact = growerDto.Contact;
                    result.MaxWeight = growerDto.MaxWeight;
                    result.Address = growerDto.Address;
                    result.LocationId = growerDto.LocationId;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.IsSync = false;
                    var updated = await _growerService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Grower Updated Successfully" });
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

        [HttpGet("deActivateGrower/{id:int}")]
        public async Task<IActionResult> DeActivateGrower(int id)
        {
            try
            {
                var result = _growerService.Get(id);
                if (result == null)
                {
                    return NotFound(new { message = "Grower with the given id Not Found" });
                }
                else
                {
                    result.DeActivate = true;
                    var updated = await _growerService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Grower DeActivate Successfully" });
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

        [HttpGet("activateGrower/{id:int}")]
        public async Task<IActionResult> ActivateGrower(int id)
        {
            try
            {
                var result = _growerService.Get(id);
                if (result == null)
                {
                    return NotFound(new { message = "Grower with the given id Not Found" });
                }
                else
                {
                    result.DeActivate = false;
                    var updated = await _growerService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Grower Activate Successfully" });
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
        [HttpDelete("deleteGrower/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _growerService.DeleteById(id);

                    return Ok(new { message = "Grower Deleted Successfully" });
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

        [HttpGet("getGrowerCode/{id:int}/{hubId:int}")]
        public async Task<IActionResult> GetGrowerCode(int id, int hubId)
        {
            try
            {
                string code = await GrowerCode(id, hubId);
                return Ok(new { growercode = code });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        private async Task<string> GrowerCode(int id, int hubId)
        {
            string growerCode = "";
            int code = 0;
            string year = GetCurrentFinacialYear(hubId);
            var location = _locationService.Get(id);
            var grower = await _growerService.GetLastGrower(id);
            if (grower != null)
            {
                string[] list = grower.GrowerCode.Split("-");
                if (list.Length == 3)
                {
                    code = Convert.ToInt32(list[2]);
                }
                else
                {
                    code = Convert.ToInt32(list[3]);
                }
                code += 1;
                string[] locationsplit = location.LocationCode.Split("-");
                growerCode = locationsplit[0] + locationsplit[1] + "-" + year + "-" + code.ToString().PadLeft(6, '0');
                return growerCode;
            }
            else
            {
                code += 1;
                string[] locationsplit = location.LocationCode.Split("-");
                growerCode = locationsplit[0] + locationsplit[1] + "-" + year + "-" + code.ToString().PadLeft(6, '0');
                return growerCode;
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
