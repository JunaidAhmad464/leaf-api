using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using LeafProcurementsApi.Helpers;
using LPS_Context;
using LPS_DataModels.Administration;
using LPS_DataModels.Procurement;
using LPS_DataModels.Setup;
using LPS_DataModels.WareHouseMgt;
using LPS_Dtos.SyncDataDtos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace LeafProcurementsApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class SyncDataController : ControllerBase
    {
        private readonly LeafDbContext _context;

        public SyncDataController(LeafDbContext context)
        {
            _context = context;
        }

        [HttpPost("syncdowndata")]
        public IActionResult SyncDownData([FromBody] SyncData data)
        {
            try
            {
               var response = SQLHelper.PostSql(_context, @"sp_SyncDown", new Dictionary<string, object>
                        {
                            {@"UserId", data.UserId},
                            {@"FromDate", data.FromDate},
                            {@"ToDate", data.ToDate}
                        });
                if (response == "Success")
                {
                    return Ok(new { message = "Data has been Sync Up Successfully" });
                }
                return BadRequest(new { message = response });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }
        [HttpPost("syncupdata")]
        public IActionResult SyncUpData([FromBody] SyncData data)
        {
            try
            {
                //var response = SQLHelper.PostSql(_context, @"sp_SyncUp", new Dictionary<string, object>
                //        {
                //            {@"UserId", data.UserId},
                //            {@"FromDate", data.FromDate},
                //            {@"ToDate", data.ToDate}
                //        });
                var response = "Success";
                if (response == "Success")
                {
                    return Ok(new { message = "Data has been Sync Up Successfully" });
                }
                return BadRequest(new { message = response });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Something Went Wrong" });
            }
        }

        [HttpPost("syncupbaleregistration")]
        public IActionResult SyncUpBaleRegistration([FromBody] SyncData data)
        {
            try
            {
                SqlCommand com = new SqlCommand("sp_getLotsDayOpenGrower");
                com.Parameters.AddWithValue("@fromdate", data.FromDate);
                com.Parameters.AddWithValue("@todate", data.ToDate);
                com.Parameters.AddWithValue("@userid", data.UserId);
                var masterData = SQLHelper.GetDataTableBySP(com);
                //var lotsJson = masterData.Rows[0]["lots"];
                var dayOpenJson = masterData.Rows[0]["dayOpen"];
                var growerJson = masterData.Rows[0]["grower"];
                var baleRegistrationJson = masterData.Rows[0]["baleRegistration"];
                var baleRegistrationDetailJson = masterData.Rows[0]["baleRegistrationDetail"];
                //if (lotsJson.ToString() != "" && lotsJson.ToString() != null)
                //{
                //    var response = SQLHelper.PostSqlForLiveServer(@"sp_syncUpLots", new Dictionary<string, object>
                //        {
                //            {@"json", lotsJson}
                //        });
                //    if (response == "Success")
                //    {
                //        var lotsData = JsonConvert.DeserializeObject<List<Lot>>(lotsJson.ToString());
                //        lotsData.ForEach(x => x.IsSync = true);
                //        _context.Lots.UpdateRange(lotsData);
                //        _context.SaveChanges();
                //    }
                //}
                if (baleRegistrationJson.ToString() != "" && baleRegistrationJson.ToString() != null)
                {
                    var response = SQLHelper.PostSqlForLiveServer(@"sp_syncUpBaleRegistration", new Dictionary<string, object>
                        {
                            {@"dayOPenJson", dayOpenJson},
                            {@"growerJson", growerJson},
                            {@"baleRegistrationJson", baleRegistrationJson},
                            {@"baleRegistrationDetailJson", baleRegistrationDetailJson},
                        });
                    if (response == "Success")
                    {
                        //var dayOpenData = JsonConvert.DeserializeObject<List<DayOpen>>(dayOpenJson.ToString()); ;
                        //if (dayOpenData != null)
                        //{
                        //    dayOpenData.ForEach(x => x.IsSync = true);
                        //    _context.DayOpen.UpdateRange(dayOpenData);
                        //}

                        //var growerData = JsonConvert.DeserializeObject<List<Grower>>(growerJson.ToString());
                        //if (growerData != null)
                        //{
                        //    growerData.ForEach(x => x.IsSync = true);
                        //    _context.Growers.UpdateRange(growerData);
                        //}
                        var baleRegistrationData = JsonConvert.DeserializeObject<List<BaleRegistration>>(baleRegistrationJson.ToString());
                        baleRegistrationData.ForEach(x => x.IsSync = true);
                        _context.BaleRegistrations.UpdateRange(baleRegistrationData);

                        var baleRegistrationDetailData = JsonConvert.DeserializeObject<List<BaleRegistrationBarCode>>(baleRegistrationDetailJson.ToString());
                        baleRegistrationDetailData.ForEach(x => x.IsSync = true);
                        _context.BaleRegistrationBarCodes.UpdateRange(baleRegistrationDetailData);
                        _context.SaveChanges();
                        return Ok(new { message = "Bale Registration has been Sync Up Successfully" });
                    }
                    return BadRequest(new { message = response });
                }
                return Ok(new { message = "Already Updated.",alreadyUpdated = true  });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("syncupvoucher")]
        public IActionResult SyncUpBaleRegistrationVoucher([FromBody] SyncData data)
        {
            try
            {
                SqlCommand com = new SqlCommand("sp_getBaleRegistrationVoucher");
                com.Parameters.AddWithValue("@fromdate", data.FromDate);
                com.Parameters.AddWithValue("@todate", data.ToDate);
                com.Parameters.AddWithValue("@userid", data.UserId);
                var voucherData = SQLHelper.GetDataTableBySP(com);
                var voucherJson = voucherData.Rows[0]["voucher"];
                var voucherDetailJson = voucherData.Rows[0]["voucherDetail"];
                var reprintJson = voucherData.Rows[0]["reprintvoucher"];
                if (voucherJson.ToString() != "" && voucherJson.ToString() != null)
                {
                    var response = SQLHelper.PostSqlForLiveServer(@"sp_syncUpVoucher", new Dictionary<string, object>
                        {
                            {@"voucherJson", voucherJson},
                            {@"voucherDetailJson", voucherDetailJson},
                            {@"reprintReasonJson", reprintJson}
                        });
                    if (response == "Success")
                    {
                        var vouchers = JsonConvert.DeserializeObject<List<BaleRegisterationVoucher>>(voucherData.Rows[0]["voucher"].ToString());
                        vouchers.ForEach(x => x.IsSync = true);
                        _context.BaleRegisterationVouchers.UpdateRange(vouchers);

                        var voucherDetail = JsonConvert.DeserializeObject<List<BaleRegistrationVoucherDetail>>(voucherData.Rows[0]["voucherDetail"].ToString());
                        if (voucherDetail != null)
                        {
                            voucherDetail.ForEach(x => x.IsSync = true);
                            _context.BaleRegistrationVoucherDetails.UpdateRange(voucherDetail);
                        }
                       
                        var reprintData = JsonConvert.DeserializeObject<List<VoucherReprintReason>>(voucherData.Rows[0]["reprintvoucher"].ToString());
                        if (reprintData != null)
                        {
                            reprintData.ForEach(x => x.IsSync = true);
                            _context.VoucherReprintReasons.UpdateRange(reprintData);
                        }
                        _context.SaveChanges();
                        return Ok(new { message = "Bale Registration Voucher has been Sync Up Successfully" });
                    }
                    return BadRequest(new { message = response });
                }
                return Ok(new { message = "Already Updated.", alreadyUpdated = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("syncupgtn")]
        public IActionResult SyncUpGTN([FromBody] SyncData data)
        {
            try
            {
                SqlCommand com = new SqlCommand("sp_getGTN");
                com.Parameters.AddWithValue("@fromdate", data.FromDate);
                com.Parameters.AddWithValue("@todate", data.ToDate);
                com.Parameters.AddWithValue("@userid", data.UserId);
                var voucherData = SQLHelper.GetDataTableBySP(com);
                var gtnJson = voucherData.Rows[0]["gtn"];
                var gtnDetailJson = voucherData.Rows[0]["gtnDetail"];
                if (gtnJson.ToString() != "" && gtnJson.ToString() != null)
                {
                    var response = SQLHelper.PostSqlForLiveServer(@"sp_syncUpGTN", new Dictionary<string, object>
                        {
                            {@"gtnJson", gtnJson},
                            {@"gtnDetailJson", gtnDetailJson}
                        });
                    if (response == "Success")
                    {
                        var gtnData = JsonConvert.DeserializeObject<List<GTN>>(gtnJson.ToString());
                        gtnData.ForEach(x => x.IsSync = true);
                        _context.GTNs.UpdateRange(gtnData);
                        var gtnDetailData = JsonConvert.DeserializeObject<List<GTNDetail>>(gtnDetailJson.ToString());
                        if (gtnDetailData != null)
                        {
                            gtnDetailData.ForEach(x => x.IsSync = true);
                            _context.GTNDetails.UpdateRange(gtnDetailData);
                        }
                        _context.SaveChanges();
                        return Ok(new { message = "GTNs has been Sync Up Successfully" });
                    }
                    return BadRequest(new { message = response });
                }
                return Ok(new { message = "Already Updated.", alreadyUpdated = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("syncupgoodreturnnotereceiving")]
        public IActionResult SyncUpGoodReturnNoteReceiving([FromBody] SyncData data)
        {
            try
            {
                SqlCommand com = new SqlCommand("sp_getGoodReturnNoteReceiving");
                com.Parameters.AddWithValue("@fromdate", data.FromDate);
                com.Parameters.AddWithValue("@todate", data.ToDate);
                com.Parameters.AddWithValue("@userid", data.UserId);
                var voucherData = SQLHelper.GetDataTableBySP(com);
                var goodReturnJson = voucherData.Rows[0]["goodReturnNote"];
                var goodReturnDetailJson = voucherData.Rows[0]["goodReturnNotegDetail"];
                var goodReturnReceiveJson = voucherData.Rows[0]["goodReturnReceiving"];
                var goodReturnReceiveDetailJson = voucherData.Rows[0]["goodReturnReceivingDetail"];
                if (goodReturnReceiveJson.ToString() != "" && goodReturnReceiveJson.ToString() != null)
                {
                    var response = SQLHelper.PostSqlForLiveServer(@"sp_syncUpGRN_GRNR", new Dictionary<string, object>
                        {
                            {@"grnJson", goodReturnJson},
                            {@"grnDetailJson", goodReturnDetailJson},
                            {@"grnReceivingJson", goodReturnReceiveJson},
                            {@"grnReceivingDetailJson", goodReturnReceiveDetailJson}
                        });
                    if (response == "Success")
                    {
                        var grnData = JsonConvert.DeserializeObject<List<GoodReturnNote>>(goodReturnJson.ToString());
                        if (grnData != null)
                        {
                            grnData.ForEach(x => x.IsSync = true);
                            _context.GoodReturnNotes.UpdateRange(grnData);
                        }
                        var grnDetailData = JsonConvert.DeserializeObject<List<GoodReturnNoteDetail>>(goodReturnDetailJson.ToString());
                        if (grnDetailData != null)
                        {
                            grnDetailData.ForEach(x => x.IsSync = true);
                            _context.GoodReturnNoteDetails.UpdateRange(grnDetailData);
                        }
                        var grnReceiveData = JsonConvert.DeserializeObject<List<GoodReturnNoteReceiving>>(goodReturnReceiveJson.ToString());
                        grnReceiveData.ForEach(x => x.IsSync = true);
                        _context.GoodReturnNoteReceivings.UpdateRange(grnReceiveData);

                        var grnReceiveDEtailData = JsonConvert.DeserializeObject<List<GoodReturnNoteReceivingDetail>>(goodReturnReceiveDetailJson.ToString());
                        if (grnReceiveDEtailData != null)
                        {
                            grnReceiveDEtailData.ForEach(x => x.IsSync = true);
                            _context.GoodReturnNoteReceivingDetails.UpdateRange(grnReceiveDEtailData);
                        }
                        _context.SaveChanges();
                        return Ok(new { message = "Good Return Note Receiving has been Sync Up Successfully" });
                    }
                    return BadRequest(new { message = response });
                }
                return Ok(new { message = "Already Updated.", alreadyUpdated = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("syncdownfromliveserver")]
        public IActionResult SyncDownDataFromLiveServer([FromBody] SyncData data)
        {
            try
            {
                SqlCommand com = new SqlCommand("sp_getSyncDownData");
                com.Parameters.AddWithValue("@fromdate", data.FromDate);
                com.Parameters.AddWithValue("@todate", data.ToDate);
                com.Parameters.AddWithValue("@userid", data.UserId);
                var syncDownData = SQLHelper.GetDataTableBySpFromLiveServer(com);
                var response = SQLHelper.PostSql(_context, @"sp_syncDownDataFromLiveServer", new Dictionary<string, object>
                        {
                            {@"reclassificationGradeJson", syncDownData.Rows[0]["reClassification"]},
                            {@"locationsJson", syncDownData.Rows[0]["locations"]},
                            {@"gradesJson", syncDownData.Rows[0]["grades"]},
                            {@"subGradesJson", syncDownData.Rows[0]["subGrades"]},
                            {@"locationHubsJson", syncDownData.Rows[0]["locationHubs"]},
                            {@"@transportJson", syncDownData.Rows[0]["transport"]},
                            {@"aspNetUsersJson", syncDownData.Rows[0]["aspNetUser"]},
                            {@"aspNetRolesJson", syncDownData.Rows[0]["aspNetRoles"]},
                            {@"aspNetUserRolesJson", syncDownData.Rows[0]["aspNetUserRoles"]},
                            {@"menusJson", syncDownData.Rows[0]["menus"]},
                            {@"userPermissionsJson", syncDownData.Rows[0]["userPermission"]},
                            {@"rolePermissionJson", syncDownData.Rows[0]["rolePermission"]},
                            {@"warehouseJson", syncDownData.Rows[0]["warehouse"]},
                            {@"prizedGradesJson", syncDownData.Rows[0]["prizedGrades"]},
                            {@"lotJson", syncDownData.Rows[0]["lots"]},
                            {@"qoutaJson", syncDownData.Rows[0]["quota"]},
                            {@"userAuthHistories", syncDownData.Rows[0]["userAuthHistory"]},
                        });
                if (response == "Success")
                {
                    return Ok(new { message = "Data has been Sync Down Successfully" });
                }
                return BadRequest(new { message = response });
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
        }

        [HttpPost("getstatusdatasyncedornot")]
        public IActionResult GetStatusDataSyncedOrNot([FromBody] SyncData data)
       {
            try
            {
                bool baleRegistrationSync = true;
                bool voucherSync = true;
                bool gtnSync = true;
                bool receivingSync = true;

                SqlCommand comB = new SqlCommand("sp_getLotsDayOpenGrower");
                comB.Parameters.AddWithValue("@fromdate", data.FromDate);
                comB.Parameters.AddWithValue("@todate", data.ToDate);
                comB.Parameters.AddWithValue("@userid", data.UserId);
                var masterData = SQLHelper.GetDataTableBySP(comB);

                SqlCommand comV = new SqlCommand("sp_getBaleRegistrationVoucher");
                comV.Parameters.AddWithValue("@fromdate", data.FromDate);
                comV.Parameters.AddWithValue("@todate", data.ToDate);
                comV.Parameters.AddWithValue("@userid", data.UserId);
                var voucherData = SQLHelper.GetDataTableBySP(comV);

                SqlCommand comG = new SqlCommand("sp_getGTN");
                comG.Parameters.AddWithValue("@fromdate", data.FromDate);
                comG.Parameters.AddWithValue("@todate", data.ToDate);
                comG.Parameters.AddWithValue("@userid", data.UserId);
                var gtnData = SQLHelper.GetDataTableBySP(comG);

                SqlCommand comR = new SqlCommand("sp_getGoodReturnNoteReceiving");
                comR.Parameters.AddWithValue("@fromdate", data.FromDate);
                comR.Parameters.AddWithValue("@todate", data.ToDate);
                comR.Parameters.AddWithValue("@userid", data.UserId);
                var receivingData = SQLHelper.GetDataTableBySP(comR);

                if (masterData.Rows[0]["baleRegistration"].ToString() != "" && masterData.Rows[0]["baleRegistration"].ToString() != null)
                {
                    baleRegistrationSync = false;
                }
                if (voucherData.Rows[0]["voucher"].ToString() != "" && voucherData.Rows[0]["voucher"].ToString() != null)
                {
                    voucherSync = false;
                }
                if (gtnData.Rows[0]["gtn"].ToString() != "" && gtnData.Rows[0]["gtn"].ToString() != null)
                {
                    gtnSync = false;
                }
                if (receivingData.Rows[0]["goodReturnReceiving"].ToString() != "" && receivingData.Rows[0]["goodReturnReceiving"].ToString() != null)
                {
                    receivingSync = false;
                }
                var obj = new
                {
                    registrationSync = baleRegistrationSync,
                    voucherSync = voucherSync,
                    gtnSync = gtnSync,
                    receivingSync = receivingSync
                };
                return Ok(obj);
            }
            catch (Exception e)
            {
                return BadRequest(new { message = e.Message });
            }
        }
    }
}
