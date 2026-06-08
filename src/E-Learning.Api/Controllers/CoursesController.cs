using E_Learning.Api.Extensions;
using E_Learning.Application.Features.Courses.Commands;
using E_Learning.Application.Features.Courses.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace E_Learning.Api.Controllers;

public class CoursesController : ApiControllerBase
{
    public CoursesController(ISender sender) : base(sender)
    {
    }

    [HttpGet]
    public async Task<IActionResult> GetCourses([FromQuery] GetCoursesQuery query, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return HandleFailure(result);
        }

        return OkPaginated(result.Value);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCourse(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new GetCourseQuery(id), cancellationToken);

        if (result.IsFailure)
        {
            return HandleFailure(result);
        }

        return OkResponse(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCourse([FromBody] CreateCourseCommand command, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return HandleFailure(result);
        }

        return CreatedResponse(nameof(GetCourse), new { id = result.Value }, result.Value);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCourse(Guid id, [FromBody] UpdateCourseCommand command, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command with { Id = id }, cancellationToken);

        if (result.IsFailure)
        {
            return HandleFailure(result);
        }

        return OkResponse();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(Guid id, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new DeleteCourseCommand(id), cancellationToken);

        if (result.IsFailure)
        {
            return HandleFailure(result);
        }

        return OkResponse();
    }
}
