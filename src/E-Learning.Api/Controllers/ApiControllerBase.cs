using E_Learning.Api.Extensions;
using E_Learning.Api.Models;
using E_Learning.Application.Helpers.Pagination;
using E_Learning.Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace E_Learning.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    protected readonly ISender Sender;

    protected ApiControllerBase(ISender sender)
    {
        Sender = sender;
    }

    protected IActionResult OkResponse(object? data = null)
    {
        return Ok(ApiResponse.SuccessResponse(data));
    }

    protected IActionResult CreatedResponse(string actionName, object routeValues, object value)
    {
        return CreatedAtAction(actionName, routeValues, ApiResponse.SuccessResponse(value));
    }

    protected IActionResult OkPaginated<T>(PagedList<T> pagedList)
    {
        Response.AddPaginationHeader(pagedList);
        return Ok(ApiResponse.SuccessResponse(pagedList.ToList()));
    }

    protected IActionResult HandleFailure(Result result)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException();
        }

        var error = result.Error;

        switch (error.Type)
        {
            case ErrorType.NotFound:
                return NotFound(ApiResponse.FailureResponse(error.Code, error.Message));

            case ErrorType.Forbidden:
                return StatusCode(403, ApiResponse.FailureResponse(error.Code, error.Message));

            case ErrorType.Unauthorized:
                return Unauthorized(ApiResponse.FailureResponse(error.Code, error.Message));

            case ErrorType.Conflict:
                return Conflict(ApiResponse.FailureResponse(error.Code, error.Message));

            case ErrorType.Validation:
                var validationErrors = (error as ValidationError)?.Errors;
                return BadRequest(ApiResponse.FailureResponse(error.Code, error.Message, validationErrors));

            default:
                return BadRequest(ApiResponse.FailureResponse(error.Code, error.Message));
        }
    }
}
