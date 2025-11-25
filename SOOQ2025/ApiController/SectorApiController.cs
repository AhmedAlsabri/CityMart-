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
    public class SectorApiController : ControllerBase
    {
        private readonly SOOQ2025Context _context;
        public SectorApiController(SOOQ2025Context context)
        {
            this._context = context;
        }
        [HttpGet("GetAll")]
        public async Task<ActionResult<ResultModel<List<Section>>>> GetAll()
        {
            try
            {
                var res = await _context.Sectors.ToListAsync();
                //var res =  await _context.Users.Where(x=>x.Id==1).ToListAsync();

                if (res == null)
                {
                    return Ok(new ResultModel<List<Sector>> { Data = new List<Sector>(), Success = true, Massage = "successful " });
                }
                return Ok(new ResultModel<List<Sector>> { Data = res, Success = true, Massage = "successful " });

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<List<Sector>> { Data = new List<Sector>(), Success = false, Massage = e.Message });

            }

        }

        [HttpGet("GetById")]
        public async Task<ActionResult<Sector>> GetById(int id)
        {
            try
            {
                var Sectorss = await _context.Sectors.FindAsync(id);

                if (Sectorss == null)
                {
                    return Ok(new ResultModel<Sector> { Data = new Sector(), Success = false, Massage = "Not found or id is not correct  " });
                }
                return Ok(new ResultModel<Sector> { Data = Sectorss, Success = true, Massage = "successful " });


            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Sector> { Data = new Sector(), Success = false, Massage = e.Message });

            }

        }

    }

}
