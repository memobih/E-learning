using E_Learning.Application.Interfaces;
using E_Learning.Domain.Errors;
using E_Learning.Domain.Shared;
using MediatR;

namespace E_Learning.Application.Behaviors;

public class AuthorizationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ICurrentUser _currentUser;

    public AuthorizationBehavior(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is not IAuthorizedRequest authorizedRequest)
        {
            return await next();
        }

        if (string.IsNullOrWhiteSpace(_currentUser.Role))
        {
            return CreateFailureResult(AuthorizationErrors.MissingRole);
        }

        if (!authorizedRequest.AllowedRoles.Contains(_currentUser.Role, StringComparer.OrdinalIgnoreCase))
        {
            return CreateFailureResult(AuthorizationErrors.Forbidden(_currentUser.Role, authorizedRequest.AllowedRoles));
        }

        return await next();
    }

    private static TResponse CreateFailureResult(Error error)
    {
        if (typeof(TResponse) == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(error);
        }

        var resultType = typeof(TResponse);
        if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var valueType = resultType.GetGenericArguments()[0];
            var failureMethod = typeof(Result)
                .GetMethod(nameof(Result.Failure), 1, [typeof(Error)])!
                .MakeGenericMethod(valueType);

            return (TResponse)failureMethod.Invoke(null, [error])!;
        }

        throw new InvalidOperationException($"Unsupported response type '{typeof(TResponse).Name}' for authorization behavior.");
    }
}
