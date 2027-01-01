using Domain.Abstractions;
using MediatR;

namespace Application.Features.Categories.Commands.Create;

public sealed record CreateCategoryCommand(string NameAr, string NameEn, string? DescriptionAr = null, string? DescriptionEn = null) : IRequest<Result<Guid>>;
