using App.Business.DTOs.SlideDTOs;
using App.Business.DTOs.SlideDTOs;
using App.Business.Services.InternalServices.Interfaces;
using App.Core.Entities;
using App.DAL.Handlers.Interfaces;
using App.DAL.Repositories.Interfaces;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.Services.InternalServices.Abstractions
{
    public class SlideService : ISlideService
    {
        protected readonly ISlideRepository _SlideRepository;
        protected readonly ISlideHandler _SlideHandler;
        protected readonly IMapper _mapper;

        public SlideService(ISlideRepository SlideRepository, IMapper mapper, IConfiguration configuration, ISlideHandler SlideHandler)
        {
            _SlideRepository = SlideRepository;
            _mapper = mapper;
            _SlideHandler = SlideHandler;
        }

        public async Task<IEnumerable<SlideDTO>> GetAllAsync()
        {
            var entities = (await _SlideRepository.GetAllAsync(
                x => x.IsDeleted == false))
                .Select(e => new SlideDTO
                {
                    Id = e.Id,
                    Image = e.ImageUrl
                });

            return entities;
        }

        public async Task<SlideDTO> GetByIdAsync(GetByIdSlideDTO dto)
        {
            var entity = _SlideHandler.HandleEntityAsync(
                await _SlideRepository.GetByIdAsync(x => x.Id == dto.Id));

            return new SlideDTO
            {
                Id = entity.Id,
                Image = entity.ImageUrl
            };
        }

        public async Task<SlideDTO> AddAsync(CreateSlideDTO dto)
        {
            var entity = await _SlideRepository.AddAsync(_mapper.Map<Slide>(dto));

            return new SlideDTO
            {
                Id = entity.Id,
                Image = entity.ImageUrl
            };
        }

        public async Task<SlideDTO> DeleteAsync(DeleteSlideDTO dto)
        {
            var entity = await _SlideRepository.DeleteAsync(
                  _SlideHandler.HandleEntityAsync(
                await _SlideRepository.GetByIdAsync(x => x.Id == dto.Id)));

            return new SlideDTO
            {
                Id = entity.Id,
                Image = entity.ImageUrl
            };
        }

        public async Task<SlideDTO> UpdateAsync(UpdateSlideDTO dto)
        {
            var entity = await _SlideRepository.UpdateAsync(_mapper.Map(dto,
                  _SlideHandler.HandleEntityAsync(
                await _SlideRepository.GetByIdAsync(x => x.Id == dto.Id))));

            return new SlideDTO
            {
                Id = entity.Id,
                Image = entity.ImageUrl
            };
        }
    }
}
