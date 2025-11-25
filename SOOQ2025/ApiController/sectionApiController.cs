using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;

namespace SOOQ2025.ApiController
{
    [Route("api/[controller]")]
    [ApiController]
    public class sectionApiController : ControllerBase
    {
        
        private readonly SOOQ2025Context _context;
        public sectionApiController(  SOOQ2025Context context)
        {
            this._context = context;

         
        }
        [HttpGet("GetAll")]
        public async Task<ActionResult<ResultModel<List<Section>>>> GetAll()
        {
            try
            {
                var res = await _context.Sections.ToListAsync();
                //var res =  await _context.Users.Where(x=>x.Id==1).ToListAsync();

                if (res == null)
                {
                    return Ok(new ResultModel<List<Section>> { Data = new List<Section>(), Success = true, Massage = "successful " });
                }
                return Ok(new ResultModel<List<Section>> { Data = res, Success = true, Massage = "successful " });

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<List<Section>> { Data = new List<Section>(), Success = false, Massage = e.Message });

            }

        }

        [HttpGet("GetById")]
        public async Task<ActionResult<Section>> GetById(int id)
        {
            try
            {
                var Section = await _context.Sections.FindAsync(id);

                if (Section == null)
                {
                    return Ok(new ResultModel<Section> { Data = new Section(), Success = false, Massage = "Not found or id is not correct  " });
                }
                return Ok(new ResultModel<Section> { Data = Section, Success = true, Massage = "successful " });


            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Section> { Data = new Section(), Success = false, Massage = e.Message });

            }

        }

      
    }
}
