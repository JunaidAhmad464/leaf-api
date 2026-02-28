using LPS_Context.Mappings.Setup;
using LPS_Context.Mappings.UserMappings;
using LPS_DataModels.Setup;
using LPS_DataModels.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using WType = LPS_DataModels.Setup.Type;
using System.Collections.Generic;
using System.Text;
using LPS_DataModels.UserPermissions;
using LPS_Context.Mappings.UserPermissionMappings;
using LPS_DataModels.Procurement;
using LPS_Context.Mappings.Procurement;
using LPS_DataModels.Administration;
using LPS_Context.Mappings.Administration;
using LPS_DataModels.WareHouseMgt;
using LPS_Context.Mappings.WarehouseMgtMappings;
using LPS_DataModels.AuditManagement;
using LPS_Context.Mappings.AuditMappings;
using LPS_DataModels.GLTManagement;
using LPS_Context.Mappings.GLTMappings;

namespace LPS_Context
{
    public class LeafDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int, IdentityUserClaim<int>, ApplicationUserRole, IdentityUserLogin<int>, IdentityRoleClaim<int>, IdentityUserToken<int>>
    {
        public LeafDbContext(DbContextOptions<LeafDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfiguration<ApplicationUserRole>(new ApplicationUserRoleMap());
            builder.ApplyConfiguration<Bank>(new BankMap());
            builder.ApplyConfiguration<BankBranch>(new BranchMap());
            builder.ApplyConfiguration<BankAccount>(new AccountMap());
            builder.ApplyConfiguration<Company>(new CompanyMap());
            builder.ApplyConfiguration<CompanySignatory>(new CompanySignatoryMap());
            builder.ApplyConfiguration<Grade>(new GradeMap());
            builder.ApplyConfiguration<SubGrade>(new SubGradeMap());
            builder.ApplyConfiguration<Grower>(new GrowerMap());
            builder.ApplyConfiguration<Location>(new LocationMap());
            builder.ApplyConfiguration<Shed>(new ShedMap());
            builder.ApplyConfiguration<WareHouse>(new WareHouseMap());
            builder.ApplyConfiguration<WType>(new TypeMap());
            builder.ApplyConfiguration<Lot>(new LotMap());
            builder.ApplyConfiguration<Quota>(new QuotaMap());
            builder.ApplyConfiguration<ReClassificationGrade>(new ReClassificationGradeMap());
            builder.ApplyConfiguration<GLT>(new GLTMap());
            builder.ApplyConfiguration<Menu>(new MenuMap());
            builder.ApplyConfiguration<RolePermission>(new RolePermissionMap());
            builder.ApplyConfiguration<UserPermission>(new UserPermissionMap());
            builder.ApplyConfiguration<BaleRegistration>(new BaleRegistrationMap());
            builder.ApplyConfiguration<BaleRegistrationBarCode>(new BaleRegistrationBarCodeMap());
            builder.ApplyConfiguration<LocationHub>(new LocationHubMap());
            builder.ApplyConfiguration<Transport>(new TransportMap());
            builder.ApplyConfiguration<DayOpen>(new DayOpenMap());
            builder.ApplyConfiguration<PaymentMode>(new PaymentModeMap());
            builder.ApplyConfiguration<BaleRegisterationVoucher>(new BaleRegisterationVoucherMap());
            builder.ApplyConfiguration<BaleRegistrationVoucherDetail>(new BaleRegisterationVoucherDetailMap());
            builder.ApplyConfiguration<GTN>(new GTNMap());
            builder.ApplyConfiguration<GTNDetail>(new GTNDetailMap());
            builder.ApplyConfiguration<GRN>(new GRNMap());
            builder.ApplyConfiguration<GRNDetail>(new GRNDetailMap());
            builder.ApplyConfiguration<GoodsReceiveAudit>(new GoodsReceiveAuditMap());
            builder.ApplyConfiguration<GoodsReceiveAuditDetail>(new GoodsReceiveAuditDetailMap());
            builder.ApplyConfiguration<GoodReturnNote>(new GoodReturnNoteMap());
            builder.ApplyConfiguration<GoodReturnNoteDetail>(new GoodReturnNoteDetailMap());
            builder.ApplyConfiguration<GoodReturnNoteReceiving>(new GoodReturnNoteReceivingMap());
            builder.ApplyConfiguration<GoodReturnNoteReceivingDetail>(new GoodReturnNoteReceivingDetailMap());
            builder.ApplyConfiguration<ProcessOrder>(new ProcessOrderMap());
            builder.ApplyConfiguration<Shift>(new ShiftMap());
            builder.ApplyConfiguration<GreenLeafIssue>(new GreenLeafIssueMap());
            builder.ApplyConfiguration<GreenLeafIssueDetail>(new GreenLeafIssueDetailMap());
            builder.ApplyConfiguration<PrizedLeafReceiving>(new PrizedLeafReceivingMap());
            builder.ApplyConfiguration<PrizedLeafReceivingDetail>(new PrizedLeafReceivingDetailMap());
            builder.ApplyConfiguration<MaterialType>(new MaterialTypeMap());
            builder.ApplyConfiguration<Packing>(new PackingMap());
            builder.ApplyConfiguration<PrizedGrade>(new PrizedGradeMap());
            builder.ApplyConfiguration<PrizedLeafDispatch>(new PrizedLeafDispatchMap());
            builder.ApplyConfiguration<PrizedLeafDispatchDetail>(new PrizedLeafDispatchDetailMap());
            builder.ApplyConfiguration<VoucherReprintReason>(new VoucherReprintReasonMap());
            builder.ApplyConfiguration<Cashier>(new CashierMap());
            builder.ApplyConfiguration<GLTGrade>(new GLTGradeMap());
            builder.ApplyConfiguration<GLTSubGrade>(new GLTSubGradeMap());
            builder.ApplyConfiguration<Driver>(new DriverMap());
            builder.ApplyConfiguration<UserAuthHistory>(new UserAuthHistoryMapping());
        }

        #region User Management
        public DbSet<ApplicationUser> AspNetUsers { get; set; }
        public DbSet<ApplicationRole> AspNetRoles { get; set; }
        #endregion

        #region Setup
        public DbSet<Bank> Banks { get; set; }
        public DbSet<BankBranch> BankBranches { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanySignatory> CompanySignatories { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<SubGrade> SubGrades { get; set; }
        public DbSet<Grower> Growers { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Shed> Sheds { get; set; }
        public DbSet<WType> Types { get; set; }
        public DbSet<WareHouse> WareHouses { get; set; }
        public DbSet<Lot> Lots { get; set; }
        public DbSet<Quota> Quotas { get; set; }
        public DbSet<ReClassificationGrade> ReClassificationGrades { get; set; }
        public DbSet<GLT> GLTs { get; set; }
        public DbSet<LocationHub> LocationHubs { get; set; }
        public DbSet<Cashier> Cashiers { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        #endregion

        #region Procurement
        public DbSet<BaleRegistration> BaleRegistrations { get; set; }
        public DbSet<BaleRegistrationBarCode> BaleRegistrationBarCodes { get; set; }
        public DbSet<BaleRegisterationVoucher> BaleRegisterationVouchers { get; set; }
        public DbSet<BaleRegistrationVoucherDetail> BaleRegistrationVoucherDetails { get; set; }
        public DbSet<VoucherReprintReason> VoucherReprintReasons { get; set; }
        #endregion 

        #region User Permissions
        public DbSet<Menu> Menus { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<UserAuthHistory> UserAuthHistories { get; set; }
        #endregion

        #region Administration

        public DbSet<Transport> Transports { get; set; }
        public DbSet<DayOpen> DayOpen { get; set; }
        public DbSet<PaymentMode> PaymentMode { get; set; }
        #endregion

        #region Warehouse
        public DbSet<GTN> GTNs { get; set; }
        public DbSet<GTNDetail> GTNDetails { get; set; }
        public DbSet<GRN> GRNs { get; set; }
        public DbSet<GRNDetail> GRNDetails { get; set; }
        public DbSet<GoodReturnNote> GoodReturnNotes { get; set; }
        public DbSet<GoodReturnNoteDetail> GoodReturnNoteDetails { get; set; }
        public DbSet<GoodReturnNoteReceiving> GoodReturnNoteReceivings { get; set; }
        public DbSet<GoodReturnNoteReceivingDetail> GoodReturnNoteReceivingDetails { get; set; }
        #endregion
        #region Audit management
        public DbSet<GoodsReceiveAudit> GoodsReceiveAudits { get; set; }
        public DbSet<GoodsReceiveAuditDetail> GoodsReceiveAuditDetails { get; set; }
        #endregion

        #region GLT management
        public DbSet<ProcessOrder> ProcessOrders { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<GreenLeafIssue> GreenLeafIssues { get; set; }
        public DbSet<GreenLeafIssueDetail> GreenLeafIssueDetails { get; set; }
        public DbSet<PrizedLeafReceiving> PrizedLeafReceivings { get; set; }
        public DbSet<PrizedLeafReceivingDetail> PrizedLeafReceivingDetails { get; set; }
        public DbSet<MaterialType> MaterialTypes { get; set; }
        public DbSet<Packing> Packings { get; set; }
        public DbSet<PrizedGrade> PrizedGrades { get; set; }
        public DbSet<PrizedLeafDispatch> PrizedLeafDispatches { get; set; }
        public DbSet<PrizedLeafDispatchDetail> PrizedLeafDispatchDetails { get; set; }
        public DbSet<GLTGrade> GLTGrades { get; set; }
        public DbSet<GLTSubGrade> GLTSubGrades { get; set; }
        #endregion


    }
}
