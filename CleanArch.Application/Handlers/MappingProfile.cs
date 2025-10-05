using AutoMapper;
using CleanArch.Application.DTOs;
using CleanArch.Domain.Entities;

namespace CleanArch.Application.Handlers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Domain -> DTO
            CreateMap<TodoItem, TodoDto>();

            CreateMap<CardHolderItem, CardHolderDto>();

            // DTO -> Domain (optional, if needed for updates)
            CreateMap<TodoDto, TodoItem>();

            CreateMap<CardHolderDto, CardHolderItem>();
        }
    }
}
