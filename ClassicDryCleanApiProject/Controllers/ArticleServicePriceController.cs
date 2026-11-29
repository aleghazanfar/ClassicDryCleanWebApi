using ClassicDryCleanApiProject.Utilities;
using Infrastructure.Features.LookupsDTO;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.SqlClient;

namespace ClassicDryCleanApiProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticleServicePriceController : ControllerBase
    {
        private readonly IArticleServicePriceRepository _priceService;

        public ArticleServicePriceController(IArticleServicePriceRepository articleServicePriceRepository)
        {
            _priceService = articleServicePriceRepository;
        }

        // GET: api/ArticleServicePrice
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _priceService.GetAllAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unable to retrieve article service prices.");
            }
        }
        // GET: api/ArticleServicePrice/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        Message = "Invalid price record ID."
                    });
                }

                var result = await _priceService.GetByIdAsync(id);

                if (result is null)
                {
                    return NotFound(new
                    {
                        Message = "Article service price not found."
                    });
                }

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unable to retrieve the price record.");
            }
        }


        // GET: api/ArticleServicePrice/article/5
        [HttpGet("article/{articleId:int}")]
        public async Task<IActionResult> GetByArticleId(int articleId)
        {
            try
            {
                if (articleId <= 0)
                {
                    return BadRequest(new
                    {
                        Message = "Invalid article ID."
                    });
                }

                var result =
                    await _priceService.GetByArticleIdAsync(articleId);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unable to retrieve article prices.");
            }
        }

        //GET:api/ArticleServicePrice/articleId/16/serviceId/11
        [HttpGet("articleId/{articleId:int}/serviceId/{serviceId:int}")]
        public async Task<IActionResult> GetByArticleAndServiceId(int articleId, int serviceId)
        {
            try
            {
                if (articleId <= 0 || serviceId <= 0)
                {
                    return BadRequest(new
                    {
                        Message = "Invalid article or service ID."
                    });
                }
                var result = await _priceService.GetByArticleAndServiceAsync(articleId, serviceId);
                if (result is null)
                {
                    return NotFound(new
                    {
                        Message = "Article service price not found."
                    });
                }
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unable to retrieve the article service price.");
            }
        }
        // POST: api/ArticleServicePrice
        [HttpPost]
        public async Task<IActionResult> Create( [FromBody] ArticleServicePriceDTO dto)
        {
            try
            {
                var result = await _priceService.CreateAsync(dto);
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
                        Message = "Article Service Price Successfully Created!",
                        Status = ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK),
                        StatusCode = StatusCodes.Status200OK,
                        Data = dto
                    };
                    return new JsonResult(SuccessResponse);
                }


            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                return Conflict(new
                {
                    Message =
                        "A price already exists for this article and service."
                });
            }
            catch (Exception ex)
            {
               

                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unable to create article service price.");
            }
        }

    }
}
