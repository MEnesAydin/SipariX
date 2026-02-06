using AutoMapper;
using Entities.DataTransferObjects.Addition;
using Entities.DataTransferObjects.Category;
using Entities.DataTransferObjects.Qr;
using Entities.Exceptions;
using Entities.Models;
using Entities.RequestFeatures;
using Repositories.Contracts;
using Services.Contracts;

namespace Services;

public class QrManager : IQrService
{
    private readonly IRepositoryManager _manager;
    private readonly IMapper _mapper;
    
    public QrManager(IRepositoryManager manager, IMapper mapper)
    {
        _manager = manager;
        _mapper = mapper;
    }
    
    public async Task<List<QrDto>?> GetAllQrs(bool trackChanges)
    {
        var qrs = await _manager
            .Qr
            .GetAllQrs(false);
        
        return _mapper.Map<List<QrDto>>(qrs);
    }
    
    public async Task<QrDto?> GetQrById(int qrId, bool trackChanges)
    {
        var qr = await GetQrAndCheckExists(qrId, trackChanges);
        
        return _mapper.Map<QrDto>(qr);
    }
    
    public async Task<QrDto?> CreateQr(QrDtoForCreate qrDto)
    {
        var addition = await _manager.Addition.GetAditionById(qrDto.AdditionId,false);
        if (addition is null)
            throw new NotFoundException("Adisyon bulunamadı");
        var qr = _manager.Qr.CreateQr(new Qr()
        {
            ExpiryDate = qrDto.ExpiryDate,
            SecurityKey = Guid.NewGuid(),
            AdditionId = addition.Id
        });
        await _manager.Save();
        return _mapper.Map<QrDto>(qr);
    }

    public async Task UpdateQr(int id, QrDtoForUpdate qrDtoForUpdate, bool trackChanges)
    {
        var qr = await GetQrAndCheckExists(id, trackChanges);
        _mapper.Map(qrDtoForUpdate, qr);
        await _manager.Save();
    }

    public async Task DeleteQr(int id, bool trackChanges)
    {
        throw new NotImplementedException();
    }

    private async Task<Qr?> GetQrAndCheckExists(int id, bool trackChanges)
    {
        var qr = await _manager.Qr.GetQrById(id, trackChanges);
        
        if (qr is null)
            throw new NotFoundException("İstenen qr bulunamadı");

        return qr;
    }
}