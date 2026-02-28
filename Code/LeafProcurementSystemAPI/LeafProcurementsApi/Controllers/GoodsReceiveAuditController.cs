using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_Context;
using LPS_DataModels.AuditManagement;
using LPS_Dtos.AuditManagement;
using LPS_Services.AuditManagement;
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
    public class GoodsReceiveAuditController : ControllerBase
    {
        private readonly LeafDbContext _context;
        private readonly WareHouseService _wareHouseService;
        private readonly GoodsReceiveAuditService _goodsReceiveAuditService;

        public GoodsReceiveAuditController(LeafDbContext context, WareHouseService wareHouseService, GoodsReceiveAuditService goodsReceiveAuditService)
        {
            _context = context;
            _wareHouseService = wareHouseService;
            _goodsReceiveAuditService = goodsReceiveAuditService;
        }


        [HttpGet("getGoodsReceiveAuditCode/{id:int}")]
        public async Task<IActionResult> GetGoodsReceiveAuditCode(int id)
        {
            try
            {
                string graCode = await GRACode(id);
                return Ok(new { gracode = graCode });

            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("getAllGoodsAudits")]
        public async Task<IActionResult> GetAllGoodsAudits([FromBody] SearchAuditDto instance)
        {
            try
            {
                var result = _context.GoodsReceiveAudits.Include(x => x.GTN).Where(x => x.GoodsReceiveAuditDate >= instance.FromDate
                              && x.GoodsReceiveAuditDate <= instance.ToDate && x.CurrentLocationId == instance.LocationId && x.IsReversed == false
                              && x.IsDeleted == false && x.IsActive == true).Select(x => new AllGoodsAuditDto
                              {
                                  auditId = x.GoodsReceiveAuditId,
                                  goodAuditCode = x.GoodsReceiveAuditCode,
                                  auditDate = x.GoodsReceiveAuditDate,
                                  dispatchLocation = x.FromLocation,
                                  recieveLocation = x.CurrentLocation,
                                  physicalCount = x.TotalPhysicalCount,
                                  dispatchedBales = x.TotalBalesDispatch,
                                  gtnCode = x.GTN.GTNCode
                              }).ToList();
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpGet("reverseGoodAudit/{id:int}")]
        public async Task<IActionResult> ReverseGoodAudit(int id)
        {
            try
            {
                var goodAudit = _context.GoodsReceiveAudits.Where(x => x.GoodsReceiveAuditId == id).FirstOrDefault();
                if (goodAudit == null)
                {
                    return BadRequest(new { message = "Good Receive Audit not found. " });
                }
                goodAudit.IsReversed = true;
                _context.GoodsReceiveAudits.Update(goodAudit);
                var gtn = _context.GTNs.Where(x => x.GTNId == goodAudit.GTNId).FirstOrDefault();
                gtn.IsAudited = false;
                _context.GTNs.Update(gtn);
                _context.SaveChanges();
                return Ok(new { message = "Reversed Successfully." });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] GoodsReceiveAuditCreateDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var model = new GoodsReceiveAudit
                    {
                        GoodsReceiveAuditCode = await GRACode(dto.CurrentLocationId),
                        GoodsReceiveAuditDate = dto.GraDate,
                        FromLocation = dto.FromLocation,
                        FromLocationId = dto.FromLocationId,
                        CurrentLocation = dto.CurrentLocation,
                        CurrentLocationId = dto.CurrentLocationId,
                        GTNId = dto.GtnId,
                        TotalBalesDispatch = dto.TotalDisPatchBales,
                        TotalPhysicalCount = dto.TotalPhysicalCount,
                        IsSync = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now,
                        IsActive = true,
                        IsDeleted = false
                    };
                    var id = await _goodsReceiveAuditService.AddAuditAsync(model);
                    List<GoodsReceiveAuditDetail> list = new List<GoodsReceiveAuditDetail>();
                    if (id > 0)
                    {
                        foreach (var item in dto.ScannedBarCodes)
                        {
                            var c = new GoodsReceiveAuditDetail
                            {
                                BarCode = item.BaleBarCode,
                                GoodsReceiveAuditId = id,
                                ReWeightment = item.BaleReweightment,
                                WeightDifference = item.Difference,
                                Comment = item.Comment
                            };
                            list.Add(c);
                        }
                        await _context.GoodsReceiveAuditDetails.AddRangeAsync(list);
                        await _context.SaveChangesAsync();

                        var gtn = await _context.GTNs.FindAsync(dto.GtnId);
                        if (gtn != null)
                        {
                            gtn.IsAudited = true;
                            _context.GTNs.Update(gtn);
                            await _context.SaveChangesAsync();
                        }

                        return Ok(new { message = model.GoodsReceiveAuditCode });
                    }
                    else
                    {
                        return BadRequest(new { message = "Invalid Record " });
                    }
                }
                else
                {
                    return StatusCode(403, new { message = "Invalid Record" });
                }
            }
            catch (Exception ex)
            {

                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        private async Task<string> GRACode(int id)
        {
            try
            {
                string grnCode = "0";
                int code = 0;
                var location = _wareHouseService.Get(id);
                var year = GetCurrentFinacialYear();
                var grn = await _context.GoodsReceiveAudits
                                .OrderByDescending(x => x.GoodsReceiveAuditId)
                                .FirstOrDefaultAsync();
                if (grn != null)
                {
                    string[] list = grn.GoodsReceiveAuditCode.Split("-");
                    if (list.Length == 4)
                    {
                        code = Convert.ToInt32(list[3]);
                    }
                    else
                    {
                        code = Convert.ToInt32(list[4]);
                    }
                    code += 1;
                    string[] locationsplit = location.WareHouseCode.Split("-");
                    grnCode = "GRA" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                    return grnCode;
                }
                else
                {
                    code += 1;
                    string[] locationsplit = location.WareHouseCode.Split("-");
                    grnCode = "GRA" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                    return grnCode;
                }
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
