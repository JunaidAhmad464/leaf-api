using LPS_Context;
using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LPS_Services.Setup
{
    public class BranchService : IRepository<BankBranch>
    {
        private readonly LeafDbContext _context;
        public BranchService(LeafDbContext context)
        {
            _context = context;
        }

        #region Read

        //Both Method are Working
        public BankBranch Get(int id)
        {
            return _context.BankBranches.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.BranchID == id);
        }

        public async Task<BankBranch> CheckDuplicate(int id, string name)
        {
            if (id > 0)
            {
                return await _context.BankBranches.
                FirstOrDefaultAsync(x => x.BranchID != id && x.BranchName.ToLower().Trim() == name.ToLower().Trim()
                && x.IsActive == true && x.IsDeleted == false);
            }
            return await _context.BankBranches.
                FirstOrDefaultAsync(x => x.BranchName.ToLower().Trim() == name.ToLower().Trim()
                && x.IsActive == true && x.IsDeleted == false);
        }
        public IEnumerable<BankBranch> GetAll()
        {
            return _context.BankBranches.Include(x => x.Bank)
                 .OrderByDescending(x => x.BranchID)
                .Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
        }
        public IEnumerable<BankBranch> GetBankBranches(int id)
        {
            return _context.BankBranches.Where(x => x.BankID == id && x.IsActive == true && x.IsDeleted == false).ToList();
        }


        #endregion

        #region Create
        public bool Any(BankBranch entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(BankBranch entity)  //This Method is Working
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

        public void Add(ref BankBranch entity)
        {
            throw new NotImplementedException();
        }

        public bool AddRange(IEnumerable<BankBranch> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public void Delete(BankBranch entity)
        {
            if (_context != null)
            {
                _context.Remove(entity);
                _context.SaveChanges();
            }

        }

        public async Task<bool> DeleteAsync(BankBranch entity)
        {

            if (_context != null)
            {


                var result = await _context.BankBranches.FindAsync(entity.BranchID);
                if (result != null)
                {
                    result.IsActive = false;
                    result.IsDeleted = true;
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
        }  //This Method is Working

        public void DeleteByFlag(BankBranch entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.BankBranches.FindAsync(id);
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
        public Task<bool> DeleteRange(BankBranch entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<BankBranch> entity)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Update
        public void Update(BankBranch entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(BankBranch entity)
        {
            if (_context != null)
            {
                _context.Update(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion
    }
}
