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
    public class PrizedLeafDispatchController : ControllerBase
    {
        private readonly LeafDbContext _context;
        private readonly WareHouseService _wareHouseService;
        public PrizedLeafDispatchController(LeafDbContext context, WareHouseService wareHouseService)
        {
            _context = context;
            _wareHouseService = wareHouseService;
        }

        [HttpGet("getPrizeLeafDispatchCode/{id:int}")]
        public async Task<IActionResult> GetPrizeLeafDispatchCode(int id)
        {
            try
            {
                string pldCode = await PrizeLeafDispatchCode(id);
                return Ok(new { pldcode = pldCode });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("checkStockInGLT")]
        public async Task<IActionResult> CheckStockInGLT([FromBody] CheckStockDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var inStock = await _context.PrizedLeafReceivingDetails
                                .Include(x => x.PrizedLeafReceiving)
                                .Where(x => x.MaterialTypeId == dto.MaterialTypeId
                                && x.PrizedGradeId == dto.PrizedGradeId 
                                && x.PackingId == dto.PackingId 
                                && x.PrizedLeafReceiving.ReceivedById == dto.LocationId)
                                .ToListAsync();
                    if (inStock.Count > 0)
                    {
                        var dispatched = await _context.PrizedLeafDispatchDetails
                               .Include(x => x.PrizedLeafDispatch)
                               .Where(x => x.MaterialTypeId == dto.MaterialTypeId
                               && x.PrizedGradeId == dto.PrizedGradeId
                               && x.PackingId == dto.PackingId
                               && x.PrizedLeafDispatch.DispatchFromId == dto.LocationId)
                               .ToListAsync();
                        int nos = inStock.Sum(x => x.Nos);
                        decimal weight = inStock.Sum(x => x.Weight);
                        int disNos = 0;
                        decimal disweight = 0;
                        if (dispatched.Count > 0)
                        {
                            disNos= dispatched.Sum(x => x.Nos);
                            disweight= dispatched.Sum(x => x.Weight);
                        }                        
                        int NosDifference = nos - disNos;
                        decimal WeightDifference = weight - disweight;
                        if (dto.Nos > NosDifference || dto.Weight > WeightDifference)
                        {
                            return BadRequest(new { message = "Exceeding weight or Nos from Stock You have" });
                        }
                        return Ok();

                    }
                    return BadRequest(new { message = "Stock Not Available" });
                }
                return BadRequest(new { message = "Something went Wrong" });                
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] PrizedLeafDispatchCreateDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var model = new PrizedLeafDispatch
                    {
                        PrizedLeafDispatchCode = await PrizeLeafDispatchCode(dto.DispatchFromId),
                        ReceiveIn = dto.ReceiveIn,
                        ReceiveInId = dto.ReceiveInId,
                        DispatchDate = dto.DispatchDate,
                        DispatchFrom = dto.DispatchFrom,
                        DispatchFromId = dto.DispatchFromId,
                        TSANumber = dto.TsaNumber,
                        TruckNumber = dto.TruckNumber,
                        DriverCNIC = dto.DriverCNIC,
                        IsSync = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now,
                        IsActive = true,
                        IsDeleted = false
                    };
                    await _context.PrizedLeafDispatches.AddAsync(model);
                    await _context.SaveChangesAsync();
                    List<PrizedLeafDispatchDetail> list = new List<PrizedLeafDispatchDetail>();
                    if (model.PrizedLeafDispatchId > 0)
                    {
                        foreach (var item in dto.PrizedLeafs)
                        {
                            var c = new PrizedLeafDispatchDetail
                            {
                                MaterialTypeId = item.MaterialTypeId,
                                PrizedGradeId = item.PrizedGradeId,
                                PackingId = item.PackingId,
                                Nos = item.Nos,
                                Weight = item.Weight,
                                PrizedLeafDispatchId = model.PrizedLeafDispatchId
                            };
                            list.Add(c);
                        }
                        await _context.PrizedLeafDispatchDetails.AddRangeAsync(list);
                        await _context.SaveChangesAsync();
                        return Ok(new { message = model.PrizedLeafDispatchCode });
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
        private async Task<string> PrizeLeafDispatchCode(int id)
        {
            try
            {
                string pldCode = "0";
                int code = 0;
                var location = _wareHouseService.Get(id);
                string[] locationsplit = location.WareHouseCode.Split("-");
                var year = GetCurrentFinacialYear();
                var pld = await _context.PrizedLeafDispatches
                                .OrderByDescending(x => x.PrizedLeafDispatchId)
                                .FirstOrDefaultAsync(x => x.DispatchFromId == id);
                if (pld != null)
                {
                    string[] list = pld.PrizedLeafDispatchCode.Split("-");
                    if (list.Length == 4)
                    {
                        code = Convert.ToInt32(list[3]);
                    }
                    else
                    {
                        code = Convert.ToInt32(list[4]);
                    }
                    code += 1;
                    pldCode = "PLD" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                    return pldCode;
                }
                code += 1;
                pldCode = "PLD" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                return pldCode;
            }
            catch (Exception ex)
            {
                throw ex;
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
