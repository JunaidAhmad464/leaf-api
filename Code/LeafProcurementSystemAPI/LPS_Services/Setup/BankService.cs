using LPS_Context;
using LPS_DataModels.Setup;
using LPS_Dtos.Setup.BankDtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LPS_Services.Setup
{
    public class BankService : IRepository<Bank>
    {
        private readonly LeafDbContext _context;
        public BankService(LeafDbContext context)
        {
            _context = context;
        }

        #region Read

        //Both Method are Working
        public Bank Get(int id)
        {
            return _context.Banks.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.BankID == id);
        } 
        public async Task<Bank> CheckDuplicate(int id, string name)
        {
            if (id > 0)
            {
                return await _context.Banks.
                FirstOrDefaultAsync(x => x.BankID != id && x.BankName.ToLower().Trim() == name.ToLower().Trim()
                && x.IsActive == true && x.IsDeleted == false);
            }
            return await _context.Banks.
                FirstOrDefaultAsync(x => x.BankName.ToLower().Trim() == name.ToLower().Trim()
                && x.IsActive == true && x.IsDeleted == false);
        }
        public IEnumerable<Bank> GetAll()
        {
            return _context.Banks.Where(x => x.IsActive == true && x.IsDeleted == false).OrderByDescending(x => x.BankID).ToList();
        }        

        #endregion

        #region Create
        public void Add(ref Bank entity)
        {

        }

        public async Task<bool> AddAsync(Bank entity)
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

        public bool AddRange(IEnumerable<Bank> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(Bank entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public void Delete(Bank entity)
        {
            throw new NotImplementedException();

        }

        public  Task<bool> DeleteAsync(Bank entity)
        {
            throw new NotImplementedException();
        } 

        public void DeleteByFlag(Bank entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.Banks.FindAsync(id);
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

        public Task<bool> DeleteRange(Bank entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<Bank> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(Bank entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(Bank entity)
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
