using App.Business.DTOs.SEODTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.Services.InternalServices.Interfaces
{
    public interface ISEOService
    {
        public Task<IEnumerable<SEODTO>> GetAllAsync();
        public Task<SEODTO> GetByIdAsync(GetByIdSEODTO dto);
        public Task<SEODTO> AddAsync(CreateSEODTO dto);
        public Task<SEODTO> UpdateAsync(UpdateSEODTO dto);
        public Task<SEODTO> DeleteAsync(DeleteSEODTO dto);
    }
}
