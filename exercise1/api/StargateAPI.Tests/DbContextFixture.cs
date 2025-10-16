using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;

namespace StargateAPI.Tests;

public class DbContextFixture
{
    public StargateContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<StargateContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new StargateContext(options);
    }
}