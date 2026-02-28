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
    public class CompanyService : IRepository<Company>
    {
        private readonly LeafDbContext _context;

        public CompanyService(LeafDbContext context)
        {
            _context = context;
        }
        public void Add(ref Company entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(Company entity)
        {
            if(_context != null)
            {
                await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
                return true;
            }else
            {
                return false;
            }
        }

        public bool AddRange(IEnumerable<Company> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(Company entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(Company entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Company entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(Company entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.Companies.FindAsync(id);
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

        public Task<bool> DeleteRange(Company entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<Company> entity)
        {
            throw new NotImplementedException();
        }

        public Company Get(int id)
        {
            return _context.Companies.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.CompanyId == id);
        }
        public async Task<Company> GetLastCompany()
        {
            return await _context.Companies.OrderByDescending(x => x.CompanyId).FirstOrDefaultAsync();
        }

        public IEnumerable<Company> GetAll()
        {
            return _context.Companies.Where(x => x.IsActive == true && x.IsDeleted == false).OrderByDescending(x => x.CompanyId).ToList();
        }

        public void Update(Company entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(Company entity)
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
