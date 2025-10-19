using App.API.Controllers.Commons;
using App.Business.DTOs.SlideDTOs;
using App.Business.Services.InternalServices.Interfaces;
using App.Business.Validators.SlideValidator;
 using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App.API.Controllers
{
    public class SlideController : BaseController
    {
        private readonly ISlideService _SlideService;

        public SlideController(ISlideService SlideService)
        {
            _SlideService = SlideService;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _SlideService.GetAllAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var dto = new GetByIdSlideDTO() { Id = id };
            var validations = await new GetByIdSlideDTOValidator().ValidateAsync(dto);

            return validations.IsValid ? Ok(await _SlideService.GetByIdAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddAsync([FromForm] CreateSlideDTO dto)
        {
            var validations = await new CreateSlideDTOValidator().ValidateAsync(dto);

            return validations.IsValid ? StatusCode(201, await _SlideService.AddAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteSlide(int id)
        {
            var dto = new DeleteSlideDTO() { Id = id };
            var validations = await new DeleteSlideDTOValidator().ValidateAsync(dto);

            return validations.IsValid ? Ok(await _SlideService.DeleteAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateSlide([FromForm] UpdateSlideDTO dto)
        {
            var validations = await new UpdateSlideDTOValidator().ValidateAsync(dto);

            return validations.IsValid ? Ok(await _SlideService.UpdateAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }

    }
}
