using LPS_Context;
using LPS_DataModels.WareHouseMgt;
using LPS_Dtos.warehouse;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.Setup
{
    public class GTNService : IRepository<GTN>
    {
        private readonly LeafDbContext _context;

        public GTNService(LeafDbContext context)
        {
            _context = context;
        }
        public void Add(ref GTN entity)
        {
            throw new NotImplementedException();
        }

        public async Task<int> AddGTNAsync(GTN entity)
        {
            if (_context != null)
            {

                await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity.GTNId;
            }
            else
            {
                return 0;
            }
        }

        public Task<bool> AddAsync(GTN entity)
        {
            throw new NotImplementedException();
        }

        public bool AddRange(IEnumerable<GTN> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(GTN entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(GTN entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(GTN entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(GTN entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteRange(GTN entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<GTN> entity)
        {
            throw new NotImplementedException();
        }

        public GTN Get(int id)
        {
            return _context.GTNs
                .Include(x => x.Driver)
                .Include(x => x.Transport)
                .Include(x => x.GTNDetails)
                .FirstOrDefault(x => x.GTNId == id && x.IsActive == true 
                                && x.IsDeleted == false && x.IsGRNCreated == false);
        }
        public GTN GetById(int id)
        {
            return _context.GTNs.FirstOrDefault(x => x.GTNId == id && x.IsActive == true && x.IsDeleted == false);
        }
        public async Task<IEnumerable<GTN>> GTNByLocation(GTNSearchDto dto)
        {
            return await _context.GTNs
                .Include(x => x.Driver)
                .Include(x => x.Transport)
                .Include(x => x.GTNDetails)
                .Where(x => x.IsActive == true && x.IsDeleted == false && x.LocationId == dto.LocationId
                && x.GTNDate >= dto.FromDate && x.GTNDate <= dto.ToDate)
                .ToListAsync();
        }
        public GTN GetAuditById(int id)
        {
            return _context.GTNs
                .Include(x => x.Driver)
                .Include(x => x.Transport)
                .Include(x => x.GTNDetails)
                .FirstOrDefault(x => x.GTNId == id && x.IsActive == true 
                                && x.IsDeleted == false && x.IsAudited == false);
        }

        public IEnumerable<GTN> GetAll()
        {
            throw new NotImplementedException();
        }

        public void Update(GTN entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(GTN entity)
        {
            if (_context != null)
            {
                _context.Update(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
