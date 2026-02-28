using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_Context;
using LPS_DataModels.GLTManagement;
using LPS_Dtos.GLTManagement;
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
    public class PrizedLeafController : ControllerBase
    {
        private readonly LeafDbContext _context;
        private readonly WareHouseService _wareHouseService;

        public PrizedLeafController(LeafDbContext context, WareHouseService wareHouseService)
        {
            _context = context;
            _wareHouseService = wareHouseService;
        }

        [HttpGet("getPrizeLeafCode/{id:int}")]
        public async Task<IActionResult> GetPrizeLeafCode(int id)
        {
            try
            {
                string prizeleafCode = await PrizeLeafCode(id);
                return Ok(new { plcode = prizeleafCode });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }
        [HttpGet("getmaterialtypes")]
        public async Task<IActionResult> GetMaterialTypes()
        {
            try
            {
                var list = await _context.MaterialTypes.ToListAsync();
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }
        [HttpGet("getpackings")]
        public async Task<IActionResult> GetPackings()
        {
            try
            {
                var list = await _context.Packings.ToListAsync();
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        } 
        [HttpGet("getprizedgrades")]
        public async Task<IActionResult> GetPrizedGrades()
        {
            try
            {
                var list = await _context.PrizedGrades.ToListAsync();
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] PrizedLeafCreateDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var model = new PrizedLeafReceiving
                    {
                        PrizedLeafReceivingCode = await PrizeLeafCode(dto.ReceivedById),
                        ReceivedBy = dto.ReceivedBy,
                        ReceivedById = dto.ReceivedById,
                        ProcessOrderId = dto.ProcessOrderId,
                        IsSync = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now,
                        IsActive = true,
                        IsDeleted = false
                    };
                    await _context.PrizedLeafReceivings.AddAsync(model);
                    await _context.SaveChangesAsync();
                    List<PrizedLeafReceivingDetail> list = new List<PrizedLeafReceivingDetail>();
                    if (model.PrizedLeafReceivingId > 0)
                    {
                        foreach (var item in dto.PrizedLeafs)
                        {
                            var c = new PrizedLeafReceivingDetail
                            {
                                MaterialTypeId = item.MaterialTypeId,
                                PrizedGradeId = item.PrizedGradeId,
                                PackingId = item.PackingId,
                                Nos = item.Nos,
                                Weight = item.Weight,
                                PrizedLeafReceivingId = model.PrizedLeafReceivingId
                            };
                            list.Add(c);
                        }
                        var poissued = await _context.ProcessOrders.FirstOrDefaultAsync(x => x.ProcessOrderId == dto.ProcessOrderId);
                        if (poissued != null)
                        {
                            poissued.IsReceived = true;
                            poissued.IsSync = false;
                            _context.ProcessOrders.Update(poissued);
                        }
                        await _context.PrizedLeafReceivingDetails.AddRangeAsync(list);
                        await _context.SaveChangesAsync();
                        return Ok(new { message = model.PrizedLeafReceivingCode });
                    }
                    return BadRequest(new { message = "Invalid Record " });
                }
                return StatusCode(403, new { message = "Invalid Record" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }
        private async Task<string> PrizeLeafCode(int id)
        {
            try
            {
                string plrCode = "0";
                int code = 0;
                var location = _wareHouseService.Get(id);
                string[] locationsplit = location.WareHouseCode.Split("-");
                var year = DateTime.Now.ToString("yy");
                var plr = await _context.PrizedLeafReceivings
                                .OrderByDescending(x => x.PrizedLeafReceivingId)
                                .FirstOrDefaultAsync(x => x.ReceivedById == id);
                if (plr != null)
                {
                    string[] list = plr.PrizedLeafReceivingCode.Split("-");
                    code = Convert.ToInt32(list[3]);
                    code += 1;
                    plrCode = "PLR" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                    return plrCode;
                }
                code += 1;
                plrCode = "PLR" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                return plrCode;
            }
            catch (Exception ex)
            {
                throw ex;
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
