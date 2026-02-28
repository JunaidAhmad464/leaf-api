using LPS_Context;
using LPS_DataModels.Setup;
using LPS_Dtos.Setup.WareHouseDtos;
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

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class WareHouseController : ControllerBase
    {

        public readonly WareHouseService _WareHouseService;
        private readonly LeafDbContext _context;

        public WareHouseController(WareHouseService warehoueService, LeafDbContext context)
        {
            _WareHouseService = warehoueService;
            _context = context;
        }

        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            try
            {
                var wareHouse = _WareHouseService.Get(Id);
                if (wareHouse != null)
                {
                    WareHouseDto dto = new WareHouseDto
                    {
                        WareHouseId = wareHouse.WareHouseId,
                        Name = wareHouse.Name,
                        WareHouseCode = wareHouse.WareHouseCode,
                        ContactPerson = wareHouse.ContactPerson,
                        PhoneNumber = wareHouse.PhoneNumber,
                        Address = wareHouse.Address,
                        TypeId = wareHouse.TypeId,
                        GltId = wareHouse.GLTId
                    };
                    return Ok(dto);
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

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            List<WareHouseDto> wareHouseDto = new List<WareHouseDto>();
            try
            {
                var result = _WareHouseService.GetAll().ToList();
                foreach (var item in result)
                {
                    WareHouseDto dto = new WareHouseDto
                    {
                        WareHouseId = item.WareHouseId,
                        Name = item.Name,
                        WareHouseCode = item.WareHouseCode,
                        ContactPerson = item.ContactPerson,
                        PhoneNumber = item.PhoneNumber,
                        Address = item.Address,
                        TypeName = item.Type.Name
                    };
                    wareHouseDto.Add(dto);
                }
                return Ok(wareHouseDto);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        } 
        [HttpGet("getallbymain")]
        public IActionResult GetAllByMain()
        {
            List<WareHouseDto> wareHouseDto = new List<WareHouseDto>();
            try
            {
                var result = _WareHouseService.GetAllByMain().ToList();
                foreach (var item in result)
                {
                    WareHouseDto dto = new WareHouseDto
                    {
                        WareHouseId = item.WareHouseId,
                        Name = item.Name,
                        WareHouseCode = item.WareHouseCode,
                        ContactPerson = item.ContactPerson,
                        PhoneNumber = item.PhoneNumber,
                        Address = item.Address,
                        TypeName = item.Type.Name
                    };
                    wareHouseDto.Add(dto);
                }
                return Ok(wareHouseDto);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getallgltswarehouse")]
        public IActionResult GetAllGLTWarehouse()
        {
            List<WareHouseDto> wareHouseDto = new List<WareHouseDto>();
            try
            {
                var result = _WareHouseService.GetAllGLTWarehouse().ToList();
                foreach (var item in result)
                {
                    WareHouseDto dto = new WareHouseDto
                    {
                        WareHouseId = item.WareHouseId,
                        Name = item.Name,
                        WareHouseCode = item.WareHouseCode,
                        ContactPerson = item.ContactPerson,
                        PhoneNumber = item.PhoneNumber,
                        Address = item.Address,
                        TypeName = item.Type.Name
                    };
                    wareHouseDto.Add(dto);
                }
                return Ok(wareHouseDto);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getalltypes")]
        public IActionResult GetAllTypes()
        {
            try
            {
                var result = _WareHouseService.GetAllTypes().ToList();
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] WareHouseDto wareHouseDto)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var found = await _context.WareHouses.FirstOrDefaultAsync(
                        x => x.Name.ToLower().Trim() == wareHouseDto.Name.ToLower().Trim()
                        && x.IsActive == true && x.IsDeleted == false);
                    if (found == null)
                    {
                        var model = new WareHouse
                        {

                            Name = wareHouseDto.Name,
                            WareHouseCode = await WarehouseCode(),
                            ContactPerson = wareHouseDto.ContactPerson,
                            PhoneNumber = wareHouseDto.PhoneNumber,
                            Address = wareHouseDto.Address,
                            TypeId = wareHouseDto.TypeId,
                            GLTId = wareHouseDto.GltId,
                            IsSync = false,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now
                        };
                        var result = await _WareHouseService.AddWareHouseAsync(model);                   
                        if (result > 0)
                        {
                            var hub = new LocationHub
                            {
                                Type = "Ware House",
                                Label = model.Name,
                                LocationId = result,
                                IsSync = false
                            };
                            await _context.LocationHubs.AddAsync(hub);
                            await _context.SaveChangesAsync();
                            return Ok(new { message = "Ware House Information Saved" });
                        }
                        return BadRequest(new { message = "Invalid Record" });
                    }
                    return BadRequest(new { message = "Ware house with this name already exist" });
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

        [HttpPut("updateWareHouse/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] WareHouseDto wareHouseDto)
        {
            try
            {
                var found = await _context.WareHouses.FirstOrDefaultAsync(
                       x => x.Name.ToLower().Trim() == wareHouseDto.Name.ToLower().Trim()
                       && x.IsActive == true && x.IsDeleted == false && x.WareHouseId != id);
                if (found == null)
                {
                    var result = _WareHouseService.Get(id);
                    if (result == null)
                    {
                        return NotFound(new { message = "Ware House with the given id Not Found" });
                    }
                    result.WareHouseId = id;
                    result.Name = wareHouseDto.Name;
                    result.WareHouseCode = wareHouseDto.WareHouseCode;
                    result.ContactPerson = wareHouseDto.ContactPerson;
                    result.PhoneNumber = wareHouseDto.PhoneNumber;
                    result.Address = wareHouseDto.Address;
                    result.TypeId = wareHouseDto.TypeId;
                    result.GLTId = wareHouseDto.GltId;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.IsSync = false;
                    var updated = await _WareHouseService.UpdateAsync(result);
                    if (updated)
                    {
                        var hub = await _context.LocationHubs
                            .Where(x => x.LocationId == result.WareHouseId && x.Type == "Ware House").FirstOrDefaultAsync();
                        hub.Type = "Ware House";
                        hub.Label = result.Name;
                        hub.LocationId = result.WareHouseId;
                        hub.IsSync = false;
                        _context.LocationHubs.Update(hub);
                        await _context.SaveChangesAsync();
                        return Ok(new { message = "Ware House  Updated Successfully" });
                    }
                    return BadRequest(new { message = "Something Went Wrong" });
                }
                return BadRequest(new { message = "Ware house with this name already exist" });

            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpDelete("deleteWareHouse/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _WareHouseService.DeleteById(id);
                    var hub = await _context.LocationHubs
                        .Where(x => x.LocationId == id && x.Type == "Ware House").FirstOrDefaultAsync();
                    if (hub != null)
                    {
                        _context.LocationHubs.Remove(hub);
                        await _context.SaveChangesAsync();
                    }
                    return Ok(new { message = "Ware House Deleted Successfully" });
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

        [HttpGet("getWarehouseCode")]
        public async Task<IActionResult> GetWareHouseCode()
        {
            try
            {
                string code  = await WarehouseCode();
                return Ok(new { warehousecode = code });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        private async Task<string> WarehouseCode()
        {
            string warehouseCode = "0";
            int code = 0;
            var warehouse = await _WareHouseService.GetLastWareHouse();
            if (warehouse != null)
            {
                string[] list = warehouse.WareHouseCode.Split("-");
                code = Convert.ToInt32(list[1]);
                code += 1;
                warehouseCode = "WH" + "-" + code;
                return warehouseCode;
            }
            else
            {
                warehouseCode = "WH-1";
                return warehouseCode;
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
