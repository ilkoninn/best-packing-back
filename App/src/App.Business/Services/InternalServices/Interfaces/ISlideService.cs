using App.Business.DTOs.SlideDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.Services.InternalServices.Interfaces
{
    public interface ISlideService
    {
        public Task<IEnumerable<SlideDTO>> GetAllAsync();
        public Task<SlideDTO> GetByIdAsync(GetByIdSlideDTO dto);
        public Task<SlideDTO> AddAsync(CreateSlideDTO dto);
        public Task<SlideDTO> UpdateAsync(UpdateSlideDTO dto);
        public Task<SlideDTO> DeleteAsync(DeleteSlideDTO dto);
    }
}
