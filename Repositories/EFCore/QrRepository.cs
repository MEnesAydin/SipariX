using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;

namespace Repositories.EFCore;

public class QrRepository : RepositoryBase<Qr>,IQrRepository
{
    public QrRepository(RepositoryContext context) : base(context)
    {
    }
    
    public async Task<List<Qr>?> GetAllQrs(bool trackChanges)
    {
        var query = FindAll(trackChanges);
        
        var qrs = await query.ToListAsync();

        return qrs;
    }
    
    public async Task<Qr?> GetQrById(int id, bool trackChanges) =>
        await FindByCondition(q => q.Id.Equals(id), trackChanges)
            .SingleOrDefaultAsync();
    
    public Qr? CreateQr(Qr qr) => Create(qr);
    
    public void UpdateQr(Qr qr) => Update(qr);
    
    public void DeleteQr(Qr qr) => Delete(qr);
    
}