using App.Business.DTOs.SEODTOs;
using App.Business.Services.InternalServices.Interfaces;
using App.Core.Entities;
using App.DAL.Repositories.Interfaces;
using App.Shared.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace App.Business.Services.InternalServices.Abstractions
{
    public class SEOService : ISEOService
    {
        private readonly ISEORepository _seoRepository;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _http;

        public SEOService(ISEORepository seoRepository, IMapper mapper, IHttpContextAccessor http)
        {
            _seoRepository = seoRepository;
            _mapper = mapper;
            _http = http;
        }

        public async Task<IEnumerable<SEODTO>> GetAllAsync()
        {
            var entities = await _seoRepository.GetAllAsync(x => !x.IsDeleted);
            var seoDTOs = entities.Select(entity => MapToSEODTOWithMetaTags(entity));
            return seoDTOs;
        }

        public async Task<SEODTO> GetByIdAsync(GetByIdSEODTO dto)
        {
            var entity = await _seoRepository.GetByIdAsync(x => x.Id == dto.Id);
            if (entity == null)
            {
                throw new Exception("SEO entry not found");
            }

            return MapToSEODTOWithMetaTags(entity);
        }

        public async Task<SEODTO> AddAsync(CreateSEODTO dto)
        {
            var entity = _mapper.Map<SeoData>(dto);
            entity = await _seoRepository.AddAsync(entity);

            return MapToSEODTOWithMetaTags(entity);
        }

        public async Task<SEODTO> UpdateAsync(UpdateSEODTO dto)
        {
            var existingEntity = await _seoRepository.GetByIdAsync(x => x.Id == dto.Id);
            if (existingEntity == null)
            {
                throw new Exception("SEO entry not found");
            }

            _mapper.Map(dto, existingEntity);
            var updatedEntity = await _seoRepository.UpdateAsync(existingEntity);

            return MapToSEODTOWithMetaTags(updatedEntity);
        }

        public async Task<SEODTO> DeleteAsync(DeleteSEODTO dto)
        {
            var entity = await _seoRepository.GetByIdAsync(x => x.Id == dto.Id);
            if (entity == null)
            {
                throw new Exception("SEO entry not found");
            }

            var deletedEntity = await _seoRepository.DeleteAsync(entity);

            return MapToSEODTOWithMetaTags(deletedEntity);
        }

        private SEODTO MapToSEODTOWithMetaTags(SeoData entity)
        {
            return new SEODTO
            {
                Id = entity.Id,
                MetaDescription = $"<meta name=\"description\" content=\"{entity.MetaDescription}\">",
                MetaTitle = $"<meta name=\"title\" content=\"{entity.MetaTitle}\">",
                AltText = entity.AltText,
                AnchorText = entity.AnchorText,
                MetaTags = entity.MetaTags,
                Url = entity.Url,
                RedirectUrl = entity.RedirectUrl
            };
        }
    }
}
