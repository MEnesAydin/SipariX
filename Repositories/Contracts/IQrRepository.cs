using Entities.Models;

namespace Repositories.Contracts;

public interface IQrRepository : IRepositoryBase<Qr>
{
    Task<List<Qr>?> GetAllQrs(bool trackChanges);
    Task<Qr?> GetQrById(int id, bool trackChanges);
    Qr? CreateQr(Qr qr);
    void UpdateQr(Qr qr);
    void DeleteQr(Qr? qr);
}