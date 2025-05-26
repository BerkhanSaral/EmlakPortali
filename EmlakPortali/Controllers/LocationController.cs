using AutoMapper;
using EmlakPortali.DTOs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly CityRepository _cityRepository;
        private readonly DistrictRepository _districtRepository;
        private readonly PropertyRepository _propertyRepository;
        private readonly IMapper _mapper;

        public LocationController(CityRepository cityRepository,DistrictRepository districtRepository, PropertyRepository propertyRepository, IMapper mapper)
        {
            _cityRepository = cityRepository;
            _districtRepository = districtRepository;
            _propertyRepository = propertyRepository;
            _mapper = mapper;
        }

        [HttpGet("ByCityName/{cityName}")]
        public async Task<IActionResult> GetDistrictsByCityName(string cityName)
        {
            var city = await _cityRepository.FindByNameAsync(cityName);
            if (city == null)
                return NotFound("Şehir bulunamadı.");

            var districts = await _districtRepository.GetByCityIdAsync(city.Id);

            var districtDtos = _mapper.Map<List<DistrictDto>>(districts);
            return Ok(districtDtos);
        }



        // *** CITY CRUD ***

        [HttpGet("cities")]
        public async Task<IActionResult> GetAllCities()
        {
            var cities = await _cityRepository.GetAllAsync();
            var cityDtos = _mapper.Map<List<CityDto>>(cities);
            return Ok(cityDtos);
        }

        [HttpGet("cities/{id}")]
        public async Task<IActionResult> GetCityById(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null) return NotFound();
            return Ok(_mapper.Map<CityDto>(city));
        }

        [HttpPost("cities")]
        public async Task<IActionResult> CreateCity(CityDto cityDto)
        {
            var existingCity = await _cityRepository.FindByNameAsync(cityDto.Name);
            if (existingCity != null)
            {
                return Conflict("Bu şehir zaten mevcut.");
            }


            var city = _mapper.Map<City>(cityDto);
            await _cityRepository.AddAsync(city);
            return CreatedAtAction(nameof(GetCityById), new { id = city.Id }, _mapper.Map<CityDto>(city));
        }

        [HttpPut("cities/{id}")]
        public async Task<IActionResult> UpdateCity(int id, CityDto cityDto)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null) return NotFound();

            _mapper.Map(cityDto, city);
            await _cityRepository.UpdateAsync(city);
            return NoContent();
        }

        [HttpDelete("cities/{id}")]
        public async Task<IActionResult> DeleteCity(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);  // Burada city nesnesi alınmalı
            if (city == null) return NotFound();  // Eğer city null ise, 404 dön
            await _cityRepository.DeleteAsync(city.Id);  // Şehri sil
            return NoContent();  // 204 döndür
        }

        // *** DISTRICT CRUD ***

        [HttpGet("districts")]
        public async Task<IActionResult> GetAllDistricts()
        {
            var districts = await _districtRepository.GetAllAsync();
            return Ok(_mapper.Map<List<DistrictDto>>(districts));
        }

        [HttpGet("districts/{id}")]
        public async Task<IActionResult> GetDistrictById(int id)
        {
            var district = await _districtRepository.GetByIdAsync(id);
            if (district == null) return NotFound();
            return Ok(_mapper.Map<DistrictDto>(district));
        }

        [HttpPost("districts")]
        public async Task<IActionResult> CreateDistrict(DistrictDto districtDto)
        {
            // CityId'nin geçerli olup olmadığını kontrol et
            var city = await _cityRepository.GetByIdAsync(districtDto.CityId);

            if (city == null)
            {
                return BadRequest("Geçersiz CityId. Bu şehir mevcut değil.");
            }

            // DTO'yu Domain modeline dönüştür
            var district = _mapper.Map<District>(districtDto);

            // District'i ekle
            await _districtRepository.AddAsync(district);

            // Başarılı bir şekilde ekledikten sonra, yeni district'i döndür
            return CreatedAtAction(nameof(GetDistrictById), new { id = district.Id }, _mapper.Map<DistrictDto>(district));
        }

        [HttpPut("districts/{id}")]
        public async Task<IActionResult> UpdateDistrict(int id, DistrictDto districtDto)
        {
            var district = await _districtRepository.GetByIdAsync(id);
            if (district == null) return NotFound();

            _mapper.Map(districtDto, district);
            await _districtRepository.UpdateAsync(district);
            return NoContent();
        }

        [HttpDelete("districts/{id}")]
        public async Task<IActionResult> DeleteDistrict(int id)
        {
            var district = await _districtRepository.GetByIdAsync(id);
            if (district == null) return NotFound();

            await _districtRepository.DeleteAsync(district.Id);
            return NoContent();
        }

      

    }
}

