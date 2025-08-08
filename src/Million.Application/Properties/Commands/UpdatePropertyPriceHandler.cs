using MediatR;
using Million.Application.Common.Extensions;
using Million.Application.Common.Interfaces;
using FluentResults;

namespace Million.Application.Properties.Commands;

public class UpdatePropertyPriceHandler : IRequestHandler<UpdatePropertyPriceCommand, Result>
{
    private readonly IPropertyRepository _propertyRepository;

    public UpdatePropertyPriceHandler(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }

    public async Task<Result> Handle(UpdatePropertyPriceCommand request, CancellationToken cancellationToken)
    {
        try
        {
            
            var property = await _propertyRepository.GetByIdAsync(request.PropertyId, cancellationToken);

            if (property == null)
            {
                return Result.Fail($"Property with ID {request.PropertyId} not found");
            }

            property.ChangePrice(request.NewPrice);
            
            await _propertyRepository.UpdateAsync(property, cancellationToken);

            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Fail($"Error updating property price: {ex.Message}");
        }
    }
}
