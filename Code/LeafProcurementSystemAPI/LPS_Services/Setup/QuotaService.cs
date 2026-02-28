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
    public class QuotaService : IRepository<Quota>
    {
        private readonly LeafDbContext _context;

        public QuotaService(LeafDbContext Context)
        {
            _context = Context;
        }


        #region Read
        public Quota Get(int id)
        {
            return _context.Quotas.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.QuotaId == id);
        }

        public IEnumerable<Quota> GetAll()
        {
            return _context.Quotas.Include(x => x.Location).Where(x => x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.QuotaId).ToList();
        }
        public async Task<Quota> GetbyLocation(int id)
        {
            return await _context.Quotas
                .Where(x => x.IsActive == true && x.IsDeleted == false && x.LocationId == id)
                .FirstOrDefaultAsync();
        }
        #endregion

        #region Create
        public void Add(ref Quota entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(Quota entity)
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

        public bool AddRange(IEnumerable<Quota> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(Quota entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(Quota entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(Quota entity)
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

        #region Delete
        public void Delete(Quota entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Quota entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(Quota entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var check = await _context.Quotas.FindAsync(id);
                if (check != null)
                {
                    check.IsActive = false;
                    check.IsDeleted = true;
                    check.IsSync = false;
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

        public Task<bool> DeleteRange(Quota entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<Quota> entity)
        {
            throw new NotImplementedException();
        }
        #endregion









    }
}
