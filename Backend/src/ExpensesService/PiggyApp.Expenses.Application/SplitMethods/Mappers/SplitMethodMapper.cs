using AutoMapper;
using PiggyApp.Expenses.Application.SplitMethods.Dtos;
using PiggyApp.Expenses.Domain.Entities;

namespace PiggyApp.Expenses.Application.SplitMethods.Mappers
{
    public sealed class SplitMethodMapper : Profile
    {
        public SplitMethodMapper()
        {
            CreateMap<SplitMethod, SplitMethodResponseDto>()
                .ForCtorParam(nameof(SplitMethodResponseDto.Name), opt => opt.MapFrom(src => src.Name.Value));
        }
    }
}
