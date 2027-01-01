using Domain.Abstractions;
using MediatR;

namespace Application.Features.Categories.Queries.GetById;

public sealed record GetCategoryByIdQuery(Guid Id) : IRequest<Result<CategoryResponseDto>>;
