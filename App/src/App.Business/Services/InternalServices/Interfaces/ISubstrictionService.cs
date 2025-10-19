using App.Business.DTOs.SubscriptionDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.Services.InternalServices.Interfaces
{
    public interface ISubscriptionService
    {
        public Task<IEnumerable<SubscriptionDTO>> GetAllAsync();
        public Task GetSub(UserIdSubscriptionDTO userId);
        public Task<SubscriptionDTO> GetByIdAsync(GetByIdSubscriptionDTO dto);
        public Task<SubscriptionDTO> AddAsync(CreateSubscriptionDTO dto);
        public Task<SubscriptionDTO> UpdateAsync(UpdateSubscriptionDTO dto);
        public Task<SubscriptionDTO> DeleteAsync(DeleteSubscriptionDTO dto);
    }
}
