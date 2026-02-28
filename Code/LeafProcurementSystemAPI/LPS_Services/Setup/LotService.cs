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
    public class LotService : IRepository<Lot>
    {

        private readonly LeafDbContext _context;

        public LotService(LeafDbContext Context)
        {
            _context = Context;
        }

        #region Read

        public Lot Get(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Lot> GetLotByLocation(int id)
        {
            return await _context.Lots
                   .Where(x => x.IsActive == true && x.IsDeleted == false && x.LocationId == id)
                   .OrderByDescending(x => x.LotId)
                   .FirstOrDefaultAsync();
        }
        public async Task<Lot> GetActiveLotSize(int id)
        {
            return await _context.Lots
                   .Where(x => x.IsActive == true && x.IsDeleted == false && x.LocationId == id)
                   .OrderByDescending(x => x.LotId)
                   .FirstOrDefaultAsync();
        }

        public IEnumerable<Lot> GetAll()
        {
            return _context.Lots.Where(x => x.IsActive == true && x.IsDeleted == false).OrderByDescending(x => x.LotId).ToList();
        }
        #endregion

        #region Create
        public void Add(ref Lot entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(Lot entity)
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

        public bool AddRange(IEnumerable<Lot> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(Lot entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(Lot entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public bool Any(Lot entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(Lot entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Lot entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(Lot entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteRange(Lot entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<Lot> entity)
        {
            throw new NotImplementedException();
        }
        #endregion


    }
}
