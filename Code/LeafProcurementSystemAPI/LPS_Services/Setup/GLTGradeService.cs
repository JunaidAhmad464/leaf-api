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
    public class GLTGradeService: IRepository<GLTGrade>
    {
        public readonly LeafDbContext _context;

        public GLTGradeService(LeafDbContext leafDbContext)
        {
            _context = leafDbContext;
        }

        #region Read

        public GLTGrade Get(int id)
        {
            return _context.GLTGrades
                .FirstOrDefault(x => x.GradeId == id && x.IsActive == true && x.IsDeleted == false);
        }
        public async Task<GLTGrade> CheckDuplicate(int id, string name, int locationId)
        {
            if (id > 0)
            {
                return await _context.GLTGrades.
                FirstOrDefaultAsync(x => x.GradeId != id 
                && x.GradeDescription.ToLower().Trim() == name.ToLower().Trim()
                && x.GLTId == locationId
                && x.IsActive == true && x.IsDeleted == false);
            }
            return await _context.GLTGrades.
                FirstOrDefaultAsync(x => x.GradeDescription.ToLower().Trim() == name.ToLower().Trim()
                && x.GLTId == locationId
                && x.IsActive == true && x.IsDeleted == false);
        }
        public IEnumerable<GLTGrade> GetAll()
        {
            return _context.GLTGrades
                .Include(x => x.GLT)
                .Where(x => x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.GradeId).ToList();
        }
        public IEnumerable<GLTGrade> GetAllByGLT(int id)
        {
            return _context.GLTGrades
                .Include(x => x.GLT)
                .Where(x => x.GLTId == id &&
                    x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.GradeId).ToList();
        }

        #endregion

        #region Create

        public void Add(ref GLTGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(GLTGrade entity)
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

        public bool AddRange(IEnumerable<GLTGrade> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(GLTGrade entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Delete
        public void Delete(GLTGrade entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(GLTGrade entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(GLTGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var result = await _context.GLTGrades.FindAsync(id);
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

        public Task<bool> DeleteRange(GLTGrade entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<GLTGrade> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(GLTGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(GLTGrade entity)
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
