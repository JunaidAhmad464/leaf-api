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
    public class CompanySignatoryService : IRepository<CompanySignatory>
    {
        private readonly LeafDbContext _context;

        public CompanySignatoryService(LeafDbContext context)
        {
            _context = context;
        }
        public void Add(ref CompanySignatory entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(CompanySignatory entity)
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

        public bool AddRange(IEnumerable<CompanySignatory> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(CompanySignatory entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(CompanySignatory entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(CompanySignatory entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(CompanySignatory entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.CompanySignatories.FindAsync(id);
                if (result != null)
                {
                    result.IsActive = false;
                    result.IsDeleted = true;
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

        public Task<bool> DeleteRange(CompanySignatory entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<CompanySignatory> entity)
        {
            throw new NotImplementedException();
        }

        public CompanySignatory Get(int id)
        {
            return _context.CompanySignatories.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.SignatoryId == id);
        }

        public IEnumerable<CompanySignatory> GetAll()
        {
            return _context.CompanySignatories.Include(x => x.Company).Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
        }
        public IEnumerable<CompanySignatory> GetAllByCompany(int id)
        {
            return _context.CompanySignatories.Include(x => x.Company)
                .Where(x => x.IsActive == true && x.IsDeleted == false && x.CompanyId == id).ToList();
        }
        public async Task<CompanySignatory> GetByCompany(int id)
        {
            return await _context.CompanySignatories.Where(x => x.IsActive == true && x.IsDeleted == false && x.CompanyId == id).FirstOrDefaultAsync();
        }

        public void Update(CompanySignatory entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(CompanySignatory entity)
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
