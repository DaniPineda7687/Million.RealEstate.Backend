using FluentResults;
using MediatR;
using Million.Application.Common.Extensions;
using Million.Application.Common.Interfaces;
using Million.Domain.Entities;

namespace Million.Application.PropertyTraces.Commands;

public class AddPropertyTraceHandler : IRequestHandler<AddPropertyTraceCommand, Result<Guid>>
{
    private readonly IPropertyTraceRepository _propertyTraceRepository;
    private readonly IPropertyRepository _propertyRepository;

    public AddPropertyTraceHandler(
        IPropertyTraceRepository propertyTraceRepository,
        IPropertyRepository propertyRepository)
    {
        _propertyTraceRepository = propertyTraceRepository;
        _propertyRepository = propertyRepository;
    }

    public async Task<Result<Guid>> Handle(AddPropertyTraceCommand request, CancellationToken cancellationToken)
    {
        try
        {   
            // Verificar que la propiedad existe
            var property = await _propertyRepository.GetByIdAsync(request.PropertyId);
            if (property == null)
            {
                return ResultExtensions.NotFound<Guid>($"Property with ID {request.PropertyId} not found");
            }

            var propertyTrace = PropertyTrace.Create(
                request.DateSale,
                request.Name,
                request.Value,
                request.Tax,
                request.PropertyId
            );

            await _propertyTraceRepository.AddAsync(propertyTrace);

            return Result.Ok(propertyTrace.Id);
        }
        catch (Exception ex)
        {
            return Result.Fail($"Error adding property trace: {ex.Message}");
        }
    }
}
