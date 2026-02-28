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
    public class LocationService : IRepository<Location>
    {
        private readonly LeafDbContext _context;

        public LocationService(LeafDbContext leafDbContext)
        {
            _context = leafDbContext;

        }

        #region Read
        public Location Get(int id)
        {
            return _context.Locations.Where(x => x.IsActive == true && x.IsDeleted != true).FirstOrDefault(x => x.LocationId == id);
        }
        public async Task<Location> GetLastLocation()
        {
            return await _context.Locations.OrderByDescending(x => x.LocationId).FirstOrDefaultAsync();
        }

        public IEnumerable<Location> GetAll()
        {
            return _context.Locations
                .Include(x => x.Company)
                .Include(x => x.Bank)
                .Include(x => x.BankBranch)
                .OrderByDescending(x => x.LocationId)
                .Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
        }

        #endregion

        #region Create
        public void Add(ref Location entity)
        {
            throw new NotImplementedException();
        }

        public async Task<int> AddAsync(Location entity)
        {
            if (_context != null)
            {
                await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity.LocationId;
            }
            else
            {
                return 0;
            }
        }

        public bool AddRange(IEnumerable<Location> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(Location entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public void Delete(Location entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Location entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(Location entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {

            if (_context != null)
            {
                var check = await _context.Locations.FindAsync(id);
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

        public Task<bool> DeleteRange(Location entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<Location> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(Location entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(Location entity)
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

        Task<bool> IRepository<Location>.AddAsync(Location entity)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
