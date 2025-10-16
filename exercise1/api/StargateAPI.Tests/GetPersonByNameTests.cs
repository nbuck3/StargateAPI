using StargateAPI.Business.Queries.People;
using StargateAPI.Business.Data;
using Xunit;

namespace StargateAPI.Tests
{
    public class GetPersonByNameTests
    {
        private readonly DbContextFixture _fixture = new();

        [Fact]
        public async Task Handle_Should_ReturnPerson_WhenExists()
        {
            var context = _fixture.GetInMemoryContext();
            context.People.Add(new Person { Id = 1, Name = "Frank" });
            await context.SaveChangesAsync();

            var handler = new GetPersonByNameHandler(context);
            var request = new GetPersonByName { Name = "Frank" };
            var result = await handler.Handle(request, CancellationToken.None);

            Assert.NotNull(result.Person);
            Assert.Equal("Frank", result.Person.Name);
        }

        [Fact]
        public async Task Handle_Should_ReturnNull_WhenNotExists()
        {
            var context = _fixture.GetInMemoryContext();
            var handler = new GetPersonByNameHandler(context);
            var request = new GetPersonByName { Name = "Ghost" };
            var result = await handler.Handle(request, CancellationToken.None);

            Assert.Null(result.Person);
        }
    }
}