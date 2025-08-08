namespace Million.Application.Properties.DTOs;

public record PropertyDto(
    Guid Id,
    Guid OwnerId,
    string OwnerName,
    string Name,
    string Address,
    decimal Price,
    string CodeInternal,
    int Year,
    DateTime Created,
    string? PrimaryImage
);
