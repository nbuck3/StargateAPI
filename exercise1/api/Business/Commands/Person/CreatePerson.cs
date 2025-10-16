using MediatR;
using MediatR.Pipeline;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Commands.Person
{
    public class CreatePerson : IRequest<CreatePersonResult>
    {
        public required string Name { get; set; } = string.Empty;
    }

    public class CreatePersonPreProcessor : IRequestPreProcessor<CreatePerson>
    {
        private readonly StargateContext _context;
        public CreatePersonPreProcessor(StargateContext context)
        {
            _context = context;
        }
        public Task Process(CreatePerson request, CancellationToken cancellationToken)
        {
            var person = _context.People
                .AsNoTracking()
                .AnyAsync(z => z.Name.Equals(request.Name, StringComparison.CurrentCultureIgnoreCase), cancellationToken);

            if (person is not null)
                throw new BadHttpRequestException($"Person with name '{request.Name}' already exists.");

            return Task.CompletedTask;
        }
    }

    public class CreatePersonHandler : IRequestHandler<CreatePerson, CreatePersonResult>
    {
        private readonly StargateContext _context;
        private readonly IMediator _mediator;

        public CreatePersonHandler(StargateContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }
        public async Task<CreatePersonResult> Handle(CreatePerson request, CancellationToken cancellationToken)
        {

            var newPerson = new Data.Person()
            {
                Name = request.Name
            };

            await _context.People.AddAsync(newPerson);

            try
            {
                await _context.SaveChangesAsync();

                await _mediator.Send(new CreateLog
                {
                    Level = "Info",
                    Message = $"Person Created: {newPerson.Name} (Id {newPerson.Id}",
                    Source = "CreatePersonHandler"
                }, cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                await _mediator.Send(new CreateLog
                {
                    Level = "Error",
                    Message = "Failed to create person",
                    Exception = ex.ToString(),
                    Source = "CreatePersonHandler"
                }, cancellationToken);

                throw new Exception("Failed to create person", ex);
            }


            return new CreatePersonResult()
            {
                Id = newPerson.Id
            };

        }
    }

    public class CreatePersonResult : BaseResponse
    {
        public int Id { get; set; }
    }
}
