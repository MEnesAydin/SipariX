using Entities.DataTransferObjects.Qr;
using Entities.Models;

namespace Services.Contracts;

public interface IQrService
{
    Task<List<QrDto>?> GetAllQrs(bool trackChanges);
    Task<QrDto?> GetQrById(int id,bool trackChanges);
    Task<QrDto?> CreateQr(QrDtoForCreate qrDto);
    Task UpdateQr(int id,QrDtoForUpdate qrDtoForUpdate, bool trackChanges);
    Task DeleteQr(int id,bool trackChanges);
}