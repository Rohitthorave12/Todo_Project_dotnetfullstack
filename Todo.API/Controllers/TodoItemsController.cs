using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Todo.API.DTOs;
using Todo.API.Services.Interfaces;

namespace Todo.API.Controllers;

[ApiController]
[Authorize]
[Route("api/todo-items")]
public sealed class TodoItemsController(ITodoItemService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TodoItemResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TodoItemResponse>>> GetAll(
        [FromQuery] int? categoryId,
        CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(CurrentUserId(), categoryId, cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<TodoItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoItemResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await service.GetByIdAsync(id, cancellationToken);
        return item is null || item.UserId != CurrentUserId() ? NotFound() : Ok(item);
    }

    [HttpPost]
    [ProducesResponseType<TodoItemResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TodoItemResponse>> Create(
        [FromBody] CreateTodoItemRequest request,
        CancellationToken cancellationToken)
    {
        var item = await service.CreateAsync(request, CurrentUserId(), cancellationToken);
        return item is null
            ? BadRequest("The specified user or category does not exist.")
            : CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<TodoItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TodoItemResponse>> Update(
        int id,
        [FromBody] UpdateTodoItemRequest request,
        CancellationToken cancellationToken)
    {
        var existing = await service.GetByIdAsync(id, cancellationToken);
        if (existing is null || existing.UserId != CurrentUserId()) return NotFound();

        var item = await service.UpdateAsync(id, request, cancellationToken);
        return item is null
            ? BadRequest("The specified user or category does not exist.")
            : Ok(item);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var item = await service.GetByIdAsync(id, cancellationToken);
        return item is null || item.UserId != CurrentUserId()
            ? NotFound()
            : await service.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }

    private int CurrentUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
