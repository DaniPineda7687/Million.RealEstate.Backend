using MediatR;
using FluentResults;

namespace Million.Application.Properties.Commands;

public record CreatePropertyCommand(
    string Name,
    string Description,
    string Address,
    decimal Price,
    decimal Size,
    int Year,
    Guid OwnerId,
    List<string>? Images = null
) : IRequest<Result<Guid>>;
