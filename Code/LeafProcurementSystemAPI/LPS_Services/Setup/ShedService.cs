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
    public class ShedService : IRepository<Shed>
    {
        private LeafDbContext _context;
        public ShedService(LeafDbContext leafDbContext)
        {
            _context = leafDbContext;
        }

        #region Read

        public Shed Get(int id)
        {
            return _context.Sheds.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.ShedId == id);
        }
        public IEnumerable<Shed> GetAll()
        {
            return _context.Sheds.Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
        }
        public IEnumerable<Shed> GetAllByLocation(int id)
        {
            return _context.Sheds
                .Include(x => x.Location)
                .Where(x => x.IsActive == true && x.IsDeleted == false && x.LocationId == id).ToList();
        }
        public async Task<Shed> GetbyShed(int id)
        {
            return await _context.Sheds
                .Where(x => x.IsActive == true && x.IsDeleted == false && x.LocationId == id)
                .FirstOrDefaultAsync();
        }
        public async Task<int> GetShedCode(int id)
        {
            var list = await _context.Sheds.Where(x => x.LocationId == id).ToListAsync();
            return list.Count();
        }
        



        #endregion

        #region Create
        public void Add(ref Shed entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(Shed entity)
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

        public bool AddRange(IEnumerable<Shed> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(Shed entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update

        public void Update(Shed entity)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> UpdateAsync(Shed entity)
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
        public void Delete(Shed entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Shed entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(Shed entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var check = _context.Sheds.Find(id);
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

        public Task<bool> DeleteRange(Shed entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<Shed> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

    }
}
