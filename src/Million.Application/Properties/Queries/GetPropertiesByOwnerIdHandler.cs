using FluentResults;
using Mapster;
using MediatR;
using Million.Application.Common.Extensions;
using Million.Application.Common.Interfaces;
using Million.Application.Properties.DTOs;

namespace Million.Application.Properties.Queries;

public class GetPropertiesByOwnerIdHandler : IRequestHandler<GetPropertiesByOwnerIdQuery, Result<IEnumerable<PropertyDto>>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IOwnerRepository _ownerRepository;

    public GetPropertiesByOwnerIdHandler(
        IPropertyRepository propertyRepository,
        IOwnerRepository ownerRepository)
    {
        _propertyRepository = propertyRepository;
        _ownerRepository = ownerRepository;
    }

    public async Task<Result<IEnumerable<PropertyDto>>> Handle(GetPropertiesByOwnerIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Verificar que el owner existe
            var owner = await _ownerRepository.GetByIdAsync(request.OwnerId, cancellationToken);
            if (owner == null)
            {
                return ResultExtensions.NotFound<IEnumerable<PropertyDto>>($"Owner with ID {request.OwnerId} not found");
            }

            var properties = await _propertyRepository.GetByOwnerIdAsync(request.OwnerId, cancellationToken);
            var propertyDtos = properties.Adapt<IEnumerable<PropertyDto>>();
            
            return Result.Ok(propertyDtos);
        }
        catch (Exception ex)
        {
            return Result.Fail($"Error retrieving properties for owner: {ex.Message}");
        }
    }
}
