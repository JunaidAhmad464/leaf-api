using LPS_Context;
using LPS_DataModels.Setup;
using LPS_Dtos.Common;
using LPS_Dtos.Setup.BranchDtos;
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

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    [Route("api/[controller]")]
    public class BranchController : ControllerBase
    {
        private readonly BranchService _branchService;
        private readonly AccountService _accountService;


        public BranchController(BranchService branchService, AccountService accountService)
        {
            _branchService = branchService;
            _accountService = accountService;
        }
        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            BankBranch bankBranch;

            bankBranch = _branchService.Get(Id);
            if (bankBranch != null)
            {
                var model = new BranchDtos
                {
                    BranchID = bankBranch.BranchID,
                    BranchName = bankBranch.BranchName,
                    BankID = bankBranch.BankID,
                    BranchManager = bankBranch.BranchManager,
                    Phone = bankBranch.Phone,
                    Address = bankBranch.Address,
                    ContactPerson = bankBranch.ContactPerson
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
                var branch = await _branchService.CheckDuplicate(data.id, data.Name);
                if (branch != null)
                {
                    return BadRequest(new { message = "Branch with this name already exist" });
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
            List<BranchDtos> branchDtos = new List<BranchDtos>();
            try
            {
                var result = _branchService.GetAll().ToList();
                foreach (var item in result)
                {
                    BranchDtos dto = new BranchDtos
                    {
                        BranchID = item.BranchID,
                        BranchName = item.BranchName,
                        BankID = item.BankID,
                        BranchManager = item.BranchManager,
                        BankName = item.Bank.BankName,
                        Phone = item.Phone,
                        Address = item.Address,
                        ContactPerson = item.ContactPerson
                    };
                    branchDtos.Add(dto);
                }
                return Ok(branchDtos);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpGet("getBranchsByBank/{Id:int}")]
        public IActionResult GetBranchesByBank(int Id)
        {
            List<BankBranchDto> list = new List<BankBranchDto>();
            var bankBranchs = _branchService.GetBankBranches(Id);
            if (bankBranchs.Count() > 0)
            {
                foreach (var item in bankBranchs)
                {
                    BankBranchDto dto = new BankBranchDto
                    {
                        BranchID = item.BranchID,
                        BranchName = item.BranchName,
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
        public async Task<IActionResult> Create([FromBody] AddOrUpdateBranchDto branch)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var model = new BankBranch
                    {
                        BranchName = branch.BranchName,
                        BranchManager = branch.BranchManager,
                        BankID = branch.BankID,
                        Address = branch.Address,
                        Phone = branch.Phone,
                        ContactPerson = branch.ContactPerson,
                        IsSync = false,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now
                    };
                    var result = await _branchService.AddAsync(model);

                    if (result)
                    {
                        return Ok(new { message = "Branch Information Saved" });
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

        [HttpPut("updateBranch/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AddOrUpdateBranchDto branch)
        {
            try
            {
                var result = _branchService.Get(id);
                if (result == null)
                {
                    return NotFound(new { message = "Branch with the given id Not Found" });
                }
                else
                {
                    result.BranchID = id;
                    result.BankID = branch.BankID;
                    result.BranchName = branch.BranchName;
                    result.BranchManager = branch.BranchManager;
                    result.Phone = branch.Phone;
                    result.Address = branch.Address;
                    result.ContactPerson = branch.ContactPerson;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.IsSync = false;
                    var updated = await _branchService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Branch Updated Successfully" });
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

        [HttpDelete("deleteBranch/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var check = await _accountService.GetbyBranch(id);

                    if (check != null)
                    {
                        var result = await _branchService.DeleteById(id);
                        return Ok(new { message = "Branch Deleted Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "Record Not Found" });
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

        public int GetLoggedUserId()
        {
            if (!User.Identity.IsAuthenticated)
                throw new AuthenticationException();

            string userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;

            return int.Parse(userId);
        }

    }
}
