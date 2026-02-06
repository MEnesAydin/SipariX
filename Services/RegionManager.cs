using AutoMapper;
using Entities.DataTransferObjects.Region;
using Entities.Exceptions;
using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;

namespace Services;

public class RegionManager : IRegionService
{
    private readonly IRepositoryManager _manager;
    private readonly IMapper _mapper;

    public RegionManager(IRepositoryManager manager, IMapper mapper)
    {
        _manager = manager;
        _mapper = mapper;
    }

    public async Task<List<RegionDto>> GetAllRegions(bool trackChanges)
    {
        var regions = await _manager
            .Region
            .GetAllRegions(trackChanges);

        return _mapper.Map<List<RegionDto>>(regions);
    }

    public async Task<RegionDto> GetRegionById(int id, bool trackChanges)
    {
        var region = await GetRegionAndCheckExists(id, false);
        return _mapper.Map<RegionDto>(region);
    }

    public async Task<RegionDto> CreateRegion(RegionDtoForCreate regionDto)
    {
        var region = _manager.Region.CreateRegion(_mapper.Map<Region>(regionDto));
        await _manager.Save();

        return _mapper.Map<RegionDto>(region);
    }

    public async Task UpdateRegion(int id, RegionDtoForUpdate regionDto, bool trackChanges)
    {
        var region = await GetRegionAndCheckExists(id, trackChanges);
        _mapper.Map(regionDto, region);
        await _manager.Save();
    }

    public async Task DeleteRegion(int id, bool trackChanges)
    {
        var region = await GetRegionAndCheckExists(id, trackChanges);
        _manager.Region.DeleteRegion(region);
        await _manager.Save();
    }
    
    private async Task<Region?> GetRegionAndCheckExists(int id, bool trackChanges)
    {
        var region = await _manager.Region.GetRegionById(id, trackChanges);
        
        if (region is null)
            throw new NotFoundException("İstenen kategori bulunamadı");

        return region;
    }
}