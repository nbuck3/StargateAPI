using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Controllers;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace StargateAPI.Business.Commands.AstronautDuty
{
    public class AddAstronautDuty : IRequest<AddAstronautDutyResult>
    {
        public required int PersonId { get; set; }
        public required string Rank { get; set; } = string.Empty;
        public required string DutyTitle { get; set; } = string.Empty;
        public required DateTime DutyStartDate { get; set; }
        public DateTime? DutyEndDate { get; set; }
    }

    public class AddAstronautDutyHandler : IRequestHandler<AddAstronautDuty, AddAstronautDutyResult>
    {
        private readonly StargateContext _context;
        private readonly IMediator _mediator;

        public AddAstronautDutyHandler(StargateContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<AddAstronautDutyResult> Handle(AddAstronautDuty request, CancellationToken cancellationToken)
        {
            var person = await _context.People
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.PersonId, cancellationToken);

            if (person == null)
                throw new BadHttpRequestException($"Person with Id '{request.PersonId}' not found.");

            var currentDuty = await _context.AstronautDuties
                .Where(d => d.PersonId == request.PersonId && d.DutyEndDate == null)
                .FirstOrDefaultAsync(cancellationToken);

            if (currentDuty != null)
            {
                currentDuty.DutyEndDate = request.DutyStartDate.AddDays(-1);
            }

            var duty = new Data.AstronautDuty
            {
                PersonId = request.PersonId,
                Rank = request.Rank,
                DutyTitle = request.DutyTitle,
                DutyStartDate = request.DutyStartDate,
                DutyEndDate = request.DutyEndDate
            };

            await _context.AstronautDuties.AddAsync(duty, cancellationToken);

            var detail = await _context.AstronautDetails
                .FirstOrDefaultAsync(d => d.PersonId == request.PersonId, cancellationToken);

            if (detail == null)
            {
                detail = new AstronautDetail
                {
                    PersonId = request.PersonId,
                    CurrentRank = request.Rank,
                    CurrentDutyTitle = request.DutyTitle,
                    CareerStartDate = request.DutyStartDate
                };
                await _context.AstronautDetails.AddAsync(detail, cancellationToken);
            }
            else
            {
                detail.CurrentRank = request.Rank;
                detail.CurrentDutyTitle = request.DutyTitle;
                detail.CareerStartDate = detail.CareerStartDate == default ? request.DutyStartDate : detail.CareerStartDate;
                detail.CareerEndDate = null; // reset in case it was set before
            }

            if (request.DutyTitle.ToUpper() == "RETIRED")
            {
                detail.CareerEndDate = request.DutyStartDate.AddDays(-1);
            }

            try
            {
                await _context.SaveChangesAsync(cancellationToken);

                await _mediator.Send(new CreateLog
                {
                    Level = "Info",
                    Message = $"Astronaut duty added: {duty.DutyTitle} for PersonId {duty.PersonId}",
                    Source = "AddAstronautDutyHandler"
                }, cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                await _mediator.Send(new CreateLog
                {
                    Level = "Error",
                    Message = $"Failed to add duty for PersonId {duty.PersonId}",
                    Exception = ex.ToString(),
                    Source = "AddAstronautDutyHandler"
                }, cancellationToken);

                throw;
            }

            return new AddAstronautDutyResult
            {
                Id = duty.Id
            };
        }
    }

    public class AddAstronautDutyResult : BaseResponse
    {
        public int Id { get; set; }
    }
}
