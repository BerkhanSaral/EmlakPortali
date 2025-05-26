using AutoMapper;
using EmlakPortali.DTOs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PropertyController : ControllerBase
    {
        private readonly PropertyRepository _propertyRepository;
        private readonly PropertyTypeRepository _propertyTypeRepository;
        private readonly CityRepository _cityRepository;
        private readonly DistrictRepository _districtRepository;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        ResultDto _result = new ResultDto();

        public PropertyController(IWebHostEnvironment environment, UserManager<ApplicationUser> userManager, DistrictRepository districtRepository, CityRepository cityRepository, IMapper mapper, PropertyRepository propertyRepository, PropertyTypeRepository propertyTypeRepository)
        {
            _mapper = mapper;
            _propertyRepository = propertyRepository;
            _propertyTypeRepository = propertyTypeRepository;
            _districtRepository = districtRepository;
            _cityRepository = cityRepository;
            _userManager = userManager;
            _environment = environment;

        }

        [HttpGet]
        [Authorize]
        public async Task<List<PropertyDto>> List()
        {
            var property = await _propertyRepository.GetAllPropertyAsync();
            var propertyDtos = _mapper.Map<List<PropertyDto>>(property);
            return propertyDtos;
        }

        [HttpGet("{id}")]
        public async Task<PropertyDto> GetById(int id)
        {
            var property = await _propertyRepository.GetByIdAsync(id);
            var propertyDtos = _mapper.Map<PropertyDto>(property);
            return propertyDtos;
        }

        [HttpGet("GetByUser")]
        [Authorize]
        public async Task<IActionResult> GetByUser()
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized(new ResultDto { Status = false, Message = "Kullanıcı doğrulanamadı." });
            }

            var properties = await _propertyRepository.GetByUserNameAsync(username);
            var propertyDtos = _mapper.Map<List<PropertyDto>>(properties);
            return Ok(propertyDtos);
        }
        [HttpGet("propertytypes")]
        public async Task<IActionResult> GetPropertyTypes()
        {
            var propertyTypes = await _propertyTypeRepository.GetAllAsync(); // Tüm ilan tiplerini çek
            return Ok(propertyTypes.Select(pt => new { pt.Id, pt.Name }));
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PropertyDto dto)
        {
            // District kontrolü
            var district = await _districtRepository.GetByDistrictName(dto.DistrictName);
            if (district == null)
            {
                return BadRequest(new ResultDto { Status = false, Message = "Geçersiz ilçe bilgisi." });
            }

            // PropertyType kontrolü
            var propertyType = await _propertyTypeRepository.GetByPropertyTypeName(dto.PropertyTypeName);
            if (propertyType == null)
            {
                return BadRequest(new ResultDto { Status = false, Message = "Geçersiz ilan türü bilgisi." });
            }

            // Kullanıcı kontrolü (isteğe bağlı)
            var appUser = await _userManager.FindByNameAsync(dto.AppUserName);
            if (appUser == null)
            {
                return BadRequest(new ResultDto { Status = false, Message = "Geçersiz kullanıcı bilgisi." });
            }

            var property = _mapper.Map<Property>(dto);
            property.ListingDate = DateTime.Now;
            property.Created = DateTime.Now;
            property.Updated = DateTime.Now;
            property.District = district;
            property.PropertyType = propertyType;
            property.AppUser = appUser;

            property.Images = new List<PropertyImage>();

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "images");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            if (dto.Images != null && dto.Images.Count > 0)
            {
                foreach (var imageDto in dto.Images)
                {
                    property.Images.Add(new PropertyImage
                    {
                        Url = imageDto.Url,
                        IsMain = imageDto.IsMain
                    });
                }

                if (property.Images.Any())
                    property.Images.First().IsMain = true;
            }
            await _propertyRepository.AddAsync(property);
            return Ok(new ResultDto { Status = true, Message = "İlan eklendi." });
        }




        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PropertyDto dto)
        {
            var property = await _propertyRepository.GetByIdAsync(id);
            if (property == null) return NotFound();
            _mapper.Map(dto, property);
            await _propertyRepository.UpdateAsync(property);
            return Ok(new ResultDto { Status = true, Message = "Ilan güncellendi." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var property = await _propertyRepository.GetByIdAsync(id);
            if (property == null) return NotFound();
            await _propertyRepository.DeleteAsync(property.Id);
            return Ok(new ResultDto { Status = true, Message = "Ilan silindi." });
        }
    }
}

