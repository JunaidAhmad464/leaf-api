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
    public class WareHouseService : IRepository<WareHouse>
    {
        private readonly LeafDbContext _context;


        public WareHouseService(LeafDbContext context)
        {
            _context = context;
        }


        #region Read
        public WareHouse Get(int Id)
        {
            return _context.WareHouses.FirstOrDefault(x => x.WareHouseId == Id && x.IsActive == true && x.IsDeleted == false);
        }
        public IEnumerable<WareHouse> GetAll()
        {
            return _context.WareHouses.Include(x => x.Type).Where(x => x.IsActive == true && x.IsDeleted == false)
                 .OrderByDescending(x => x.WareHouseId).ToList();
        } 
        public IEnumerable<WareHouse> GetAllByMain()
        {
            return _context.WareHouses.Include(x => x.Type)
                    .Where(x => x.IsActive == true && x.IsDeleted == false && x.Type.Name == "Main").ToList();
        }  
        public IEnumerable<WareHouse> GetAllGLTWarehouse()
        {
            return _context.WareHouses.Include(x => x.Type)
                    .Where(x => x.IsActive == true && x.IsDeleted == false && x.Type.Name == "GLT").ToList();
        } 
        public IEnumerable<LPS_DataModels.Setup.Type> GetAllTypes()
        {
            return _context.Types.ToList();
        }

        public async Task<WareHouse> GetLastWareHouse()
        {
            return await _context.WareHouses.OrderByDescending(x => x.WareHouseId).FirstOrDefaultAsync();
        }
        #endregion

        #region Create
        public void Add(ref WareHouse entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(WareHouse entity)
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
        public async Task<int> AddWareHouseAsync(WareHouse entity)
        {
            if (_context != null)
            {

                await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity.WareHouseId;
            }
            else
            {
                return 0;
            }
        }

        public bool AddRange(IEnumerable<WareHouse> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(WareHouse entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update

        public void Update(WareHouse entity)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> UpdateAsync(WareHouse entity)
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
        public void Delete(WareHouse entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(WareHouse entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(WareHouse entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {

            if (_context != null)
            {

                var result = await _context.WareHouses.FindAsync(id);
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

        public Task<bool> DeleteRange(WareHouse entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<WareHouse> entity)
        {
            throw new NotImplementedException();
        }

        #endregion

    }
}
