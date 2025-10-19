using App.API.Controllers.Commons;
using App.Business.DTOs.SubscriptionDTOs;
using App.Business.Services.InternalServices.Interfaces;
using App.Business.Validators.SubscriptionValidator;
using AppTech.Business.Validators.SubscriptionValidator;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace App.API.Controllers
{
    public class SubscriptionController : APIController
    {
        private readonly ISubscriptionService _SubscriptionService;

        public SubscriptionController(ISubscriptionService SubscriptionService)
        {
            _SubscriptionService = SubscriptionService;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _SubscriptionService.GetAllAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var dto = new GetByIdSubscriptionDTO() { Id = id };
            var validations = await new GetByIdSubscriptionDTOValidator().ValidateAsync(dto);

            return validations.IsValid ? Ok(await _SubscriptionService.GetByIdAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }
        [HttpGet("user-id")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetSub(UserIdSubscriptionDTO userId)
        {
             var validations = await new UserIdSubscriptionDTOValidator().ValidateAsync(userId);
            return validations.IsValid ? Ok(  _SubscriptionService.GetSub(userId)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddAsync([FromForm] CreateSubscriptionDTO dto)
        {
            var validations = await new CreateSubscriptionDTOValidator().ValidateAsync(dto);

            return validations.IsValid ? StatusCode(201, await _SubscriptionService.AddAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteSubscription(int id)
        {
            var dto = new DeleteSubscriptionDTO() { Id = id };
            var validations = await new DeleteSubscriptionDTOValidator().ValidateAsync(dto);

            return validations.IsValid ? Ok(await _SubscriptionService.DeleteAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateSubscription([FromForm] UpdateSubscriptionDTO dto)
        {
            var validations = await new UpdateSubscriptionDTOValidator().ValidateAsync(dto);

            return validations.IsValid ? Ok(await _SubscriptionService.UpdateAsync(dto)) :
                BadRequest(new { Errors = validations.Errors.Select(e => e.ErrorMessage).ToList() });
        }
    }
}
