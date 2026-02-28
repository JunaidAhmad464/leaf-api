using LPS_Context;
using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LPS_Services.Setup
{
    public class AccountService : IRepository<BankAccount>
    {
        private readonly LeafDbContext _context;
        public AccountService(LeafDbContext context)
        {
            _context = context;
        }

        #region Read

        //Both Method are Working
        public BankAccount Get(int id)
        {
            return _context.BankAccounts.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.AccountID == id);
        }

        public async Task<BankAccount> CheckDuplicate(int id, string name)
        {
            if (id > 0)
            {
                return await _context.BankAccounts.
                FirstOrDefaultAsync(x => x.AccountID != id && x.AccountNumber.ToLower().Trim() == name.ToLower().Trim()
                && x.IsActive == true && x.IsDeleted == false);
            }
            return await _context.BankAccounts.
                FirstOrDefaultAsync(x => x.AccountNumber.ToLower().Trim() == name.ToLower().Trim()
                && x.IsActive == true && x.IsDeleted == false);
        }
        public IEnumerable<BankAccount> GetAll()
        {
            return _context.BankAccounts
                    .Include(x => x.Bank)
                    .Include(x => x.BankBranch)
                    .Where(x => x.IsActive == true && x.IsDeleted == false)
                    .OrderByDescending(x => x.AccountID)
                    .ToList();
        }
        public IEnumerable<BankAccount> GetAccountByBranch(int id)
        {
            return _context.BankAccounts
                    .Where(x => x.IsActive == true && x.IsDeleted == false && x.BranchID == id)
                    .ToList();
        }
        public async Task<BankAccount> GetbyBranch(int id)
        {
            return await _context.BankAccounts
                .Include(x => x.BankBranch)
                .Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefaultAsync(x => x.BranchID == id);
        }
        #endregion

        #region Create
        public void Add(ref BankAccount entity)
        {

        }

        public async Task<bool> AddAsync(BankAccount entity)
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
        } //This Method is Working

        public bool AddRange(IEnumerable<BankAccount> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(BankAccount entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public void Delete(BankAccount entity)
        {
            if (_context != null)
            {
                _context.Remove(entity);
                _context.SaveChanges();
            }

        }

        public Task<bool> DeleteAsync(BankAccount entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(BankAccount entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id) //This Method is Working
        {
            if (_context != null)
            {
                var result = await _context.BankAccounts.FindAsync(id);
                if (result != null)
                {
                    result.IsActive = false;
                    result.IsDeleted = true;
                    result.IsSync = false;
                    await _context.SaveChangesAsync();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public Task<bool> DeleteRange(BankAccount entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<BankAccount> entity)
        {
            throw new NotImplementedException();
        }

        
        #endregion

        #region Update
        public void Update(BankAccount entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(BankAccount entity)
        {
            if (_context != null)
            {

                var result = await _context.BankAccounts.FindAsync(entity.AccountID);
                if (result != null)
                {
                    _context.BankAccounts.Update(result);
                    await _context.SaveChangesAsync();
                }
                return true;
            }
            else
            {
                return false;
            }
        } //This Method is Working

        

        #endregion


    }
}
