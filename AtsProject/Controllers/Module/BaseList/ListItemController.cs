using AtsProject.Configuration;
using BaseApplication.ItemList;
using BusinessService.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace AtsProject.Controllers.Module.BaseList
{
    
    [ApiController]
    [Route("api/v1/BaseList")]
    public class ListItemController : BaseController
    {
        public readonly ItemList _itemList;
        public readonly ILoggerService _logger;
        public ListItemController(ItemList itemList, ILoggerService logger)
        {
            _itemList = itemList;
            _logger = logger;
        }
        [HttpGet]
        [Route("AllList")]
        public async Task<ActionResult> GetAllList()
        {
            try
            {
                var data =await _itemList.GetAll();
                if (data == null)
                {
                    await _logger.Add("Item List Get List method", "Api status code returning 404 (Not Foudn)");
                    return StatusCode(StatusCodes.Status404NotFound, "List data not found");
                }
                return Ok(data);
            }
            catch(Exception ex)
            {
                await _logger.Add("Item List Get List method", "Api status code returning 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("ListByListType")]
        public async Task<ActionResult> GetAllListByListType(string listtype)
        {
            try
            {
                var data = await _itemList.GetListByListId(listtype);
                if(data == null)
                {
                    await _logger.Add("", "");
                    return StatusCode(StatusCodes.Status404NotFound, "Api status code returning 404 (Not found)");
                }
                return Ok(data);
            }
            catch(Exception ex)
            {
                await _logger.Add("Item List Get By List Id", "Api status code returning status 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
