using LPS_Context;
using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.Setup
{
    public class GLTSubGradeService: IRepository<GLTSubGrade>
    {
        private readonly LeafDbContext _context;
        public GLTSubGradeService(LeafDbContext leafDbContext)
        {
            _context = leafDbContext;
        }

        #region Read
        public GLTSubGrade Get(int id)
        {
            return _context.GLTSubGrades.FirstOrDefault(x => x.SubGradeId == id 
            && x.IsActive == true && x.IsDeleted == false);
        }
        public async Task<GLTSubGrade> CheckDuplicate(int id, string name, int locationId)
        {
            if (id > 0)
            {
                return await _context.GLTSubGrades
                    .Include(x => x.GLTGrade)
                .FirstOrDefaultAsync(x => x.SubGradeId != id 
                && x.SubGradeDescription.ToLower().Trim() == name.ToLower().Trim()
                && x.GLTGrade.GLTId == locationId
                && x.IsActive == true && x.IsDeleted == false);
            }
            return await _context.GLTSubGrades
                 .Include(x => x.GLTGrade)
                .FirstOrDefaultAsync(x => x.SubGradeDescription.ToLower().Trim() == name.ToLower().Trim()
                 && x.GLTGrade.GLTId == locationId
                && x.IsActive == true && x.IsDeleted == false);
        }
        public IEnumerable<GLTSubGrade> GetAll()
        {
            return _context.GLTSubGrades.Include(x => x.GLTGrade)
                .Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
        }
        public IEnumerable<GLTSubGrade> GetAllByLocation(int id)
        {
            return _context.GLTSubGrades.Include(x => x.GLTGrade)
                .Where(x => x.GLTGrade.GLTId == id && x.IsActive == true
                && x.IsDeleted == false)
                .ToList();
        }
        public IEnumerable<GLTSubGrade> GetAllByGrade(int id)
        {
            return _context.GLTSubGrades
                .Include(x => x.GLTGrade)
                .Where(x => x.IsActive == true && x.IsDeleted == false && x.GradeId == id).ToList();
        }
        public async Task<GLTSubGrade> GetByGrade(int id)
        {
            return await _context.GLTSubGrades
                .Where(x => x.IsActive == true && x.IsDeleted == false && x.GradeId == id)
                .FirstOrDefaultAsync();
        }
        #endregion

        #region Create
        public void Add(ref GLTSubGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(GLTSubGrade entity)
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

        public bool AddRange(IEnumerable<GLTSubGrade> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(GLTSubGrade entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public void Delete(GLTSubGrade entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(GLTSubGrade entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(GLTSubGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.GLTSubGrades.FindAsync(id);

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

        public Task<bool> DeleteRange(GLTSubGrade entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<GLTSubGrade> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(GLTSubGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(GLTSubGrade entity)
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
