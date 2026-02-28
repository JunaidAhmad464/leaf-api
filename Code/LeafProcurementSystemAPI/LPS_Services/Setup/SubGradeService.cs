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
    public class SubGradeService : IRepository<SubGrade>
    {

        private readonly LeafDbContext _context;
        public SubGradeService(LeafDbContext leafDbContext)
        {
            _context = leafDbContext;
        }

        #region Read
        public SubGrade Get(int id)
        {
            return _context.SubGrades.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.SubGradeID == id);
        }
        public async Task<SubGrade> CheckDuplicate(int id, string name, int locationId)
        {
            if (id > 0)
            {
                return await _context.SubGrades
                    .Include(x => x.Grade)
                    .FirstOrDefaultAsync(x => x.SubGradeID != id 
                && x.SubGradeDescription.ToLower().Trim() == name.ToLower().Trim()
                && x.Grade.LocationId == locationId
                && x.IsActive == true && x.IsDeleted == false);
            }
            return await _context.SubGrades
                .Include(x => x.Grade)
                .FirstOrDefaultAsync(x => x.SubGradeDescription.ToLower().Trim() == name.ToLower().Trim()
                 && x.Grade.LocationId == locationId
                && x.IsActive == true && x.IsDeleted == false);
        }
        public IEnumerable<SubGrade> GetAll()
        {
            return _context.SubGrades.Include(x => x.Grade).Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
        }  
        public IEnumerable<SubGrade> GetAllByLocation(int id)
        {
            return _context.SubGrades.Include(x => x.Grade)
                .Where(x => x.Grade.LocationId == id && x.SubGradeDescription != "RBG"
                && x.SubGradeDescription != "RBC" 
                && x.IsActive == true 
                && x.IsDeleted == false)
                .ToList();
        } 
        public IEnumerable<SubGrade> GetAllByGrade(int id)
        {
            return _context.SubGrades
                .Include(x => x.Grade)
                .Where(x => x.IsActive == true && x.IsDeleted == false && x.GradeID == id).ToList();
        }
        public async Task<SubGrade> GetByGrade(int id)
        {
            return await _context.SubGrades
                .Where(x => x.IsActive == true && x.IsDeleted == false && x.GradeID == id)
                .FirstOrDefaultAsync();
        }
        #endregion

        #region Create
        public void Add(ref SubGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(SubGrade entity)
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

        public bool AddRange(IEnumerable<SubGrade> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(SubGrade entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public void Delete(SubGrade entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(SubGrade entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(SubGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.SubGrades.FindAsync(id);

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

        public Task<bool> DeleteRange(SubGrade entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<SubGrade> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(SubGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(SubGrade entity)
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
