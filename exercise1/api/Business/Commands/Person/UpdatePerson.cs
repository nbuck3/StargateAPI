using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Commands.Person
{
    public class UpdatePerson : IRequest<UpdatePersonResult>
    {
        public required int Id { get; set; }
        public required string Name { get; set; } = string.Empty;
    }

    public class UpdatePersonHandler : IRequestHandler<UpdatePerson, UpdatePersonResult>
    {
        private readonly StargateContext _context;
        private readonly IMediator _mediator;

        public UpdatePersonHandler(StargateContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<UpdatePersonResult> Handle(UpdatePerson request, CancellationToken cancellationToken)
        {
            var person = await _context.People
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (person == null)
                throw new BadHttpRequestException($"Person with Id '{request.Id}' not found.");

            var exists = await _context.People
                .AsNoTracking()
                .AnyAsync(p => p.Id != request.Id && p.Name.ToLower() == request.Name.ToLower(), cancellationToken);

            if (exists)
                throw new BadHttpRequestException($"Another person with name '{request.Name}' already exists.");

            person.Name = request.Name;

            try
            {
                await _context.SaveChangesAsync(cancellationToken);

                await _mediator.Send(new CreateLog
                {
                    Level = "Info",
                    Message = $"Person updated: {person.Name} (Id {person.Id})",
                    Source = "UpdatePersonHandler"
                }, cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                await _mediator.Send(new CreateLog
                {
                    Level = "Error",
                    Message = $"Failed to update person (Id {person.Id})",
                    Exception = ex.ToString(),
                    Source = "UpdatePersonHandler"
                }, cancellationToken);

                throw;
            }

            return new UpdatePersonResult
            {
                Id = person.Id
            };
        }
    }

    public class UpdatePersonResult : BaseResponse
    {
        public int Id { get; set; }
    }
}
