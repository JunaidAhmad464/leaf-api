using LPS_Context;
using LPS_DataModels.Setup;
using LPS_Dtos.Setup.DriverDto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.Setup
{
    public class DriverService : IRepository<Driver>
    {
        private readonly LeafDbContext _context;
        public DriverService(LeafDbContext leafDbContext)
        {
            _context = leafDbContext;
        }

        #region Read
        public Driver Get(int id)
        {
            return _context.Drivers.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.DriverId == id);
        }
        public Driver GetByLocation(int id, int locationId)
        {
            return _context.Drivers.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.DriverId == id && x.LocationId == locationId);
        }
        public IEnumerable<Driver> GetAll()
        {
            return _context.Drivers
                .Include(x => x.Location)
                .Where(x => x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.DriverId).ToList();
        }
        public IEnumerable<Driver> GetAllByLocation(int id)
        {
            return _context.Drivers
                .Include(x => x.Location)
                .Where(x => x.LocationId == id &&
                x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.DriverId).ToList();
        }
        public async Task<Driver> GetLastDriver(int id)
        {
            return await _context.Drivers
                .Where(x => x.LocationId == id)
                .OrderByDescending(x => x.DriverId).FirstOrDefaultAsync();
        }
        public async Task<Driver> GetByDriver(int id)
        {
            return await _context.Drivers.Where(x => x.IsActive == true && x.IsDeleted == false && x.LocationId == id).FirstOrDefaultAsync();
        }
        public async Task<List<Driver>> SearchDriver(DriverSearchDto drDto)
        {
            var res = await _context.Drivers
                .Where(x => x.IsActive == true && x.IsDeleted == false
                      && (x.DriverCode == (drDto.DriverCode == null ? "" : drDto.DriverCode)
                      || x.Name.ToLower().Trim() == (drDto.DriverName == null ? "" : drDto.DriverName.ToLower().Trim())
                      || x.CNIC.ToLower().Trim() == (drDto.DriverCnic == null ? "" : drDto.DriverCnic.ToLower().Trim())
                      || x.Mobile.ToLower().Trim() == (drDto.DriverContact == null ? "" : drDto.DriverContact.ToLower().Trim()))
                ).ToListAsync();
            return res;
        }
        public async Task<Driver> GetDriverByCNIC(string cnic)
        {
            return await _context.Drivers
                .FirstOrDefaultAsync(x => x.CNIC.ToLower().Trim() == cnic.ToLower().Trim());
        }
        #endregion

        #region Create
        public void Add(ref Driver entity)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> AddAsync(Driver entity)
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
        public bool AddRange(IEnumerable<Driver> entity)
        {
            throw new NotImplementedException();
        }
        public bool Any(Driver entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public void Delete(Driver entity)
        {
            throw new NotImplementedException();
        }
        public Task<bool> DeleteAsync(Driver entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(Driver entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.Drivers.FindAsync(id);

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

        public Task<bool> DeleteRange(Driver entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<Driver> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(Driver entity)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> UpdateAsync(Driver entity)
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
