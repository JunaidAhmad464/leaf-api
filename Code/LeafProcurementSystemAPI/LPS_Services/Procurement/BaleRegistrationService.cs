using LPS_Context;
using LPS_DataModels.Procurement;
using LPS_Dtos.Procurement.BalePurchaseDtos;
using LPS_Dtos.Procurement.BaleVoucherDtos;
using LPS_Services.Setup;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.Procurement
{
    public class BaleRegistrationService : IRepository<BaleRegistration>
    {
        private LeafDbContext _context;

        public BaleRegistrationService(LeafDbContext context)
        {
            _context = context;
        }


        #region Read

        public BaleRegistration Get(int id)
        {
            return _context.BaleRegistrations
                            .Include(x => x.BaleRegistrationBarCodes)
                            .FirstOrDefault(x => x.IsActive == true && x.IsDeleted == false
                                   && x.Status == "Registered" && x.BaleRegistrationId == id);
        }
        public async Task<List<BaleRegistrationBarCode>> GetById(int id)
        {
            return await _context.BaleRegistrationBarCodes
                        .Where(x => x.BaleRegistrationId == id)
                        .ToListAsync();
        } 
        public BaleRegistrationBarCode GetBarCode(int id)
        {
            return _context.BaleRegistrationBarCodes
                            .FirstOrDefault(x => x.BaleBarCodeId == id);
        } 
        public async Task<BaleRegistration> GetLastRegistration(int locationId, DateTime businessday)
        {
            return await _context.BaleRegistrations
                         .OrderByDescending(x => x.BaleRegistrationId)
                         .FirstOrDefaultAsync(x => x.IsActive == true && x.IsDeleted == false
                         && x.BusinessDay == businessday && x.LocationId == locationId);
        } 
        public async Task<BaleRegistration> GetByLocation(int Id)
        {
            return await _context.BaleRegistrations
                .FirstOrDefaultAsync(x => x.IsActive == true && x.IsDeleted == false && x.LocationId == Id);
        }

        public IEnumerable<BaleRegistration> GetAll()
        {
            throw new NotImplementedException();
        }
        public async Task<List<BaleRegistration>> GetAllBySearch(BaleSearchDto dto)
        {
            return await _context.BaleRegistrations
                        .Include(x => x.Location)
                        .Include(x => x.Grower)
                        .Where(x => x.IsActive == true && x.IsDeleted == false 
                          && x.LocationId == dto.LocationId
                          && x.BusinessDay == dto.PurchaseDate
                          && x.Status.ToLower().Trim() == (dto.Status == null ? "" : dto.Status.ToLower().Trim())
                          && (x.Grower.CNIC.ToLower().Trim() ==
                              (dto.GrowerCnic == null ? "" : dto.GrowerCnic.ToLower().Trim())
                              || x.RegistrationCode == (dto.RegisterationCode == null ? "" : dto.RegisterationCode)))
                        .ToListAsync();
        }
        public async Task<List<BaleRegistration>> GetAllByStatus(BaleSearchDto dto)
        {
            return await _context.BaleRegistrations
                        .Include(x => x.Location)
                        .Include(x => x.Grower)
                        .Where(x => x.IsActive == true && x.IsDeleted == false 
                          && x.LocationId == dto.LocationId
                          && x.BusinessDay == dto.PurchaseDate
                          && x.Status.ToLower().Trim() == (dto.Status == null ? "" : dto.Status.ToLower().Trim())
                          ).ToListAsync();
        }
        public async Task<List<BaleRegistration>> GetAllByRegistrationCode(BaleSearchDto dto)
        {
            return await _context.BaleRegistrations
                        .Include(x => x.Location)
                        .Include(x => x.Grower)
                        .Where(x => x.IsActive == true && x.IsDeleted == false 
                          && x.LocationId == dto.LocationId
                          && x.BusinessDay == dto.PurchaseDate
                          && (x.Grower.CNIC.ToLower().Trim() ==
                              (dto.GrowerCnic == null ? "" : dto.GrowerCnic.ToLower().Trim())
                              || x.RegistrationCode == (dto.RegisterationCode == null ? "" : dto.RegisterationCode))
                          ).ToListAsync();
        }
        public async Task<List<BaleRegisterationVoucher>> GetAllBaleVouchers(BaleVoucherSearchDto dto)
        {
            return await _context.BaleRegisterationVouchers
                        .Include(x => x.BaleRegistrationVoucherDetails)
                        .Where(x => x.IsActive == true && x.IsDeleted == false 
                          && x.PurchaseCenter == (dto.PurchaseCenter.ToLower().Trim()
                                                == null ? "" : dto.PurchaseCenter.ToLower().Trim())
                          && x.PurchaseDate >= (dto.PurchaseDate == null ? DateTime.Now : dto.PurchaseDate)
                          && x.PurchaseDate <= (dto.PaymentDate == null ? DateTime.Now : dto.PaymentDate)
                          && (x.GrowerCode.ToLower().Trim() ==
                              (dto.GrowerCode == null ? "" : dto.GrowerCode.ToLower().Trim())
                              || x.GrowerCnic.ToLower().Trim() ==
                                (dto.GrowerCnic == null ? "" : dto.GrowerCnic.ToLower().Trim())
                        )).ToListAsync();
        }
        public async Task<List<BaleRegisterationVoucher>> GetAllVoucherByLocation(BaleVoucherSearchDto dto)
        {
            return await _context.BaleRegisterationVouchers
                        .Include(x => x.Bank)
                        .Include(x => x.BankAccount)
                        .Include(x => x.BaleRegistrationVoucherDetails)
                        .Where(x => x.IsActive == true && x.IsDeleted == false 
                          && x.PurchaseCenter == (dto.PurchaseCenter.ToLower().Trim()
                                                == null ? "" : dto.PurchaseCenter.ToLower().Trim())
                          && x.PurchaseDate >= (dto.PurchaseDate == null ? DateTime.Now : dto.PurchaseDate)
                          && x.PurchaseDate <= (dto.PaymentDate == null ? DateTime.Now : dto.PaymentDate)
                        ).ToListAsync();
        } 
        public async Task<List<BaleRegisterationVoucher>> PaymentVouchersByPurchaseCenterandDate(PaymentSearchDto dto)
        {
            return await _context.BaleRegisterationVouchers
                        .Where(x => x.IsActive == true && x.IsDeleted == false 
                          && x.PurchaseCenter == dto.PurchaseCenter
                          && x.PaidDate.Date == Convert.ToDateTime(dto.PaymentDate).Date
                          && x.Status == "Paid"
                        ).ToListAsync();
        }
        public async Task<List<BaleRegisterationVoucher>> PaymentVouchersByPurchaseCenter(PaymentSearchDto dto)
        {
            return await _context.BaleRegisterationVouchers
                        .Where(x => x.IsActive == true && x.IsDeleted == false 
                          && x.PurchaseCenter == dto.PurchaseCenter
                          && x.Status == "Paid"
                        ).ToListAsync();
        }
        public async Task<List<BaleRegisterationVoucher>> PaymentVouchersByPaymentDate(PaymentSearchDto dto)
        {
            return await _context.BaleRegisterationVouchers
                        .Where(x => x.IsActive == true && x.IsDeleted == false 
                          && x.PaidDate.Date == (dto.PaymentDate == null ? DateTime.Now.Date : Convert.ToDateTime(dto.PaymentDate).Date) 
                          && x.Status == "Paid"
                          ).ToListAsync();
        }

        public List<BaleRegistrationBarCode> GetAllByLocation(BalePurchaseSearchDto dto)
        {
            return _context.BaleRegistrationBarCodes
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.Grower)
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.Location)
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.DayOpen)
                .Where(x => x.BaleRegistration.IsActive == true && x.BaleRegistration.IsDeleted == false
                        && x.BaleRegistration.DayOpenId == dto.DayOpenId && x.BaleRegistration.LocationId == dto.LocationId
                        && x.BaleRegistration.RegistrationCode == dto.RegisterationCode && x.GradeId > 0)
                .ToList();
        }
        public List<BaleRegistrationBarCode> GetAllByWeight(BalePurchaseSearchDto dto)
        {
            return _context.BaleRegistrationBarCodes
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.Grower)
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.Location)
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.DayOpen)
                .Where(x => x.BaleRegistration.IsActive == true && x.BaleRegistration.IsDeleted == false
                        && x.BaleRegistration.DayOpenId == dto.DayOpenId && x.BaleRegistration.LocationId == dto.LocationId
                        && x.BaleRegistration.RegistrationCode == dto.RegisterationCode && x.GradeId > 0 && x.IsWeighted == true)
                .ToList();
        }

        public async Task<BaleRegistration> NewLot(BalePurchaseSearchDto dto)
        {
            return await _context.BaleRegistrations
                        .Where(x => x.Status == "InProcess"
                               && x.IsActive == true && x.IsDeleted == false
                               && x.DayOpenId == dto.DayOpenId && x.LocationId == dto.LocationId)
                        .OrderBy(x => x.PurchaseDate)
                        .FirstOrDefaultAsync();
        }

        public async Task<BaleRegistrationBarCode> GetByBarCode(string barcode, string registerationcode)
        {
            return await _context.BaleRegistrationBarCodes
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.Grower)
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.Location)
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.DayOpen)
                .FirstOrDefaultAsync(x => x.BaleBarcode == barcode && x.BaleRegistration.RegistrationCode == registerationcode);
        }
        public async Task<BaleRegistrationBarCode> GetByBarCodeForGTN(string barcode, int locationid, int dayopenid)
        {
            return await _context.BaleRegistrationBarCodes
                .Include(x => x.BaleRegistration)
                .FirstOrDefaultAsync(x => x.BaleBarcode == barcode
                    && x.BaleRegistration.LocationId == locationid
                    && x.BaleRegistration.DayOpenId == dayopenid);
        }
        public async Task<BaleRegistrationBarCode> GetByBarCodeId(int id)
        {
            return await _context.BaleRegistrationBarCodes
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.Grower)
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.Location)
                .Include(x => x.BaleRegistration)
                    .ThenInclude(x => x.DayOpen)
                .FirstOrDefaultAsync(x => x.BaleBarCodeId == id);
        }
        #endregion

        #region Create
        public void Add(ref BaleRegistration entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(BaleRegistration entity)
        {
            if (_context != null)
            {

                await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<int> AddRegistrationAsync(BaleRegistration entity)
        {
            if (_context != null)
            {

                await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity.BaleRegistrationId;
            }
            else
            {
                return 0;
            }
        }

        public bool AddRange(IEnumerable<BaleRegistration> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(BaleRegistration entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(BaleRegistration entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(BaleRegistration entity)
        {
            if (_context != null)
            {

                _context.BaleRegistrations.Update(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<bool> UpdateBarCodeAsync(List<BaleRegistrationBarCode> entity)
        {
            if (_context != null)
            {

                _context.BaleRegistrationBarCodes.UpdateRange(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region Delete
        public void Delete(BaleRegistration entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(BaleRegistration entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(BaleRegistration entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteRange(BaleRegistration entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<BaleRegistration> entity)
        {
            throw new NotImplementedException();
        }


        #endregion

        #region Bale Bar Code Add
        public async Task<bool> AddBaleBarCode(BaleRegistrationBarCode entity)
        {
            if (_context != null)
            {
                await _context.BaleRegistrationBarCodes.AddAsync(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion 
        #region Bale Registration Voucher Section
        public async Task<BaleRegisterationVoucher> AddBaleRegisterationVoucher(BaleRegisterationVoucher entity)
        {
            if (_context != null)
            {
                await _context.BaleRegisterationVouchers.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            else
            {
                return null;
            }
        }
        #endregion

    }
}
