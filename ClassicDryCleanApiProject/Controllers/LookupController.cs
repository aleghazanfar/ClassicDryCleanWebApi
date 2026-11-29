using ClassicDryCleanApiProject.Utilities;
using DataBaseModels.Enums;
using Infrastructure.Features.LookupsDTO;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace ClassicDryCleanApiProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LookupController : ControllerBase
    {
        private readonly ILookupRepository _lookupService;

        public LookupController(ILookupRepository lookupService)
        {
            _lookupService = lookupService;
        }
        // GET: api/Lookup
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _lookupService.GetAllAsync();
            return Ok(result);
        }
       
        // GET: api/Lookup/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _lookupService.GetByIdAsync(id);
            if (result is null)
            {
                return NotFound(new { Message = $"Lookup record with ID {id} was not found." });
            }
            return Ok(result);
        }

        // GET: api/Lookup/type/Category
        [HttpGet("type/{type}")]
        public async Task<IActionResult> GetByType(string type)
        {
            if (!Enum.TryParse<LookUpTypes>(type, ignoreCase: true, out var lookupType) || !Enum.IsDefined(typeof(LookUpTypes), lookupType))
            {
                return BadRequest(new { Message = "Invalid lookup type. Use Category, Article, or Service." });
            }

            var result = await _lookupService.GetByTypeAsync(lookupType);

            return Ok(result);


        }
        // GET: api/Lookup/category/5
        [HttpGet("category/{categoryId:int}")]
        public async Task<IActionResult> GetByCategoryId(int categoryId)
        {
            var result = await _lookupService.GetByParentIdAsync(categoryId);
            if (result is null)
            {
                return BadRequest(new { Message = "Invalid category ID." });
            }

            return Ok(result);



        }

        // POST: api/Lookup
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LookupDTO dto)
        {
            try
            {
                var result = await _lookupService.CreateAsync(dto);
                if (result == null)
                {
                    var ErrorResponse = new ResponseModel()
                    {
                        Message = "Something Went Wrong!",
                        Status = ReasonPhrases.GetReasonPhrase(StatusCodes.Status400BadRequest),
                        StatusCode = StatusCodes.Status400BadRequest,
                    };
                    return new JsonResult(ErrorResponse);
                }
                else
                {
                    var SuccessResponse = new ResponseModel()
                    {
                        Message = "Lookup Successfully Created!",
                        Status = ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK),
                        StatusCode = StatusCodes.Status200OK,
                        Data = dto
                    };
                    return new JsonResult(SuccessResponse);
                }

            }
            catch (Exception ex)
            {

                return BadRequest(new { Message = ex.Message });
            }


        }


    }
}
