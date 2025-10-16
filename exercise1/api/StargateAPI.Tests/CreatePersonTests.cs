using MediatR;
using Microsoft.AspNetCore.Http;
using Moq;
using StargateAPI.Business.Commands.Person;
using StargateAPI.Business.Data;
using StargateAPI.Tests;
using Xunit;

namespace StargateAPI.StargateAPI.Tests
{
    public class CreatePersonTests
    {
        private readonly DbContextFixture _fixture = new();

        [Fact]
        public async Task Handle_Should_CreatePerson_When_NameIsUnique()
        {
            var context = _fixture.GetInMemoryContext();
            var mediatorMock = new Mock<IMediator>();
            var handler = new CreatePersonHandler(context, mediatorMock.Object);

            var request = new CreatePerson { Name = "Alice" };
            var result = await handler.Handle(request, CancellationToken.None);

            var person = await context.People.FindAsync(result.Id);
            Assert.NotNull(person);
            Assert.Equal("Alice", person.Name);
        }

        [Fact]
        public async Task Handle_Should_Throw_When_NameAlreadyExists()
        {
            var context = _fixture.GetInMemoryContext();
            context.People.Add(new Person { Name = "Bob" });
            await context.SaveChangesAsync();

            var preProcessor = new CreatePersonPreProcessor(context);
            var request = new CreatePerson { Name = "Bob" };

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => preProcessor.Process(request, CancellationToken.None)
            );
        }
    }
}
