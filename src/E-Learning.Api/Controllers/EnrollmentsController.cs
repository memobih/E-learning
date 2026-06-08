using E_Learning.Api.Extensions;
using E_Learning.Application.Features.Enrollments.Commands;
using E_Learning.Application.Features.Enrollments.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace E_Learning.Api.Controllers;

public class EnrollmentsController : ApiControllerBase
{
    public EnrollmentsController(ISender sender) : base(sender)
    {
    }

    [HttpGet]
    public async Task<IActionResult> GetEnrollments([FromQuery] GetEnrollmentsQuery query, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return HandleFailure(result);
        }

        return OkPaginated(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> CreateEnrollment([FromBody] CreateEnrollmentCommand command, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return HandleFailure(result);
        }

        return OkResponse(result.Value);
    }

    [HttpPost("{id}/decision")]
    public async Task<IActionResult> EnrollmentDecision(Guid id, [FromBody] EnrollmentDecisionCommand command, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command with { EnrollmentId = id }, cancellationToken);

        if (result.IsFailure)
        {
            return HandleFailure(result);
        }

        return OkResponse();
    }
}
