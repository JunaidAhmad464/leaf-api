using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_DataModels.Setup;
using LPS_Dtos.Setup.CompanyDtos;
using LPS_Services.Setup;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanySignatoryController : ControllerBase
    {
        public readonly CompanySignatoryService _companySignatoryService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConfiguration _config;
        public CompanySignatoryController(CompanySignatoryService companySignatoryService, 
                IWebHostEnvironment hostingEnvironment, IConfiguration config)
        {
            _companySignatoryService = companySignatoryService;
            _hostingEnvironment = hostingEnvironment;
            _config = config;
        }
        [HttpGet("getallbycompany/{id:int}")]
        public IActionResult GetByCompany(int id)
        {
            List<CompanySignatoryDto> list = new List<CompanySignatoryDto>();
            try
            {
                var result = _companySignatoryService.GetAllByCompany(id).ToList();
                foreach (var item in result)
                {
                    CompanySignatoryDto dto = new CompanySignatoryDto
                    {
                        SignatoryId = item.SignatoryId,
                        Name = item.Name,
                        Designation = item.Designation,
                        ImageUrl = _config.GetSection("ImagePath:url").Value + "SignatoryImages/" + item.ImageUrl,
                        CompanyId = item.CompanyId,
                        CompanyName = item.Company.CompanyName,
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
        public async Task<IActionResult> Create([FromForm] IFormFile file, [FromForm] string signatory)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var data = JsonConvert.DeserializeObject<CompanySignatoryDto>(signatory);
                    var model = new CompanySignatory
                    {
                        Name = data.Name,
                        Designation = data.Designation,
                        ImageUrl = ProcessUploadSignatoryPicture(file, data.CompanyId),
                        CompanyId = data.CompanyId,
                        IsSync = false,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now
                    };
                    var result = await _companySignatoryService.AddAsync(model);

                    if (result)
                    {
                        return Ok(new { message = "Company Signatory Saved Successfully" });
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

        private string ProcessUploadSignatoryPicture(IFormFile file, int companyCode)
        {
            string UniqueFileName = null;
            if (file != null)
            {
                string Folder = Path.Combine(_hostingEnvironment.WebRootPath, "SignatoryImages");
                UniqueFileName = companyCode + "_" + DateTime.Now.ToString("dd-MMM-yyyy_HH-mm-ss") + "_" + file.FileName;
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
