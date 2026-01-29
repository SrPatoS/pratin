using Microsoft.AspNetCore.Mvc;
using pratin_backend.Modules.Users.UseCases.CreateUser;

namespace pratin_backend.Modules.Users;

[ApiController]
[Route("users")]
public class UsersController(CreateUserUseCase createUserUseCase) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateUserCommand command)
    {
        try 
        {
            var result = await createUserUseCase.Execute(command);
            return Created($"/users/{result.Id}", result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}