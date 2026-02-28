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
    public class GLTService: IRepository<GLT>
    {
        private readonly LeafDbContext _context;

        public GLTService(LeafDbContext context)
        {
            _context = context;
        }

        public void Add(ref GLT entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(GLT entity)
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
        public async Task<int> AddGLTAsync(GLT entity)
        {
            if (_context != null)
            {

                await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity.Id;
            }
            else
            {
                return 0;
            }
        }

        public bool AddRange(IEnumerable<GLT> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(GLT entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(GLT entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(GLT entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(GLT entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var check = await _context.GLTs.FindAsync(id);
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

        public Task<bool> DeleteRange(GLT entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<GLT> entity)
        {
            throw new NotImplementedException();
        }

        public GLT Get(int id)
        {
            return _context.GLTs.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<GLT> GetAll()
        {
            return _context.GLTs.Where(x => x.IsActive == true && x.IsDeleted == false).OrderByDescending(x => x.Id).ToList();
        }

        public async Task<GLT> GetLastGLT()
        {
            return await _context.GLTs.OrderByDescending(x => x.Id).FirstOrDefaultAsync();
        }

        public void Update(GLT entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(GLT entity)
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
    }
}
