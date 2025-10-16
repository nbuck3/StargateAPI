using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Queries.AstronautDuty
{
    public class GetAstronautDutiesByName : IRequest<GetAstronautDutiesByNameHandler.GetAstronautDutiesByNameResult>
    {
        public string Name { get; set; } = string.Empty;
    }

    public class
        GetAstronautDutiesByNameHandler : IRequestHandler<GetAstronautDutiesByName, GetAstronautDutiesByNameHandler.GetAstronautDutiesByNameResult>
    {
        private readonly StargateContext _context;

        public GetAstronautDutiesByNameHandler(StargateContext context)
        {
            _context = context;
        }

        public async Task<GetAstronautDutiesByNameResult> Handle(GetAstronautDutiesByName request,
            CancellationToken cancellationToken)
        {
            var result = await _context.People
                .AsNoTracking()
                .Where(p => p.Name.ToLower() == request.Name.ToLower())
                .Select(p => new GetAstronautDutiesByNameResult
                {
                    Person = new PersonAstronaut
                    {
                        PersonId = p.Id,
                        Name = p.Name,
                        CurrentRank = p.AstronautDetail != null ? p.AstronautDetail.CurrentRank : null,
                        CurrentDutyTitle = p.AstronautDetail != null ? p.AstronautDetail.CurrentDutyTitle : null,
                        CareerStartDate = p.AstronautDetail != null ? p.AstronautDetail.CareerStartDate : null,
                        CareerEndDate = p.AstronautDetail != null ? p.AstronautDetail.CareerEndDate : null
                    },
                    AstronautDuties = p.AstronautDuties
                        .OrderByDescending(d => d.DutyStartDate)
                        .Select(d => new AstronautDutyDto
                        {
                            Id = d.Id,
                            Rank = d.Rank,
                            DutyTitle = d.DutyTitle,
                            DutyStartDate = d.DutyStartDate,
                            DutyEndDate = d.DutyEndDate
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result ?? new GetAstronautDutiesByNameResult();
        }

        public class GetAstronautDutiesByNameResult : BaseResponse
        {
            public PersonAstronaut Person { get; set; }
            public List<AstronautDutyDto> AstronautDuties { get; set; } = new List<AstronautDutyDto>();
        }
    }
}
