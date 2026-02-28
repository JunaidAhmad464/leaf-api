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
    public class GradeService : IRepository<Grade>
    {
        public readonly LeafDbContext _context;

        public GradeService(LeafDbContext leafDbContext)
        {
            _context = leafDbContext;
        }

        #region Read

        public Grade Get(int id)
        {
            return _context.Grades
                .Where(x => x.IsActive == true && x.IsDeleted == false)
                .FirstOrDefault(x => x.GradeID == id);
        }
        public async Task<Grade> CheckDuplicate(int id, string name, int locationId)
        {
            if (id > 0)
            {
                return await _context.Grades.
                FirstOrDefaultAsync(x => x.GradeID != id 
                && x.GradeDescription.ToLower().Trim() == name.ToLower().Trim()
                && x.LocationId == locationId
                && x.IsActive == true && x.IsDeleted == false);
            }
            return await _context.Grades.
                FirstOrDefaultAsync(x => x.GradeDescription.ToLower().Trim() == name.ToLower().Trim()
                && x.LocationId == locationId
                && x.IsActive == true && x.IsDeleted == false);
        }
        public IEnumerable<Grade> GetAll()
        {
            return _context.Grades
                .Include(x => x.Location)
                .Where(x => x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.GradeID).ToList();
        }
        public IEnumerable<Grade> GetAllByLocation(int id)
        {
            return _context.Grades
                .Include(x => x.Location)
                .Where(x => x.LocationId == id &&
                    x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.GradeID).ToList();
        }

        #endregion

        #region Create

        public void Add(ref Grade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(Grade entity)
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
        }  //This Method is Working

        public bool AddRange(IEnumerable<Grade> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(Grade entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public void Delete(Grade entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Grade entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(Grade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.Grades.FindAsync(id);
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

        public Task<bool> DeleteRange(Grade entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<Grade> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(Grade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(Grade entity)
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
