using AutoMapper;
using EmlakPortali.DTOs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PropertyTypeController : ControllerBase
    {
        private readonly PropertyTypeRepository _propertyTypeRepository;
        private readonly IMapper _mapper;
        ResultDto _result = new ResultDto();

        public PropertyTypeController(IMapper mapper, PropertyTypeRepository propertyTypeRepository)
        {
            _mapper = mapper;
            _propertyTypeRepository = propertyTypeRepository;
        }

        [HttpGet]
        public async Task<List<PropertyTypeDto>> List()
        {
            var propertyType = await _propertyTypeRepository.GetAllAsync();
            
            var propertyTypeDtos = _mapper.Map<List<PropertyTypeDto>>(propertyType);
            
            return propertyTypeDtos;
        }

        [HttpGet("{id}")]
        public async Task<PropertyTypeDto> GetById(int id)
        {
            var propertyType = await _propertyTypeRepository.GetByIdAsync(id);
            var propertyTypeDtos = _mapper.Map<PropertyTypeDto>(propertyType);
            return propertyTypeDtos;
        }

        [HttpPost]
        public async Task<IActionResult> Create(PropertyTypeDto dto)
        {
            var propertyType = _mapper.Map<PropertyType>(dto);
            propertyType.Created = DateTime.Now;
            propertyType.Updated = DateTime.Now;

            await _propertyTypeRepository.AddAsync(propertyType);
            return Ok(new ResultDto { Status = true, Message = "Katagori eklendi." });
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PropertyTypeDto dto)
        {
            var propertyType = await _propertyTypeRepository.GetByIdAsync(id);
            propertyType.Updated = DateTime.Now;
            if (propertyType == null) return NotFound();
            _mapper.Map(dto, propertyType);
            await _propertyTypeRepository.UpdateAsync(propertyType);
            return Ok(new ResultDto { Status = true, Message = "Katagori güncellendi." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var propertyType = await _propertyTypeRepository.GetByIdAsync(id);
            if (propertyType == null) return NotFound();
            await _propertyTypeRepository.DeleteAsync(propertyType.Id);
            return Ok(new ResultDto { Status = true, Message = "Katagori silindi." });
        }
    }
}

