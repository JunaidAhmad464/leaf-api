using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Security.Claims;
using System.Threading.Tasks;
using LPS_Context;
using LPS_DataModels.GLTManagement;
using LPS_DataModels.Procurement;
using LPS_DataModels.WareHouseMgt;
using LPS_Dtos.GLTManagement;
using LPS_Dtos.Procurement.BaleRegistrationBarCodeDtos;
using LPS_Dtos.warehouse;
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
    public class ProcessOrderController : ControllerBase
    {
        private readonly LeafDbContext _context;
        private readonly GLTService _gLTService;

        public ProcessOrderController(LeafDbContext context, GLTService gLTService)
        {
            _context = context;
            _gLTService = gLTService;
        }
        [HttpPost("barCodeExist")]
        public async Task<IActionResult> BarCodeExist([FromBody] BarCodeExistDto dto)
        {
            try
            {
                var barcode = await _context.GRNDetails
                            .FirstOrDefaultAsync(x => x.BarCode == dto.BarCode
                             && x.IsIssued == false);

                var barcodeIssued = await _context.GRNDetails
                            .FirstOrDefaultAsync(x => x.BarCode == dto.BarCode
                             && x.IsIssued == true);
                string message = "";
                if (barcode != null)
                {
                    var isReturned = await _context.BaleRegistrationBarCodes
                        .Include(x => x.BaleRegistration)
                        .FirstOrDefaultAsync(x => x.BaleBarcode == barcode.BarCode);
                    if (isReturned.Status == "Returned")
                    {
                        return BadRequest(new { message = "Bale Has been returned to Depot. That's why you cannot Issue this Bale" });
                    }
                    return Ok(new
                    {
                        BarCode = isReturned.BaleBarcode,
                        Grade = isReturned.Grade,
                        Weight = isReturned.Weight,
                        LocationId = isReturned.BaleRegistration.LocationId
                    });
                }
                if (barcode == null && barcodeIssued != null)
                {
                    var data = _context.GreenLeafIssueDetails.Include(x => x.GreenLeafIssue).FirstOrDefault(x => x.BarCode == dto.BarCode);
                    var poNumber = _context.ProcessOrders.FirstOrDefault(x => x.ProcessOrderId == data.GreenLeafIssue.ProcessOrderId);
                    message = "Bale Processed with PO Number: " + poNumber.ProcessOrderCode;
                }
                else
                {
                    message = "Bar Code Not In Stock yet!";
                }
                return BadRequest(new { message = message });

            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpGet("getProcessOrderCode/{id:int}")]
        public async Task<IActionResult> GetProcessOrderCode(int id)
        {
            try
            {
                string processorderCode = await ProcessOrderCode(id);
                return Ok(new { pocode = processorderCode });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }
        [HttpGet("getGreenLeafIssueCode/{id:int}")]
        public async Task<IActionResult> GetGreenLeafIssueCode(int id)
        {
            try
            {
                string gliCode = await GreenLeafIssueCode(id);
                return Ok(new { glicode = gliCode });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("getall")]
        public async Task<IActionResult> GetAll([FromBody] GTNSearchDto dto)
        {
            try
            {
                if (dto.LocationId > 0)
                {
                    var list = await _context.ProcessOrders
                                .Include(x => x.Shift)
                                .Include(x => x.GLT)
                                .Where(x => x.GLTId == dto.LocationId && x.IsActive == true && x.IsDeleted == false
                                && x.ProductionDate >= dto.FromDate && x.ProductionDate <= dto.ToDate && x.Status.ToLower().Trim() != "Closed".ToLower().Trim())
                                .Select(x => new ProcessOrderListDto
                                {
                                    ProcessOrderId = x.ProcessOrderId,
                                    ProcessOrderCode = x.ProcessOrderCode,
                                    ProductionDate = x.ProductionDate,
                                    GreenInput = x.GreenInput,
                                    LaminaOutPut = x.LaminaOutPut,
                                    StemOutPut = x.StemOutPut,
                                    ByProductOutPut = x.ByProductOutPut,
                                    Status = x.Status,
                                    Shift = x.Shift.ShiftLabel,
                                    GLT = x.GLT.Name,
                                   ProductionType = x.ProductionType
                                }).ToListAsync();
                
                    return Ok(list);
                }
                var list1 = await _context.ProcessOrders
                               .Include(x => x.Shift)
                               .Include(x => x.GLT)
                               .Where(x => x.IsActive == true && x.IsDeleted == false
                                && x.ProductionDate >= dto.FromDate && x.ProductionDate <= dto.ToDate && x.Status.ToLower().Trim() != "Closed".ToLower().Trim())
                               .Select(x => new ProcessOrderListDto
                               {
                                   ProcessOrderId = x.ProcessOrderId,
                                   ProcessOrderCode = x.ProcessOrderCode,
                                   ProductionDate = x.ProductionDate,
                                   GreenInput = x.GreenInput,
                                   LaminaOutPut = x.LaminaOutPut,
                                   StemOutPut = x.StemOutPut,
                                   ByProductOutPut = x.ByProductOutPut,
                                   Status = x.Status,
                                   Shift = x.Shift.ShiftLabel,
                                   GLT = x.GLT.Name,
                                   ProductionType = x.ProductionType
                               }).ToListAsync();

                return Ok(list1);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getallforclosing/{id:int}")]
        public async Task<IActionResult> GetAllForClosing(int id)
        {
            try
            {
                if (id > 0)
                {
                    var list = await _context.ProcessOrders
                                .Include(x => x.Shift)
                                .Include(x => x.GLT)
                                .Where(x => x.GLTId == id && x.IsActive == true && x.IsDeleted == false
                                && x.Status != "Closed")
                                .Select(x => new 
                                {
                                    ProcessOrderId = x.ProcessOrderId,
                                    ProcessOrderCode = x.ProcessOrderCode,
                                    ProductionDate = x.ProductionDate,
                                    Shift = x.Shift.ShiftLabel,
                                    GLT = x.GLT.Name
                                }).ToListAsync();

                    return Ok(list);
                }
                var list1 = await _context.ProcessOrders
                               .Include(x => x.Shift)
                               .Include(x => x.GLT)
                               .Where(x => x.IsActive == true && x.IsDeleted == false && x.Status != "Closed")
                               .Select(x => new
                               {
                                   ProcessOrderId = x.ProcessOrderId,
                                   ProcessOrderCode = x.ProcessOrderCode,
                                   ProductionDate = x.ProductionDate,
                                   Shift = x.Shift.ShiftLabel,
                                   GLT = x.GLT.Name
                               }).ToListAsync();

                return Ok(list1);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("closeprocessorder/{id:int}")]
        public async Task<IActionResult> CloseProcessOrder(int id)
        {
            try
            {
                var found = await _context.ProcessOrders
                    .FirstOrDefaultAsync(x => x.ProcessOrderId == id && x.Status == "InProcess");
                if (found != null)
                {
                    found.Status = "Closed";
                    found.IsSync = false;
                    _context.ProcessOrders.Update(found);
                    await _context.SaveChangesAsync();
                    return Ok(new { message = "Process Order Closed Successfully" });
                }
                return BadRequest(new { message = "Process Order Cannot be Close Or have been Closed" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        } 
        [HttpGet("getProcessOrderClosingState/{id:int}")]
        public async Task<IActionResult> GetProcessOrderClosingState(int id)
        {
            try
            {
                var found = await _context.ProcessOrders.FirstOrDefaultAsync(x => x.ProcessOrderId == id);
                if (found != null)
                {
                    var model = new ProcessOrderCloseDto();
                    model.ProcessOrderId = found.ProcessOrderId;
                    model.GreenLeafIssuedPlan = found.GreenInput;
                    model.LaminaPlan = found.LaminaOutPut;
                    model.StemPlan = found.StemOutPut;
                    var greenleafissued = await _context.GreenLeafIssues
                                        .Include(x => x.GreenLeafIssueDetails)
                                        .Where(x => x.ProcessOrderId == found.ProcessOrderId)
                                        .Select(x => new
                                        {
                                            totalweight = x.GreenLeafIssueDetails.Sum(x => x.ReWeight)
                                        }).FirstOrDefaultAsync();
                    var prizedleaf = await _context.PrizedLeafReceivingDetails
                                    .Include(x => x.PrizedLeafReceiving)
                                    .Include(x => x.MaterialType)
                                    .Where(x => x.PrizedLeafReceiving.ProcessOrderId == found.ProcessOrderId)
                                    .ToListAsync();
                    model.GreenLeafIssuedActual = greenleafissued != null ? greenleafissued.totalweight : 0; //prizedleaf.Count() > 0 ? prizedleaf.Sum(x => x.Weight) : 0;
                    model.LaminaActual = prizedleaf.Count() > 0 ? prizedleaf.Where(x => x.MaterialType.Label == "Lamina").Sum(x => x.Weight) : 0;
                    model.StemActual = prizedleaf.Count() > 0 ? prizedleaf.Where(x => x.MaterialType.Label == "Stem").Sum(x => x.Weight) : 0;
                    model.IssuedVariance = model.GreenLeafIssuedActual - model.GreenLeafIssuedPlan;
                    model.LaminaVariance = model.LaminaActual - model.LaminaPlan;
                    model.StemVariance = model.StemActual - model.StemPlan;
                    model.IssuedPercentage = Math.Round(((model.IssuedVariance /
                        (model.GreenLeafIssuedPlan > 0 ? model.GreenLeafIssuedPlan : 1)) * 100), 2);
                    model.LaminaPercentage = Math.Round(((model.LaminaVariance /
                        (model.LaminaPlan > 0 ? model.LaminaPlan : 1)) * 100),2);
                    model.StemPercetage =Math.Round(((model.StemVariance /
                        (model.StemPlan > 0 ? model.StemPlan : 1)) * 100), 2);
                    return Ok(model);
                }
                return NotFound(new { message = "Process Order with the give Id Not Found" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getProcessOrderByWarehouse/{id:int}")]
        public async Task<IActionResult> GetProcessOrderByWarehouse(int id)
        {
            try
            {
                var list = await _context.ProcessOrders
                                     .Include(x => x.Shift)
                                     .Include(x => x.GLT)
                                     .Where(x => x.GLTId == id &&
                                     x.IsActive == true && x.IsDeleted == false
                                     && x.Status != "Closed")
                                     .Select(x => new
                                     {
                                         ProcessOrderId = x.ProcessOrderId,
                                         ProcessOrderCode = x.ProcessOrderCode,
                                         ProductionDate = x.ProductionDate,
                                         Shift = x.Shift.ShiftLabel,
                                         GLT = x.GLT.Name,
                                         MaximumWeightLimit = x.GLT.MaximumWeightLimit
                                     }).ToListAsync();

                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpGet("getIssuedBalesByProcessId/{id:int}")]
        public async Task<IActionResult> GetIssuedBalesByProcessId(int id)
        {
            try
            {
                if (id == 0) return BadRequest(new { message = "Invalid Data" });
                var greenLeafIssue = await _context.GreenLeafIssues.FirstOrDefaultAsync(x => x.ProcessOrderId == id);
                if(greenLeafIssue != null)
                {
                    var issuedBales = await _context.GreenLeafIssueDetails.Where(x => x.GreenLeafIssueId == greenLeafIssue.GreenLeafIssueId)
                        .Select(x => new
                        {
                            BarCode = x.BarCode,
                            PurchaseWeight = x.PurchaseWeight,
                            PurchaseGrade = x.PurchaseGrade,
                            ReWeight = x.ReWeight,
                            ReGrade = x.ReGrade,
                            GainLoss = x.GainLoss
                        }).ToListAsync();
                    return Ok(issuedBales);
                }
                return BadRequest(new { message = "Bales Not Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpGet("processOrderReceivingByWarehouse/{id:int}")]
        public async Task<IActionResult> ProcessOrderReceivingByWarehouse(int id)
        {
            try
            {
                var warehouse = await _context.WareHouses.FirstOrDefaultAsync(x => x.WareHouseId == id);
                if (warehouse != null)
                {
                    var list = await _context.ProcessOrders
                                          .Include(x => x.Shift)
                                          .Include(x => x.GLT)
                                          .Where(x => x.GLTId == warehouse.GLTId &&
                                          x.IsActive == true && x.IsDeleted == false
                                          && x.IsIssued == true && x.Status != "Closed")
                                          .Select(x => new
                                          {
                                              ProcessOrderId = x.ProcessOrderId,
                                              ProcessOrderCode = x.ProcessOrderCode,
                                              ProductionDate = x.ProductionDate,
                                              Shift = x.Shift.ShiftLabel,
                                              GLT = x.GLT.Name
                                          }).ToListAsync();

                    return Ok(list);
                }
                return BadRequest(new { message = "No any Process Order Found at this location" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpGet("getallshifts")]
        public async Task<IActionResult> GetAllShifts()
        {
            try
            {
                var list = await _context.Shifts.ToListAsync();
                
                return Ok(list);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] ProcessOrderCreateDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var model = new ProcessOrder
                    {
                        ProcessOrderCode = await ProcessOrderCode(dto.GltId),
                        ProductionDate = dto.ProductionDate,
                        GreenInput = dto.GreenInput,
                        LaminaOutPut = dto.LaminaOutPut,
                        StemOutPut = dto.StemOutPut,
                        ByProductOutPut = dto.ByProductOutPut,
                        ShiftId = dto.ShiftId,
                        GLTId = dto.GltId,
                        ProductionType = dto.ProductionType,
                        IsSync = false,
                        Status = "Open",
                        IsIssued = false,
                        IsReceived = false,
                        CreatedBy = GetLoggedUserId(),
                        CreatedOn = DateTime.Now,
                        IsActive = true,
                        IsDeleted = false
                    };
                    await _context.ProcessOrders.AddAsync(model);
                    await _context.SaveChangesAsync();
                    return Ok(new { message = "Process Order Created Successfully",
                                    processorder = model.ProcessOrderCode
                    });
                }
                return StatusCode(403, new { message = "Invalid Record" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("greenleafissued")]
        public async Task<IActionResult> GreenLeafIssued([FromBody] GreenLeafIssueCreateDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var pofound = await _context.GreenLeafIssues.FirstOrDefaultAsync(x => x.ProcessOrderId == dto.ProcessOrderId);
                    if (pofound == null)
                    {
                        var model = new GreenLeafIssue
                        {
                            GreenLeafIssueCode = await GreenLeafIssueCode(dto.IssuedById),
                            IssuedBy = dto.IssuedBy,
                            IssuedById = dto.IssuedById,
                            ProcessOrderId = dto.ProcessOrderId,
                            IsSync = false,
                            IsBaleWithoutCard = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now,
                            IsActive = true,
                            IsDeleted = false
                        };
                        await _context.GreenLeafIssues.AddAsync(model);
                        await _context.SaveChangesAsync();
                        List<GreenLeafIssueDetail> list = new List<GreenLeafIssueDetail>();
                        List<GRNDetail> grndetails = new List<GRNDetail>();
                        List<BaleRegistrationBarCode> barcodes = new List<BaleRegistrationBarCode>();
                        if (model.GreenLeafIssueId > 0)
                        {
                            foreach (var item in dto.BarCodes)
                            {
                                var c = new GreenLeafIssueDetail
                                {
                                    BarCode = item.BarCode,
                                    GreenLeafIssueId = model.GreenLeafIssueId,
                                    PurchaseGrade = item.Purchasegrade,
                                    PurchaseWeight = item.Purchaseweight,
                                    ReGrade = item.Regrade,
                                    ReWeight = item.Reweightment,
                                    GainLoss = item.Gainloss,
                                    IsBaleWithoutCard = false,
                                    IsSync = false,
                                };
                                list.Add(c);
                                var findgrn = await _context.GRNDetails.FirstOrDefaultAsync(x => x.BarCode == item.BarCode);
                                if (findgrn != null)
                                {
                                    findgrn.IsIssued = true;
                                    findgrn.IsSync = false;
                                    grndetails.Add(findgrn);
                                }

                                var barcode = await _context.BaleRegistrationBarCodes
                                       .FirstOrDefaultAsync(x => x.BaleBarcode == item.BarCode);
                                if (barcode != null)
                                {
                                    barcode.Status = "Issued";
                                    barcode.IsSync = false;
                                    barcodes.Add(barcode);
                                }
                            }
                            var poissued = await _context.ProcessOrders.FirstOrDefaultAsync(x => x.ProcessOrderId == dto.ProcessOrderId);
                            if (poissued != null )
                            {
                                poissued.IsIssued = true;
                                poissued.IsSync = false;
                                poissued.Status = "InProcess";
                                _context.ProcessOrders.Update(poissued);
                            }
                            await _context.GreenLeafIssueDetails.AddRangeAsync(list);
                            await _context.SaveChangesAsync();
                            _context.GRNDetails.UpdateRange(grndetails);
                            _context.BaleRegistrationBarCodes.UpdateRange(barcodes);
                            await _context.SaveChangesAsync();
                            foreach (var item in dto.BarCodes)
                            {
                                var barcode = await _context.BaleRegistrationBarCodes
                                        .FirstOrDefaultAsync(x => x.BaleBarcode == item.BarCode);
                                if (barcode != null)
                                {
                                    var baleregistered = await _context.BaleRegistrations
                                                           .Include(x => x.BaleRegistrationBarCodes)
                                                           .FirstOrDefaultAsync(x => x.BaleRegistrationId == barcode.BaleRegistrationId);
                                    if (baleregistered != null)
                                    {
                                        var issued = baleregistered.BaleRegistrationBarCodes.Count();
                                        var count = baleregistered.BaleRegistrationBarCodes.Where(x => x.Status == "Issued").Count();
                                        if (issued == count)
                                        {
                                            baleregistered.Status = "Issued";
                                            baleregistered.IsSync = false;
                                            _context.BaleRegistrations.Update(baleregistered);
                                            await _context.SaveChangesAsync();
                                        }
                                    }
                                }
                            }
                            return Ok(new { message = model.GreenLeafIssueCode });
                        }
                        return BadRequest(new { message = "Invalid Record " });
                    }else
                    {
                        List<GreenLeafIssueDetail> list = new List<GreenLeafIssueDetail>();
                        List<GRNDetail> grndetails = new List<GRNDetail>();
                        List<BaleRegistrationBarCode> barcodes = new List<BaleRegistrationBarCode>();
                        if (pofound.GreenLeafIssueId > 0)
                        {
                            foreach (var item in dto.BarCodes)
                            {
                                var c = new GreenLeafIssueDetail
                                {
                                    BarCode = item.BarCode,
                                    GreenLeafIssueId = pofound.GreenLeafIssueId,
                                    PurchaseGrade = item.Purchasegrade,
                                    PurchaseWeight = item.Purchaseweight,
                                    ReGrade = item.Regrade,
                                    ReWeight = item.Reweightment,
                                    GainLoss = item.Gainloss,
                                    IsBaleWithoutCard = false,
                                    IsSync = false
                                };
                                list.Add(c);
                                var findgrn = await _context.GRNDetails.FirstOrDefaultAsync(x => x.BarCode == item.BarCode);
                                if (findgrn != null)
                                {
                                    findgrn.IsIssued = true;
                                    findgrn.IsSync = false;
                                    grndetails.Add(findgrn);
                                }

                                var barcode = await _context.BaleRegistrationBarCodes
                                       .FirstOrDefaultAsync(x => x.BaleBarcode == item.BarCode);
                                if (barcode != null)
                                {
                                    barcode.Status = "Issued";
                                    barcode.IsSync = false;
                                    barcodes.Add(barcode);
                                }
                            }
                            await _context.GreenLeafIssueDetails.AddRangeAsync(list);
                            _context.GRNDetails.UpdateRange(grndetails);
                            _context.BaleRegistrationBarCodes.UpdateRange(barcodes);
                            await _context.SaveChangesAsync();
                            foreach (var item in dto.BarCodes)
                            {
                                var barcode = await _context.BaleRegistrationBarCodes
                                        .FirstOrDefaultAsync(x => x.BaleBarcode == item.BarCode);
                                if (barcode != null)
                                {
                                    var baleregistered = await _context.BaleRegistrations
                                                           .Include(x => x.BaleRegistrationBarCodes)
                                                           .FirstOrDefaultAsync(x => x.BaleRegistrationId == barcode.BaleRegistrationId);
                                    if (baleregistered != null)
                                    {
                                        var issued = baleregistered.BaleRegistrationBarCodes.Count();
                                        var count = baleregistered.BaleRegistrationBarCodes.Where(x => x.Status == "Issued").Count();
                                        if (issued == count)
                                        {
                                            baleregistered.Status = "Issued";
                                            baleregistered.IsSync = false;
                                            _context.BaleRegistrations.Update(baleregistered);
                                            await _context.SaveChangesAsync();
                                        }
                                    }
                                }
                            }
                            return Ok(new { message = "Updated" });
                        }
                        return BadRequest(new { message = "Invalid Record " });
                    }
                }
                return StatusCode(403, new { message = "Invalid Record" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("reverseIssuedBale")]
        public async Task<IActionResult> ReverseIssuedBale([FromBody] ReverseIssuedBaleDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var processOreder = await _context.ProcessOrders.FirstOrDefaultAsync(x => x.ProcessOrderId == dto.ProcessOrderId && x.Status != "Closed");
                    if(processOreder != null)
                    {
                        var greenLeafIssueDetail = await _context.GreenLeafIssueDetails.FirstOrDefaultAsync(x => x.BarCode == dto.BarCode);
                        _context.GreenLeafIssueDetails.Remove(greenLeafIssueDetail);
                        await _context.SaveChangesAsync();

                        var findgrn = await _context.GRNDetails.FirstOrDefaultAsync(x => x.BarCode == dto.BarCode);
                        if (findgrn != null)
                        {
                            findgrn.IsIssued = false;
                            findgrn.IsSync = false;
                            _context.GRNDetails.Update(findgrn);
                            await _context.SaveChangesAsync();
                        }

                        var barcode = await _context.BaleRegistrationBarCodes
                                       .FirstOrDefaultAsync(x => x.BaleBarcode == dto.BarCode);
                        if (barcode != null)
                        {
                            barcode.Status = "InStock";
                            barcode.IsSync = false;
                            _context.BaleRegistrationBarCodes.Update(barcode);
                            await _context.SaveChangesAsync();
                        }

                        var baleRegBarcode = await _context.BaleRegistrationBarCodes
                                        .FirstOrDefaultAsync(x => x.BaleBarcode == dto.BarCode);
                        if (baleRegBarcode != null)
                        {
                            var baleregistered = await _context.BaleRegistrations
                                                   .Include(x => x.BaleRegistrationBarCodes)
                                                   .FirstOrDefaultAsync(x => x.BaleRegistrationId == baleRegBarcode.BaleRegistrationId);
                            if (baleregistered != null)
                            {
                                var issued = baleregistered.BaleRegistrationBarCodes.Count();
                                var count = baleregistered.BaleRegistrationBarCodes.Where(x => x.Status == "Issued").Count();
                                if (issued != count)
                                {
                                    baleregistered.Status = "InStock";
                                    baleregistered.IsSync = false;
                                    _context.BaleRegistrations.Update(baleregistered);
                                    await _context.SaveChangesAsync();
                                }
                            }
                        }
                        var greenLeafIssue = await _context.GreenLeafIssues.FirstOrDefaultAsync(x => x.ProcessOrderId == dto.ProcessOrderId);
                        if (greenLeafIssue != null)
                        {
                            var issuedBales = await _context.GreenLeafIssueDetails.Where(x => x.GreenLeafIssueId == greenLeafIssue.GreenLeafIssueId)
                                .Select(x => new
                                {
                                    BarCode = x.BarCode,
                                    PurchaseWeight = x.PurchaseWeight,
                                    PurchaseGrade = x.PurchaseGrade,
                                    ReWeight = x.ReWeight,
                                    ReGrade = x.ReGrade,
                                    GainLoss = x.GainLoss
                                }).ToListAsync();
                            return Ok(new { data = issuedBales, message = "Bale reversed successfully" });
                        }
                        return Ok(new { message = "Bale reversed successfully" });
                    }
                    return BadRequest(new { message = "Process Order Closed, You can not reverse this bale" });
                }
                return StatusCode(403, new { message = "Invalid Record" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        [HttpPost("balewithoutcardissue")]
        public async Task<IActionResult> BaleWithoutCardIssue([FromBody] GreenLeafIssueCreateDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var pofound = await _context.GreenLeafIssues.FirstOrDefaultAsync(x => x.ProcessOrderId == dto.ProcessOrderId);
                    if (pofound == null)
                    {
                        var model = new GreenLeafIssue
                        {
                            GreenLeafIssueCode = await GreenLeafIssueCode(dto.IssuedById),
                            IssuedBy = dto.IssuedBy,
                            IssuedById = dto.IssuedById,
                            ProcessOrderId = dto.ProcessOrderId,
                            IsBaleWithoutCard = true,
                            IsSync = false,
                            CreatedBy = GetLoggedUserId(),
                            CreatedOn = DateTime.Now,
                            IsActive = true,
                            IsDeleted = false
                        };
                        await _context.GreenLeafIssues.AddAsync(model);
                        await _context.SaveChangesAsync();
                        List<GreenLeafIssueDetail> list = new List<GreenLeafIssueDetail>();
                        if (model.GreenLeafIssueId > 0)
                        {
                            foreach (var item in dto.BarCodes)
                            {
                                var c = new GreenLeafIssueDetail
                                {
                                    BarCode = item.BarCode,
                                    GreenLeafIssueId = model.GreenLeafIssueId,
                                    PurchaseGrade = "",
                                    PurchaseWeight = 0,
                                    ReGrade = item.Regrade,
                                    ReWeight = item.Reweightment,
                                    GainLoss = 0,
                                    IsBaleWithoutCard = true,
                                    IsSync = false,
                                };
                                list.Add(c);
                            }
                            var poissued = await _context.ProcessOrders.FirstOrDefaultAsync(x => x.ProcessOrderId == dto.ProcessOrderId);
                            if (poissued != null )
                            {
                                poissued.IsIssued = true;
                                poissued.Status = "InProcess";
                                poissued.IsSync = false;
                                _context.ProcessOrders.Update(poissued);
                            }
                            await _context.GreenLeafIssueDetails.AddRangeAsync(list);
                            await _context.SaveChangesAsync();
                            return Ok(new { message = model.GreenLeafIssueCode });
                        }
                        return BadRequest(new { message = "Invalid Record " });
                    }else
                    {
                        List<GreenLeafIssueDetail> list = new List<GreenLeafIssueDetail>();
                        if (pofound.GreenLeafIssueId > 0)
                        {
                            foreach (var item in dto.BarCodes)
                            {
                                var c = new GreenLeafIssueDetail
                                {
                                    BarCode = item.BarCode,
                                    GreenLeafIssueId = pofound.GreenLeafIssueId,
                                    PurchaseGrade = "",
                                    PurchaseWeight = 0,
                                    ReGrade = item.Regrade,
                                    ReWeight = item.Reweightment,
                                    GainLoss = 0,
                                    IsBaleWithoutCard = true,
                                    IsSync = false
                                };
                                list.Add(c);
                            }
                            await _context.GreenLeafIssueDetails.AddRangeAsync(list);
                            await _context.SaveChangesAsync();
                            return Ok(new { message = "Updated" });
                        }
                        return BadRequest(new { message = "Invalid Record " });
                    }
                }
                return StatusCode(403, new { message = "Invalid Record" });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something went Wrong" });
            }
        }

        private async Task<string> ProcessOrderCode(int id)
        {
            try
            {
                string poCode = "0";
                int code = 0;
                var location = _gLTService.Get(id);
                string[] locationsplit = location.GLTCode.Split("-");
                //var year = DateTime.Now.ToString("yy");
                var year = GetCurrentFinacialYear();
                var poc = await _context.ProcessOrders
                                .OrderByDescending(x => x.ProcessOrderId)
                                .FirstOrDefaultAsync(x => x.GLTId == id);
                if (poc != null)
                {
                    string[] list = poc.ProcessOrderCode.Split("-");
                    if (list.Length == 4)
                    {
                        code = Convert.ToInt32(list[3]);
                    }
                    else
                    {
                        code = Convert.ToInt32(list[4]);
                    }
                    code += 1;
                    poCode = "PO" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                    return poCode;
                }
                code += 1;
                poCode = "PO" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                return poCode;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private async Task<string> GreenLeafIssueCode(int id)
        {
            try
            {
                string gliCode = "0";
                int code = 0;
                var location = _gLTService.Get(id);
                string[] locationsplit = location.GLTCode.Split("-");
                var year = GetCurrentFinacialYear();
                var gli = await _context.GreenLeafIssues
                                .OrderByDescending(x => x.GreenLeafIssueId)
                                .FirstOrDefaultAsync(x => x.IssuedById == id);
                if (gli != null)
                {
                    string[] list = gli.GreenLeafIssueCode.Split("-");
                    if (list.Length == 4)
                    {
                        code = Convert.ToInt32(list[3]);
                    }
                    else
                    {
                        code = Convert.ToInt32(list[4]);
                    }
                    code += 1;
                    gliCode = "GLI" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                    return gliCode;
                }
                code += 1;
                gliCode = "GLI" + "-" + year + "-" + locationsplit[0] + locationsplit[1] + "-" + code.ToString().PadLeft(5, '0');
                return gliCode;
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
