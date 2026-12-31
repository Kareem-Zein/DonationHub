using Domain.Abstractions;
using MediatR;

namespace Application.Features.Auth.Queries.ProfileQuery;

public sealed record ProfileQuery : IRequest<Result<ProfileQueryDto>>;
