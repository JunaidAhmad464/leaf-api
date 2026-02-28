using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_DataModels.Setup;
using LPS_Dtos.Setup.CompanyDtos;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        public readonly CompanyService _companyService;

        public readonly CompanySignatoryService _companySignatoryService;

        public CompanyController(CompanyService companyService, CompanySignatoryService companySignatoryService)
        {
            _companyService = companyService;
            _companySignatoryService = companySignatoryService;
        }

        
        [HttpGet("getbyid/{Id:int}")]
        public IActionResult GetByID(int Id)
        {
            var company = _companyService.Get(Id);
            if (company != null)
            {
                var model = new CompanyDto
                {
                    CompanyId = company.CompanyId,
                    CompanyCode = company.CompanyCode,
                    CompanyName = company.CompanyName,
                    CompanyPhone = company.CompanyPhone,
                    CompanyAddress = company.CompnayAddress,
                };
                return Ok(model);
            }
            else
            {
                return NotFound(new { message = "No Record Found" });
            }
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            List<CompanyDto> list = new List<CompanyDto>();
            try
            {
                var result = _companyService.GetAll().ToList();
                foreach (var item in result)
                {
                    CompanyDto dto = new CompanyDto
                    {
                        CompanyId = item.CompanyId,
                        CompanyName = item.CompanyName,
                        CompanyCode = item.CompanyCode,
                        CompanyPhone = item.CompanyPhone,
                        CompanyAddress = item.CompnayAddress

                    };
                    list.Add(dto);
                }
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CompanyDto company)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var model = new Company
                    {
                        CompanyCode = company.CompanyCode,
                        CompanyName = company.CompanyName,
                        CompanyPhone = company.CompanyPhone,
                        CompnayAddress = company.CompanyAddress,
                        IsSync = false,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now
                    };
                    var result = await _companyService.AddAsync(model);

                    if (result)
                    {
                        return Ok(new { message = "Company Saved Successfully" });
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

        [HttpPut("updateCompany/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CompanyDto company)
        {
            try
            {
                var result = _companyService.Get(id);
                if (result == null)
                {
                    return NotFound(new { message = "Company with the given id Not Found" });
                }
                else
                {
                    result.CompanyId = id;
                    result.CompanyCode = company.CompanyCode;
                    result.CompanyName = company.CompanyName;
                    result.CompanyPhone = company.CompanyPhone;
                    result.CompnayAddress = company.CompanyAddress;
                    result.UpdatedBy = GetLoggedUserId();
                    result.UpdatedOn = DateTime.Now;
                    result.IsSync = false;
                    var updated = await _companyService.UpdateAsync(result);
                    if (updated)
                    {
                        return Ok(new { message = "Company Updated Successfully" });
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

        [HttpDelete("deleteCompany/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var companySignatory = await _companySignatoryService.GetByCompany(id);
                    if (companySignatory == null)
                    {
                        var result = await _companyService.DeleteById(id);

                        return Ok(new { message = "Company Deleted Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { message = "You Can Not Delete Company Because Company Signatory Of this Company Exists" });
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
        [HttpGet("getCompanyCode")]
        public async Task<IActionResult> GetCompanyCode()
        {
            try
            {
                string companyCode = "0";
                int code = 0;
                var company = await _companyService.GetLastCompany();
                if (company != null)
                {
                    string[] list = company.CompanyCode.Split("-");
                    code = Convert.ToInt32(list[1]);
                    if (code < 10)
                    {
                        if (code == 9)
                        {
                            code += 1;
                            companyCode = "COMP-" + "0" + code;
                        }else
                        {
                            code += 1;
                            companyCode = "COMP-" + "00" + code;
                        }
                    }
                    else if (code < 100)
                    {
                        if (code == 99)
                        {
                            code += 1;
                            companyCode = "COMP-" + code;
                        }else
                        {
                            code += 1;
                            companyCode = "COMP-" + "0" + code;
                        }                      
                    }
                    else
                    {
                        code += 1;
                        companyCode = "COMP-" + code;
                    }
                    return Ok(new { companycode = companyCode });
                }
                else
                {
                    companyCode = "COMP-001";
                    return Ok(new { companycode = companyCode });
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
