using App.API.Controllers.Commons;
using App.Business.DTOs.SEODTOs;
using App.Business.Services.InternalServices.Interfaces;
using App.Business.Validators.SEOValidator;
using AppTech.Business.Validators.SEOValidator;
using Microsoft.AspNetCore.Mvc;

namespace App.API.Controllers
{
    public class SEOController : BaseController
    {
        private readonly ISEOService _seoService;

        public SEOController(ISEOService seoService)
        {
            _seoService = seoService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _seoService.GetAllAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var dto = new GetByIdSEODTO { Id = id };
            var validations = await new GetByIdSEODTOValidator().ValidateAsync(dto);

            return validations.IsValid ? Ok(await _seoService.GetByIdAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddAsync([FromForm] CreateSEODTO dto)
        {
            var validations = await new CreateSEODTOValidator().ValidateAsync(dto);

            return validations.IsValid ? StatusCode(201, await _seoService.AddAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteSEO(int id)
        {
            var dto = new DeleteSEODTO { Id = id };
            var validations = await new DeleteSEODTOValidator().ValidateAsync(dto);

            return validations.IsValid ? Ok(await _seoService.DeleteAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateSEO([FromForm] UpdateSEODTO dto)
        {
            var validations = await new UpdateSEODTOValidator().ValidateAsync(dto);

            return validations.IsValid ? Ok(await _seoService.UpdateAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }
    }
}
