using FluentResults;
using MediatR;
using Million.Application.Common.Extensions;
using Million.Application.Common.Interfaces;
using Million.Domain.Entities;

namespace Million.Application.PropertyImages.Commands;

public class AddPropertyImageHandler : IRequestHandler<AddPropertyImageCommand, Result<Guid>>
{
    private readonly IPropertyImageRepository _propertyImageRepository;
    private readonly IPropertyRepository _propertyRepository;

    public AddPropertyImageHandler(
        IPropertyImageRepository propertyImageRepository,
        IPropertyRepository propertyRepository)
    {
        _propertyImageRepository = propertyImageRepository;
        _propertyRepository = propertyRepository;
    }

    public async Task<Result<Guid>> Handle(AddPropertyImageCommand request, CancellationToken cancellationToken)
    {
        try
        {            
            // Verificar que la propiedad existe
            var property = await _propertyRepository.GetByIdAsync(request.PropertyId);
            if (property == null)
            {
                return ResultExtensions.NotFound<Guid>($"Property with ID {request.PropertyId} not found");
            }

            var propertyImage = PropertyImage.Create(
                request.PropertyId,
                request.File,
                request.Enabled
            );

            await _propertyImageRepository.AddAsync(propertyImage);

            return Result.Ok(propertyImage.Id);
        }
        catch (Exception ex)
        {
            return Result.Fail($"Error adding property image: {ex.Message}");
        }
    }
}
