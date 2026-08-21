using AtsProject.Configuration;
using BaseApplication.ItemList;
using BusinessService.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace AtsProject.Controllers.Module.BaseList
{
    
    [ApiController]
    [Route("api/v1/BaseList")]
    public class ListItemController : BaseController
    {
        public readonly ItemListBase _itemList;
        public readonly ILoggerService _logger;
        public ListItemController(ItemListBase itemList, ILoggerService logger)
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
        [HttpGet]
        [Route("CountryList")]
        public async Task<ActionResult> GetAllCountry()
        {
            try
            {
                var data = await _itemList.GetCountryList();
                if (data == null)
                {
                    await _logger.Add("Item List Get Country List", "Api status code returning 404 (Not Found)");
                    return StatusCode(StatusCodes.Status404NotFound, "Country list not found");
                }
                return Ok(data);
            }
            catch(Exception ex)
            {
                await _logger.Add("Item List Get By List Id", "Api status code returning status 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("CompanyList")]
        public async Task<ActionResult> GetCompanyList()
        {
            try
            {
                var data = await _itemList.GetCompanyList();
                if (data == null)
                {
                    await _logger.Add("Item List Get Company List", "Api status code returning 404 (Not Found)");
                    return StatusCode(StatusCodes.Status404NotFound, "Company list not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                await _logger.Add("Item List Get Company List", "Api status code returning status 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("DepartmentList")]
        public async Task<ActionResult> GetDepartmentList()
        {
            try
            {
                var data = await _itemList.GetDepartmentList();
                if (data == null)
                {
                    await _logger.Add("Item List Get Department List", "Api status code returning 404 (Not Found)");
                    return StatusCode(StatusCodes.Status404NotFound, "Department list not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                await _logger.Add("Item List Get Department List", "Api status code returning status 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("DesignationList")]
        public async Task<ActionResult> GetDesignationList()
        {
            try
            {
                var data = await _itemList.GetDesignationList();
                if (data == null)
                {
                    await _logger.Add("Item List Get Designation List", "Api status code returning 404 (Not Found)");
                    return StatusCode(StatusCodes.Status404NotFound, "Designation list not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                await _logger.Add("Item List Get Designation List", "Api status code returning status 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("SectionList")]
        public async Task<ActionResult> GetSectionList()
        {
            try
            {
                var data = await _itemList.GetSectionList();
                if (data == null)
                {
                    await _logger.Add("Item List Get Section List", "Api status code returning 404 (Not Found)");
                    return StatusCode(StatusCodes.Status404NotFound, "Section list not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                await _logger.Add("Item List Get Section List", "Api status code returning status 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("LocationList")]
        public async Task<ActionResult> GetLocationList()
        {
            try
            {
                var data = await _itemList.GetLocationList();
                if (data == null)
                {
                    await _logger.Add("Item List Get Location List", "Api status code returning 404 (Not Found)");
                    return StatusCode(StatusCodes.Status404NotFound, "Location list not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                await _logger.Add("Item List Get Location List", "Api status code returning status 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("StateList")]
        public async Task<ActionResult> GetStateList()
        {
            try
            {
                var data = await _itemList.GetStateList();
                if (data == null)
                {
                    await _logger.Add("Item List Get State List", "Api status code returning 404 (Not Found)");
                    return StatusCode(StatusCodes.Status404NotFound, "State list not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                await _logger.Add("Item List Get State List", "Api status code returning status 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Route("GenericListById")]
        public async Task<ActionResult> GenericListById( string listtype)
        {
            try
            {
                var data = await _itemList.GetGenericListByType(listtype);
                if (data == null)
                {
                    await _logger.Add("Item List Get Generic List", "Api status code returning 404 (Not Found)");
                    return StatusCode(StatusCodes.Status404NotFound, "Generic list not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                await _logger.Add("Item List Get Generic List", "Api status code returning status 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        [Route("InterviewerListByJobId")]
        public async Task<ActionResult> GetInterviewerListByJobId(int? jobid)
        {
            try
            {
                var data = await _itemList.GetInterviewerListByJobId(jobid);
                if (data == null)
                {
                    await _logger.Add("Item List Get Interviewer List By Job Id", "Api status code returning 404 (Not Found)");
                    return StatusCode(StatusCodes.Status404NotFound, "Interviewer list not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                await _logger.Add("Item List Get Interviewer List By Job Id", "Api status code returning status 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
