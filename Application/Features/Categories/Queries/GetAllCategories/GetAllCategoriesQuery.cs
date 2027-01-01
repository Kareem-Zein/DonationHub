using Application.Features.Categories.Queries.GetById;
using Domain.Abstractions;
using MediatR;

namespace Application.Features.Categories.Queries.GetAllCategories;

public sealed record GetAllCategoriesQuery() : IRequest<Result<List<CategoryResponseDto>>>;
