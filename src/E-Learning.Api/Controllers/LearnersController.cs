using E_Learning.Api.Extensions;
using E_Learning.Application.Features.Learners.Commands;
using E_Learning.Application.Features.Learners.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace E_Learning.Api.Controllers;

public class LearnersController : ApiControllerBase
{
    public LearnersController(ISender sender) : base(sender)
    {
    }

    [HttpGet]
    public async Task<IActionResult> GetLearners([FromQuery] GetLearnersQuery query, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return HandleFailure(result);
        }

        return OkPaginated(result.Value);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetLearner(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new GetLearnerQuery(id), cancellationToken);

        if (result.IsFailure)
        {
            return HandleFailure(result);
        }

        return OkResponse(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> CreateLearner([FromBody] CreateLearnerCommand command, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return HandleFailure(result);
        }

        return CreatedResponse(nameof(GetLearner), new { id = result.Value }, result.Value);
    }
}
