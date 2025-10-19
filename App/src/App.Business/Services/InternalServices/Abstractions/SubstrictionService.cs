//using App.Business.DTOs.SubscriptionDTOs;
//using App.Business.Services.ExternalServices.Interfaces;
//using App.Business.Services.InternalServices.Interfaces;
//using App.Core.Entities;
//using App.Core.Entities.Identity;
//using App.DAL.Handlers.Interfaces;
//using App.DAL.Repositories.Interfaces;
//using AutoMapper;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace App.Business.Services.InternalServices.Abstractions
//{
//    public class SubscriptionService : ISubscriptionService
//    {
//        //protected readonly ISubscriptionRepository _SubscriptionRepository;
//        protected readonly ISubscriptionHandler _SubscriptionHandler;
//        protected readonly UserManager<User> _userManager; 
//        protected readonly IMailService _mailService;
//        protected readonly IMapper _mapper;

//        public SubscriptionService(ISubscriptionRepository SubscriptionRepository, IMapper mapper, IConfiguration configuration, ISubscriptionHandler SubscriptionHandler, UserManager<User> userManager, IMailService mailService)
//        {
//            _SubscriptionRepository = SubscriptionRepository;
//            _mapper = mapper;
//            _SubscriptionHandler = SubscriptionHandler;
//            _userManager = userManager;
//            _mailService = mailService;
//        }

//        public async Task<IEnumerable<SubscriptionDTO>> GetAllAsync()
//        {

//            var entities = (await _SubscriptionRepository.GetAllAsync(
//                x => x.IsDeleted == false))
//                .Select(e => new SubscriptionDTO
//                { 
//                });

//            return  entities;
//        }
//        public async Task GetSub(UserIdSubscriptionDTO userId)
//        {
//            var user =await _userManager.FindByIdAsync(userId.userId);
//            await _mailService.SendSubscriptionService(user);
            
//        }
//        public async Task<SubscriptionDTO> GetByIdAsync(GetByIdSubscriptionDTO dto)
//        {
//            var entity = _SubscriptionHandler.HandleEntityAsync(
//                await _SubscriptionRepository.GetByIdAsync(x => x.Id == dto.Id));

//            return new SubscriptionDTO
//            {
                 
//            };
//        }

//        public async Task<SubscriptionDTO> AddAsync(CreateSubscriptionDTO dto)
//        {
//            var entity = await _SubscriptionRepository.AddAsync(_mapper.Map<Subscription>(dto));

//            return new SubscriptionDTO
//            {
                 
//            };
//        }

//        public async Task<SubscriptionDTO> DeleteAsync(DeleteSubscriptionDTO dto)
//        {
//            var entity = await _SubscriptionRepository.DeleteAsync(
//                  _SubscriptionHandler.HandleEntityAsync(
//                await _SubscriptionRepository.GetByIdAsync(x => x.Id == dto.Id)));

//            return new SubscriptionDTO
//            {
                 
//            };
//        }

//        public async Task<SubscriptionDTO> UpdateAsync(UpdateSubscriptionDTO dto)
//        {
//            var entity = await _SubscriptionRepository.UpdateAsync(_mapper.Map(dto,
//                  _SubscriptionHandler.HandleEntityAsync(
//                await _SubscriptionRepository.GetByIdAsync(x => x.Id == dto.Id))));

//            return new SubscriptionDTO
//            {
                 
//            };
//        }
//    }
//}
