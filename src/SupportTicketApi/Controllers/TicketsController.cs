using Microsoft.AspNetCore.Mvc;
using SupportTicketApi.Dtos;
using SupportTicketApi.Models;
using SupportTicketApi.Services;

namespace SupportTicketApi.Controllers;

[ApiController]
[Route("api/tickets")]
[Produces("application/json")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _tickets;

    public TicketsController(ITicketService tickets) => _tickets = tickets;

    /// <summary>Lists the open ticket queue, most severe first.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TicketSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<TicketSummaryResponse>>> Queue(
        [FromQuery] TicketQueueRequest request, CancellationToken cancellationToken)
        => Ok(await _tickets.GetQueueAsync(request, cancellationToken));

    /// <summary>Gets a single ticket by its identifier.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TicketDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketDetailResponse>> GetById(int id, CancellationToken cancellationToken)
        => Ok(await _tickets.GetByIdAsync(id, cancellationToken));

    /// Set ticket to an agent
    public record AssignAgentRequest(int AgentId);
    [HttpPost("{id:int}/assign")]
    public async Task<IActionResult> AssignTicketToAgent([FromBody] AssignAgentRequest request,int id,CancellationToken cancellationToken)
    {
        if (request is null || request.AgentId <= 0)
        {
            return BadRequest();
        }

        var ans = await _tickets.AssignTicketAsync(request.AgentId, id, cancellationToken);

        switch (ans)
        {
            case 200:
                TicketDetailResponse ticket = await _tickets.GetByIdAsync(id, cancellationToken);
                return Ok(ticket);

            case 404:
                return NotFound();

            case 409:
                return Conflict();

            default:
                return StatusCode(ans);
        }
    }

    //Get Comment thread
    [HttpGet("{id:int}/comments")]
    public async Task<IActionResult> CommentThread(int id, [FromQuery] bool includeInternal, CancellationToken cancellationToken)
    {
        var thread = await _tickets.TicketMessageThread(id, includeInternal, cancellationToken);

        if (thread.Count == 0)
        {
            return BadRequest();
        }

        if (thread[0].Id <= 0)
        {
            return NotFound();
        }

        return Ok(thread);
    }

    [HttpPost("{id:int}/comments")]
    public async Task<ActionResult> InsertComment(int id, [FromBody] NewCommentThread comment, CancellationToken cancellationToken)
    {
        if (String.IsNullOrEmpty(comment.Body))
        {
            return BadRequest();
        }

        var ans = await _tickets.NewTicketToThread(id, comment, cancellationToken);

        if (ans == 404)
        {
            return NotFound();
        }

        return Created("Succefully created", ans );
    }

    /// <summary>Raises a new ticket.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TicketDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TicketDetailResponse>> Create(
        [FromBody] CreateTicketRequest request, CancellationToken cancellationToken)
    {
        var created = await _tickets.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Marks an open ticket resolved.</summary>
    [HttpPost("{id:int}/resolve")]
    [ProducesResponseType(typeof(TicketDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketDetailResponse>> Resolve(int id, CancellationToken cancellationToken)
        => Ok(await _tickets.ResolveAsync(id, cancellationToken));
}
