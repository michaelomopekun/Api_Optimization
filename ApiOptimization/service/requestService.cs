namespace ApiOptimization.Service;
using ApiOptimization.Model;

public class RequestService(RequestService requestService)
{
    private readonly RequestService requestService = requestService;

    public async Task<IEnumerable<ServiceRequest>> GetAllUser()
    {
        return await requestService.GetAllUser();
    }
}