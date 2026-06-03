using Microsoft.AspNetCore.Mvc;
using ApiOptimization.Model;
using ApiOptimization.Service;

[ApiController]
[Route("api/[controller]")]
public class RequestController(RequestService requestService) : ControllerBase
{

    private readonly RequestService requestService = requestService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceRequest>>> GetAllUsers()
    {
        IEnumerable<ServiceRequest> user = await requestService.GetAllUser();


        return Ok(user);
    }
}