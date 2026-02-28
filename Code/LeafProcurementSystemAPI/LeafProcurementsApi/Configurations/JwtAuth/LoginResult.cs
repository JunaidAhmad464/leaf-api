using LPS_DataModels.Setup;
using LPS_Dtos.Administration;
using LPS_Dtos.Setup.QuotaDtos;
using LPS_Dtos.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LeafProcurementsApi.Configurations.JwtAuth
{
    public class LoginResult
    {
        [JsonPropertyName("username")]
        public string UserName { get; set; }

        [JsonPropertyName("userId")]
        public int UserId { get; set; }

        [JsonPropertyName("roles")]
        public List<string> Roles { get; set; }

        [JsonPropertyName("originalUserName")]
        public string OriginalUserName { get; set; }

        [JsonPropertyName("accessToken")]
        public string AccessToken { get; set; }

        [JsonPropertyName("refreshToken")]
        public string RefreshToken { get; set; }  
        [JsonPropertyName("location")]
        public LocationHub Location { get; set; }
        [JsonPropertyName("dayopen")]
        public DayOpenDto DayOpen { get; set; }
        [JsonPropertyName("menulist")]
        public MainMenuDto Menus { get; set; }
        [JsonPropertyName("quota")]
        public QuotaDto Quota { get; set; }
        [JsonPropertyName("qoutient")]
        public int? Qoutient { get; set; }
        [JsonPropertyName("bankId")]
        public int BankId { get; set; }
        [JsonPropertyName("branchId")]
        public int BranchId { get; set; }
        [JsonPropertyName("frieght")]
        public decimal? Frieght { get; set; }
    }
}
