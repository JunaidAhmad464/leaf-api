using LPS_Context;
using LPS_DataModels.AuditManagement;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.AuditManagement
{
    public class GoodsReceiveAuditService : IRepository<GoodsReceiveAudit>
    {
        private readonly LeafDbContext _context;

        public GoodsReceiveAuditService(LeafDbContext context)
        {
            _context = context;
        }
        public void Add(ref GoodsReceiveAudit entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> AddAsync(GoodsReceiveAudit entity)
        {
            throw new NotImplementedException();
        } 
        public async Task<int> AddAuditAsync(GoodsReceiveAudit entity)
        {
            if (_context != null)
            {

                await _context.AddAsync(entity);
                await _context.SaveChangesAsync();
                return entity.GoodsReceiveAuditId;
            }
            else
            {
                return 0;
            }
        }

        public bool AddRange(IEnumerable<GoodsReceiveAudit> entity)
        {
            throw new NotImplementedException();
        }

        public bool Any(GoodsReceiveAudit entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(GoodsReceiveAudit entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(GoodsReceiveAudit entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteByFlag(GoodsReceiveAudit entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteRange(GoodsReceiveAudit entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteRange(IEnumerable<GoodsReceiveAudit> entity)
        {
            throw new NotImplementedException();
        }

        public GoodsReceiveAudit Get(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<GoodsReceiveAudit> GetAll()
        {
            throw new NotImplementedException();
        }

        public void Update(GoodsReceiveAudit entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(GoodsReceiveAudit entity)
        {
            throw new NotImplementedException();
        }
    }
}
