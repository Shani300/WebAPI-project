---
name: write-endpoint
description: How to write or fix an ASP.NET Core Web API endpoint in this project — DTO input/output, correct HTTP status codes, async, thin controllers. Use whenever adding, changing or reviewing a controller action, even if the user just says "add a GET for orders" or "fix this endpoint".
---

# Writing an endpoint

Controllers only handle HTTP: receive a DTO, call a service, map the result to a DTO, and return a status code. Business rules belong in Services, and database access belongs in Repositories.

## Checklist
1. **DTOs in, DTOs out.** Accept a `*DTORequest`, return `ActionResult<*DTOResponse>`. Never accept or return an entity: it exposes internal fields (e.g. `Password`) and causes JSON cycles in navigation properties.
2. **Map with `IMapper`.** Add any missing mapping to `WebApi/AutoMapper.cs`. Flattened fields (`CategoryName`) need `.Include(...)` in the repository.
3. **Async all the way.** `public async Task<ActionResult<T>>`, and `await` every service call.
4. **Validate by attributes.** Put `[Required]`, `[EmailAddress]`, `[Range]` on the request DTO. `[ApiController]` returns 400 automatically, so don't repeat these checks by hand.
5. **Document responses.** Add `[ProducesResponseType]` for each status the action can return, so Swagger shows them.
6. **Log events, not secrets.** Log IDs and outcomes, and never passwords or full objects.

## Status codes
| Situation | Return |
|---|---|
| GET found | `Ok(dto)` (200) |
| GET list (even empty) | `Ok(list)` (200): an empty list is a valid result; return `[]`, not 204 |
| Not found | `NotFound()` (404) |
| Created | `CreatedAtAction(nameof(Get), new { id }, dto)` (201) |
| Update / delete succeeded | `NoContent()` (204) |
| Invalid input / business rule failed | `BadRequest("short reason")` (400) |
| Login failed (wrong email or password) | `NotFound()` (404): `home.js` depends on it |
| Duplicate (e.g. email exists) | `Conflict()` (409) |
| Unexpected error | 500: let the exception propagate, don't return it by hand |
| Feature not built yet | `StatusCode(StatusCodes.Status501NotImplemented)` (501) |
| Database or dependency temporarily down | `StatusCode(StatusCodes.Status503ServiceUnavailable)` (503) |

Don't catch exceptions just to return a bare `500`. Let them propagate to the framework, or handle them in middleware.

## Example
```csharp
[HttpGet("{id}")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult<OrderDTOResponse>> Get(int id)
{
    Order? order = await _ordersServices.GetOrderById(id);
    if (order == null)
        return NotFound();
    return Ok(_mapper.Map<OrderDTOResponse>(order));
}

[HttpPost]
[ProducesResponseType(StatusCodes.Status201Created)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public async Task<ActionResult<OrderDTOResponse>> Post([FromBody] OrderDTORequest orderDto)
{
    Order? created = await _ordersServices.AddOrder(_mapper.Map<Order>(orderDto));
    if (created == null)
        return BadRequest("Invalid order");
    OrderDTOResponse response = _mapper.Map<OrderDTOResponse>(created);
    return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
}
```
