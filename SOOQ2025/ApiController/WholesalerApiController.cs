using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.ViewModel;

namespace SOOQ2025.ApiController
{
    [Route("api/[controller]")]
    [ApiController]

    public class WholesalerApiController : ControllerBase
    {
        private readonly SOOQ2025Context _context;
        private readonly UserManager<User> userManager;
        public WholesalerApiController(SOOQ2025Context context,UserManager<User> userManager )
        {
            this.userManager = userManager;
            this._context = context;
        }
        [HttpGet("GetAll")]
        public async Task<ActionResult<ResultModel<List<Wholesaler>>>> GetAll()
        {
            try
            {
                var res = await _context.Wholesalers.ToListAsync();
                //var res =  await _context.Users.Where(x=>x.Id==1).ToListAsync();

                if (res == null)
                {
                    return Ok(new ResultModel<List<Wholesaler>> { Data = new List<Wholesaler>(), Success = true, Massage = "successful " });
                }
                return Ok(new ResultModel<List<Wholesaler>> { Data = res, Success = true, Massage = "successful " });

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<List<Wholesaler>> { Data = new List<Wholesaler>(), Success = false, Massage = e.Message });

            }

        }

        [HttpGet("GetById")]
        public async Task<ActionResult<Wholesaler>> GetById(int id)
        {
            try
            {
                var res = await _context.Wholesalers.FindAsync(id);

                if (res == null)
                {
                    return Ok(new ResultModel<Wholesaler> { Data = new Wholesaler(), Success = false, Massage = "Not found or id is not correct  " });
                }
                return Ok(new ResultModel<Wholesaler> { Data = res, Success = true, Massage = "successful " });


            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Wholesaler> { Data = new Wholesaler(), Success = false, Massage = e.Message });

            }

        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(Wholesaler entity)
        {
            if (entity.IdWho != 0)
            {
                return Ok(new ResultModel<Wholesaler> { Data = entity, Success = false, Massage = "Not found or id not equale 0  " });
            }


            try
            {
                if (UsersExists(entity.IdWho))
                {
                    _context.Entry(entity).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    return Ok(new ResultModel<Wholesaler> { Data = entity, Success = true, Massage = "successful edit" });

                }
                else
                {
                    return Ok(new ResultModel<Wholesaler> { Data = entity, Success = false, Massage = "id Not found  " });

                }

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Wholesaler> { Data = entity, Success = false, Massage = e.Message });

            }

        }

        public class SignUpDto
        {
            public string email { get; set; }
            public string password { get; set; }
            public WholesalerVM wholesaler { get; set; }
        }

        [HttpPost("Add")]
        public async Task<ActionResult<ResultModel<Wholesaler>>> Add([FromBody] SignUpDto dto)
        {
            try
            {
                // التحقق من وجود البريد الإلكتروني
                var existingUser = await userManager.FindByEmailAsync(dto.email);
                if (existingUser != null)
                {
                    return BadRequest(new ResultModel<Wholesaler>
                    {
                        Data = new Wholesaler(),
                        Success = false,
                        Massage = "البريد الإلكتروني موجود مسبقًا"
                    });
                }
                // dto.wholesaler.UserId = "";

                // إنشاء مستخدم جديد
                var newUser = new User
                {
                    Fullname = dto.wholesaler.Fullname, // إذا كان الاسم الكامل موجود ضمن بيانات التاجر
                    Email = dto.email,
                    UserName = dto.email,
                };

                var userCreationResult = await userManager.CreateAsync(newUser, dto.password);
                if (!userCreationResult.Succeeded)
                {
                    return BadRequest(new ResultModel<Wholesaler>
                    {
                        Data = new Wholesaler(),
                        Success = false,
                        Massage = "فشل إنشاء المستخدم"
                    });
                }

                // إنشاء بيانات التاجر وربطها بالمستخدم
                var newWholesaler = new Wholesaler
                {
                    Address = dto.wholesaler.Address,
                    Phone = dto.wholesaler.Phone,
                    Nametrading = dto.wholesaler.Nametrading,
                    logo = dto.wholesaler.logo,
                    recordImg = dto.wholesaler.recordImg,
                    IdSector = dto.wholesaler.IdSector,
                    UserId = newUser.Id,
                };

                newWholesaler.IdWho = 0; // تأكيد أنه سيتم إنشاء سجل جديد
                newWholesaler.UserId = newUser.Id;

                await _context.Wholesalers.AddAsync(newWholesaler);
                await _context.SaveChangesAsync();

                return Ok(new ResultModel<Wholesaler>
                {
                    Data = newWholesaler,
                    Success = true,
                    Massage = "تم الإنشاء بنجاح"
                });
            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Wholesaler>
                {
                    Data = new Wholesaler(),
                    Success = false,
                    Massage = e.Message
                });
            }
        }

       // POST: api/Users
      // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost("Add")]
        public async Task<ActionResult<Wholesaler>> Add(Wholesaler entity)
        {
            try
            {
                entity.IdWho = 0;
                await _context.Wholesalers.AddAsync(entity);
                await _context.SaveChangesAsync();

                return Ok(new ResultModel<Wholesaler> { Data = entity, Success = true, Massage = "successful " });
            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Wholesaler> { Data = new Wholesaler(), Success = false, Massage = e.Message });

            }
        }

        [HttpGet("DeleteById")]
        public async Task<IActionResult> DeleteById(int id)
        {
            try
            {
                var res = await _context.Wholesalers.FindAsync(id);
                if (res == null)
                {
                    return Ok(new ResultModel<Wholesaler> { Data = new Wholesaler(), Success = false, Massage = "id Not found  " });
                }

                _context.Wholesalers.Remove(res);
                await _context.SaveChangesAsync();
                return Ok(new ResultModel<Wholesaler> { Data = res, Success = true, Massage = "successful " });

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Wholesaler> { Data = new Wholesaler(), Success = false, Massage = e.Message });

            }
        }

        private bool UsersExists(int id)
        {
            return _context.Wholesalers.Any(e => e.IdWho == id);
        }

    }
}
