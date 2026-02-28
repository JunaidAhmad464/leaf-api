using LPS_DataModels.Setup;
using LPS_Dtos.Common;
using LPS_Dtos.Setup.AccountDtos;
using LPS_Dtos.Setup.BankDtos;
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
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        public readonly AccountService _AccountService;
        public AccountController(AccountService accountService)
        {
            _AccountService = accountService;
        }


        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            BankAccount bankAccount;

            bankAccount = _AccountService.Get(Id);
            if (bankAccount != null)
            {
                var model = new AccountDto
                {
                    AccountID = bankAccount.AccountID,
                    BranchID = bankAccount.BranchID,
                    BankID = bankAccount.BankID,
                    AccountNumber = bankAccount.AccountNumber,
                    AccountStartDate = bankAccount.AccountStartDate,
                };
                return Ok(model);
            }
            else
            {
                return NotFound(new { message = "No Record Found" });
            }
        }

        [HttpPost("checkduplicate")]
        public async Task<IActionResult> CheckDuplicate([FromBody] DuplicateName data)
        {
            try
            {
                var account = await _AccountService.CheckDuplicate(data.id, data.Name);
                if (account != null)
                {
                    return BadRequest(new { message = "Account with this Number already exist" });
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
            List<AccountDto> accountDto = new List<AccountDto>();
            try
            {
                var result = _AccountService.GetAll().ToList();
                foreach (var item in result)
                {
                    AccountDto dto = new AccountDto
                    {
                        AccountID = item.AccountID,
                        AccountNumber = item.AccountNumber,
                        AccountStartDate = item.AccountStartDate,
                        BranchName = item.BankBranch.BranchName,
                        BankName = item.Bank.BankName,
                        BankID = item.BankID,
                        BranchID = item.BranchID
                    };
                    accountDto.Add(dto);
                }
                return Ok(accountDto);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpGet("getAccountsByBranch/{Id:int}")]
        public IActionResult GetAccountsByBranch(int Id)
        {
            List<AccountByBrachDto> list = new List<AccountByBrachDto>();
            var accounts= _AccountService.GetAccountByBranch(Id);
            if (accounts.Count() > 0)
            {                
                foreach (var item in accounts)
                {
                    AccountByBrachDto dto = new AccountByBrachDto
                    {
                        AccountID = item.AccountID,
                        AccountNumber = item.AccountNumber,
                    };
                    list.Add(dto);
                }
                return Ok(list);
            }
            else
            {
                return Ok(list);
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] AddOrUpdateAccountDto account)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var model = new BankAccount
                    {
                        AccountNumber = account.AccountNumber,
                        AccountStartDate = account.AccountStartDate,
                        BankID = account.BankID,
                        BranchID = account.BranchID,
                        IsSync = false,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now
                    };
                    var result = await _AccountService.AddAsync(model);

                    if (result)
                    {
                        return Ok(new { message = "Account Information Saved" });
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

        [HttpPut("updateAccount/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AddOrUpdateAccountDto account)
        {
            try
            {
                var result = _AccountService.Get(id);
                if (result == null)
                {
                    return NotFound(new { message = "Account with the given id Not Found" });
                }
                else
                {
                    result.AccountID = id;
                    result.BankID = account.BankID;
                    result.BranchID = account.BranchID;
                    result.AccountNumber = account.AccountNumber;
                    result.AccountStartDate = account.AccountStartDate;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.IsSync = false;
                    var updated = await _AccountService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Account Updated Successfully" });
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

        [HttpDelete("deleteAccount/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _AccountService.DeleteById(id);

                    return Ok(new { message = "Account Deleted Successfully" });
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
