using LPS_Context;
using LPS_DataModels.Administration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.Administration
{
    public class TransportService : IRepository<Transport>
    {
        #region Properties
        private LeafDbContext _context;
        #endregion

        #region Constructor
        public TransportService(LeafDbContext context)
        {
            _context = context;
        }
        #endregion

        #region Read Method

        public Transport Get(int id)
        {
            return _context.Transports.Where(x => x.Id == id).FirstOrDefault();
        }

        public IEnumerable<Transport> GetAll()
        {
            return _context.Transports.Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
        }

        #endregion

        #region Create
        public void Add(ref Transport entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(Transport entity)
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

        public bool AddRange(IEnumerable<Transport> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(Transport entity)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Update
        public void Update(Transport entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(Transport entity)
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
        public void Delete(Transport entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Transport entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(Transport entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.Transports.FindAsync(id);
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

        public Task<bool> DeleteRange(Transport entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<Transport> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

    }
}
