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
    public class GRNService : IRepository<GRN>
    {
        private readonly LeafDbContext _context;

        public GRNService(LeafDbContext context)
        {
            _context = context;
        }
        public void Add(ref GRN entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> AddAsync(GRN entity)
        {
            throw new NotImplementedException();
        }
        public async Task<int> AddGRNAsync(GRN entity)
        {
            if (_context != null)
            {

                await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity.GRNId;
            }
            else
            {
                return 0;
            }
        }

        public bool AddRange(IEnumerable<GRN> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(GRN entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(GRN entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(GRN entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(GRN entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteRange(GRN entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<GRN> entity)
        {
            throw new NotImplementedException();
        }

        public GRN Get(int id)
        {
            throw new NotImplementedException();
        }
        public async Task<IEnumerable<GRN>> GetGRNByLocation(GRNSearchDto dto)
        {
            return await _context.GRNs
                    .Include(x => x.GTN)
                        .ThenInclude(x => x.GTNDetails)
                    .Include(x => x.GRNDetails)
                    .Where(x => x.IsActive == true && x.IsDeleted == false 
                           && x.CurrentLocationId == dto.LocationId
                           && x.GRNDate == dto.GrnDate)
                    .ToListAsync();
        }

        public IEnumerable<GRN> GetAll()
        {
            throw new NotImplementedException();
        }

        public void Update(GRN entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(GRN entity)
        {
            throw new NotImplementedException();
        }
    }
}
