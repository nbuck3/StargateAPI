using MediatR;
using Moq;
using StargateAPI.Business.Commands.AstronautDuty;
using StargateAPI.Business.Data;
using StargateAPI.Tests;
using Xunit;

namespace StargateAPI.Tests
{
    public class AddAstronautDutyTests
    {
        private readonly DbContextFixture _fixture = new();

        [Fact]
        public async Task Handle_Should_AddDutyAndClosePrevious()
        {
            // Arrange
            var context = _fixture.GetInMemoryContext();
            var mediatorMock = new Mock<IMediator>(); // <- mock mediator

            var person = new Person { Id = 1, Name = "Henry" };
            context.People.Add(person);
            context.AstronautDuties.Add(new AstronautDuty
            {
                Id = 1,
                PersonId = 1,
                DutyTitle = "Pilot",
                DutyStartDate = new DateTime(2020, 1, 1)
            });
            await context.SaveChangesAsync();

            var handler = new AddAstronautDutyHandler(context, mediatorMock.Object); // pass mock

            var request = new AddAstronautDuty
            {
                PersonId = 1,
                DutyTitle = "Commander",
                Rank = "1LT",
                DutyStartDate = new DateTime(2023, 1, 1)
            };

            // Act
            await handler.Handle(request, CancellationToken.None);

            // Assert
            var duties = context.AstronautDuties.Where(d => d.PersonId == 1).ToList();
            Assert.Equal(2, duties.Count);

            var previousDuty = duties.First(d => d.Id == 1);
            Assert.Equal(new DateTime(2022, 12, 31), previousDuty.DutyEndDate);
        }
    }
}