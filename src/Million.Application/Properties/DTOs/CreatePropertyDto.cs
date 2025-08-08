namespace Million.Application.Properties.DTOs;

public record CreatePropertyDto(
    Guid OwnerId,
    string Name,
    string Address,
    decimal Price,
    string CodeInternal,
    int Year
);
