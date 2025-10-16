using MediatR;
using Microsoft.AspNetCore.Http;
using Moq;
using StargateAPI.Business.Commands.Person;
using StargateAPI.Business.Data;
using Xunit;

namespace StargateAPI.Tests
{
    public class UpdatePersonTests
    {
        private readonly DbContextFixture _fixture = new();

        [Fact]
        public async Task Handle_Should_UpdateName_WhenValid()
        {
            var context = _fixture.GetInMemoryContext();
            var person = new Person { Name = "Charlie" };
            context.People.Add(person);
            await context.SaveChangesAsync();

            var mediatorMock = new Mock<IMediator>();
            var handler = new UpdatePersonHandler(context, mediatorMock.Object);

            var request = new UpdatePerson { Id = person.Id, Name = "Charles" };
            var result = await handler.Handle(request, CancellationToken.None);

            Assert.Equal(person.Id, result.Id);
            var updatedPerson = await context.People.FindAsync(person.Id);
            Assert.Equal("Charles", updatedPerson.Name);
        }

        [Fact]
        public async Task Handle_Should_Throw_When_NameExistsOnAnotherPerson()
        {
            var context = _fixture.GetInMemoryContext();
            context.People.AddRange(
                new Person { Name = "Dave" },
                new Person { Name = "Eve" }
            );
            await context.SaveChangesAsync();

            var mediatorMock = new Mock<IMediator>();
            var handler = new UpdatePersonHandler(context, mediatorMock.Object);

            var request = new UpdatePerson { Id = 1, Name = "Eve" };
            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => handler.Handle(request, CancellationToken.None)
            );
        }
    }
}