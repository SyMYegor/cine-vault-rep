using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace CineVault.Presentation.Controllers;

// ЛР8, завдання 6 і 7. Окремий контролер Users для v2
[ApiVersion(2.0)]
[ControllerName("Users")]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
public class UsersV2Controller : ControllerBase
{
    private readonly IUserRepository userRepository;

    public UsersV2Controller(IUserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetUsers()
    {
        var users = await this.userRepository.GetAll();

        var response = users.Select(UserResponse.FromEntity);

        return base.Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponse>> GetUserById(int id)
    {
        var user = await this.userRepository.GetById(id);

        if (user is null)
        {
            return base.NotFound();
        }

        return base.Ok(UserResponse.FromEntity(user));
    }

    [HttpPost]
    public async Task<ActionResult> CreateUser(UserRequest request)
    {
        var user = request.ToEntity();

        await this.userRepository.Create(user);

        return base.Ok();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateUser(int id, UserRequest request)
    {
        var user = await this.userRepository.GetById(id);

        if (user is null)
        {
            return base.NotFound();
        }

        request.ApplyTo(user);

        await this.userRepository.Update(user);

        return base.Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        var user = await this.userRepository.GetById(id);

        if (user is null)
        {
            return base.NotFound();
        }

        await this.userRepository.Delete(user);

        return base.NoContent();
    }
}