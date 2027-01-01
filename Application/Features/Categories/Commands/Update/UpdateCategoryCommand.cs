using Domain.Abstractions;
using MediatR;

namespace Application.Features.Categories.Commands.Update;

public sealed record UpdateCategoryCommand(Guid Id, string? NameAr = null, string? NameEn = null, string? DescriptionAr = null, string? DescriptionEn = null) : IRequest<Result>;
