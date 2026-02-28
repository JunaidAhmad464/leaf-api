using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_Context;
using LPS_DataModels.Setup;
using LPS_Dtos.Setup.CashierDtos;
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
    public class CashierController : ControllerBase
    {
        public readonly CashierService _cashierService;
        private readonly LeafDbContext _context;
        public CashierController(CashierService cashierService, LeafDbContext context)
        {
            _cashierService = cashierService;
            _context = context;
        }


        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            Cashier cashier;
            cashier = _cashierService.Get(Id);
            if (cashier != null)
            {
                return Ok(cashier);
            }
            else
            {
                return NotFound(new { message = "No Record Found" });
            }
        }
        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            try
            {
                var result = _cashierService.GetAll().ToList();
                var list = result.Select(x => new CashierDto
                {
                    Id = x.Id,
                    CashierCode = x.CashierCode,
                    CashierName = x.CashierName
                }).ToList();
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getCashierCode")]
        public async Task<IActionResult> GetCashierCode()
        {
            try
            {
                string code = await CashierCode();
                return Ok(new { cashiercode = code });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }


        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CashierDto dto)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var model = new Cashier
                    {
                        CashierCode = await CashierCode(),
                        CashierName = dto.CashierName,
                        IsSync = false,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now
                    };
                    var result = await _cashierService.AddAsync(model);

                    if (result)
                    {
                        return Ok(new { message = "Cashier Saved Successfully" });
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

        [HttpPut("updateCashier/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CashierDto dto)
        {
            try
            {
                var result = _cashierService.Get(id);
                if (result == null)
                {
                    return NotFound(new { message = "Cashier with the given id Not Found" });
                }
                else
                {
                    result.Id = id;
                    result.CashierCode = dto.CashierCode;
                    result.CashierName = dto.CashierName;
                    result.IsSync = false;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    var updated = await _cashierService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Cashier Updated Successfully" });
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

        [HttpDelete("deleteCashier/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var isExist = await _context.BaleRegisterationVouchers
                        .FirstOrDefaultAsync(x => x.CashierId == id);
                    if (isExist == null)
                    {
                        var result = await _cashierService.DeleteById(id);
                        return Ok(new { message = "Cashier Deleted Successfully" });
                    }
                    return BadRequest(new { message = "Cashier Cannot be Delete Because , He is exist in Voucher Tables" });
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

        private async Task<string> CashierCode()
        {
            string cashierCode = "0";
            int code = 0;
            var cashier = await _cashierService.GetLastCashier();
            if (cashier != null)
            {
                string[] list = cashier.CashierCode.Split("-");
                code = Convert.ToInt32(list[1]);
                code += 1;
                cashierCode = "CA" + "-" + code;
                return cashierCode;
            }
            else
            {
                cashierCode = "CA-1";
                return cashierCode;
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
