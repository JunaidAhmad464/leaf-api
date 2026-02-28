using LPS_DataModels.Setup;
using LPS_Dtos.Common;
using LPS_Dtos.Setup.BankDtos;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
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
    [ApiController]
    [Route("api/[controller]")]
    public class BankController : ControllerBase
    {
        public readonly BankService _bankService;
        public BankController(BankService bankService)
        {
            _bankService = bankService;
        }


        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            Bank bank;

            bank = _bankService.Get(Id);
            if (bank != null)
            {
                return Ok(bank);
            }
            else
            {
                return NotFound(new { message = "No Record Found" });
            }
        }

        [HttpPost("checkduplicate")]
        public async  Task<IActionResult> CheckDuplicate([FromBody] DuplicateName data)
        {
            try
            {
                var bank = await _bankService.CheckDuplicate(data.id, data.Name);
                if (bank != null)
                {
                    return BadRequest(new { message = "Bank with this name already exist" });
                }
                return Ok();
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something went wrong" });
            }
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            List<BankDto> bankDto = new List<BankDto>();
            try
            {
                var result = _bankService.GetAll().ToList();
                foreach (var item in result)
                {
                    BankDto dto = new BankDto
                    {
                        BankID = item.BankID,
                        BankName = item.BankName,
                        Description = item.Description
                    };
                    bankDto.Add(dto);
                }
                return Ok(bankDto);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] BankDto bankdto)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var model = new Bank
                    {
                        BankName = bankdto.BankName,
                        Description = bankdto.Description,
                        IsSync = false,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now
                    };
                    var result = await _bankService.AddAsync(model);

                    if (result)
                    {
                        return Ok(new { message = "Bank Information Saved" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Invalid Record" });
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

        [HttpPut("updateBank/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] BankDto bankdto)
        {
            try
            {
                var result = _bankService.Get(id);
                if (result == null)
                {
                    return NotFound(new { message = "Bank with the given id Not Found" });
                }
                else
                {
                    result.BankID = id;
                    result.BankName = bankdto.BankName;
                    result.Description = bankdto.Description;
                    result.IsSync = false;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    var updated = await _bankService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Bank Updated Successfully" });
                    }
                    else
                    {
                        return NotFound(new { message = "No Record Found" });
                    }
                }
            }
            catch (Exception)
            {

                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpDelete("deleteBank/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _bankService.DeleteById(id);

                    return Ok(new { message = "Bank Deleted Successfully" });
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



        public int GetLoggedUserId()
        {
            if (!User.Identity.IsAuthenticated)
                throw new AuthenticationException();

            string userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;

            return int.Parse(userId);
        }
    }
}
