using LPS_Context;
using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.Setup
{
    public class CashierService: IRepository<Cashier>
    {
        private readonly LeafDbContext _context;
        public CashierService(LeafDbContext context)
        {
            _context = context;
        }

        #region Read

        //Both Method are Working
        public Cashier Get(int id)
        {
            return _context.Cashiers.FirstOrDefault(x => x.Id == id && x.IsActive == true && x.IsDeleted == false);
        } 
        public async Task<Cashier> GetLastCashier()
        {
            return await _context.Cashiers.OrderByDescending(x => x.Id).FirstOrDefaultAsync();
        }
        public IEnumerable<Cashier> GetAll()
        {
            return _context.Cashiers.Where(x => x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.Id).ToList();
        }

        #endregion

        #region Create
        public void Add(ref Cashier entity)
        {

        }

        public async Task<bool> AddAsync(Cashier entity)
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

        public bool AddRange(IEnumerable<Cashier> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(Cashier entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public void Delete(Cashier entity)
        {
            throw new NotImplementedException();

        }

        public Task<bool> DeleteAsync(Cashier entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(Cashier entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.Cashiers.FindAsync(id);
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

        public Task<bool> DeleteRange(Cashier entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<Cashier> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(Cashier entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(Cashier entity)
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
