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
    public class ReClassificationGradeService : IRepository<ReClassificationGrade>
    {

        private readonly LeafDbContext _context;

        public ReClassificationGradeService(LeafDbContext context)
        {
            _context = context;
        }


        #region Read
        public ReClassificationGrade Get(int id)
        {
            return _context.ReClassificationGrades.Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefault(x => x.GradeId == id);
        }

        public async Task<ReClassificationGrade> CheckDuplicate(int id, string name)
        {
            if (id > 0)
            {
                return await _context.ReClassificationGrades.
                FirstOrDefaultAsync(x => x.GradeId != id && x.GradeDescription.ToLower().Trim() == name.ToLower().Trim()
                && x.IsActive == true && x.IsDeleted == false);
            }
            return await _context.ReClassificationGrades.
                FirstOrDefaultAsync(x => x.GradeDescription.ToLower().Trim() == name.ToLower().Trim()
                && x.IsActive == true && x.IsDeleted == false);
        }

        public IEnumerable<ReClassificationGrade> GetAll()
        {
            return _context.ReClassificationGrades.Where(x => x.IsActive == true && x.IsDeleted == false)
                 .OrderByDescending(x => x.GradeId).ToList();
        }
        #endregion

        #region Create
        public void Add(ref ReClassificationGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync(ReClassificationGrade entity)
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

        public bool AddRange(IEnumerable<ReClassificationGrade> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(ReClassificationGrade entity)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Update
        public void Update(ReClassificationGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(ReClassificationGrade entity)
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
        public void Delete(ReClassificationGrade entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(ReClassificationGrade entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(ReClassificationGrade entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteById(int id)
        {
            if (_context != null)
            {
                var check = await _context.ReClassificationGrades.FindAsync(id);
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

        public Task<bool> DeleteRange(ReClassificationGrade entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<ReClassificationGrade> entity)
        {
            throw new NotImplementedException();
        }
        #endregion

    }
}
