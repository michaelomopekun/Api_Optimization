using ApiOptimization.Data;
using ApiOptimization.Model;
using Microsoft.EntityFrameworkCore;

public class RequestRepository(ApplicationDbContext dbContext)
{
    private readonly ApplicationDbContext dbContext = dbContext;

    public async Task<IEnumerable<ServiceRequest>> GetAllUser()
    {
       return await dbContext.ServiceRequests.ToListAsync();
    }
}