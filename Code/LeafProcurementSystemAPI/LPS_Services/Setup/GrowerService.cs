using LPS_Context;
using LPS_DataModels.Procurement;
using LPS_DataModels.Setup;
using LPS_Dtos.Setup.GrowerDtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.Setup
{
    public class GrowerService : IRepository<Grower>
    {
        private readonly LeafDbContext _context;
        public GrowerService(LeafDbContext leafDbContext)
        {
            _context = leafDbContext;
        }

        #region Read
        public Grower Get(int id)
        {
            return _context.Growers.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.GrowerID == id);
        }
        public IEnumerable<Grower> GetAll()
        {
            return _context.Growers
                .Include(x => x.Location)
                .Where(x => x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.GrowerID).ToList();
        }
        public IEnumerable<Grower> GetAllByLocation(int id)
        {
            return _context.Growers
                .Include(x => x.Location)
                .Where(x => x.LocationId == id &&  
                x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.GrowerID).ToList();
        }
        public async Task<Grower> GetLastGrower(int id)
        {
            return await _context.Growers
                .Where(x => x.LocationId == id)
                .OrderByDescending(x => x.GrowerID).FirstOrDefaultAsync();
        }
        public async Task<Grower> GetByGrower(int id)
        {
            return await _context.Growers.Where(x => x.IsActive == true && x.IsDeleted == false && x.LocationId == id).FirstOrDefaultAsync();
        }
        public async Task<List<Grower>> SearchGrower(GrowerSearchDto grDto)
        {
            var res = await _context.Growers
                .Where(x => x.IsActive == true && x.IsDeleted == false
                      && (x.GrowerCode == (grDto.GrowerCode == null ? "" : grDto.GrowerCode)
                      || x.Name.ToLower().Trim() == (grDto.GrowerName == null ? "" :  grDto.GrowerName.ToLower().Trim())
                      || x.CNIC.ToLower().Trim() == (grDto.GrowerCnic == null ? "" : grDto.GrowerCnic.ToLower().Trim())
                      || x.Contact.ToLower().Trim() == (grDto.GrowerContact == null ? "" : grDto.GrowerContact.ToLower().Trim()))
                ).ToListAsync();
            return res;
        }
        public async Task<Grower> GetGrowerByCNIC(string cnic, int locationId)
        {
            return await _context.Growers
                .FirstOrDefaultAsync(x => x.CNIC.ToLower().Trim() == cnic.ToLower().Trim() && x.LocationId == locationId);
        }
        #endregion

        #region Create
        public void Add(ref Grower entity)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> AddAsync(Grower entity)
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
        public bool AddRange(IEnumerable<Grower> entity)
        {
            throw new NotImplementedException();
        }
        public bool Any(Grower entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public void Delete(Grower entity)
        {
            throw new NotImplementedException();
        }
        public Task<bool> DeleteAsync(Grower entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(Grower entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.Growers.FindAsync(id);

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

        public Task<bool> DeleteRange(Grower entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<Grower> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(Grower entity)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> UpdateAsync(Grower entity)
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
