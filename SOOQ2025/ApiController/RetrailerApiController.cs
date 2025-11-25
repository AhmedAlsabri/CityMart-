using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;
using SOOQ2025.ViewModel;

namespace SOOQ2025.ApiController
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetrailerApiController : ControllerBase
    {
        private readonly UserManager<User> userManager;


        private readonly IRetrailRepositry repositry;
        private readonly IWebHostEnvironment env;
        private readonly SOOQ2025Context context;
        public RetrailerApiController(IRetrailRepositry repositry, IWebHostEnvironment env, SOOQ2025Context context, UserManager<User> userManager)
        {
            this.context = context;
            this.repositry = repositry;
            this.env = env;
            this.userManager = userManager;
        }
        // GET: 
        [HttpGet("GetAll")]
        public async Task<ActionResult<ResultModel<List<Retrailer>>>> GetAll()
        {
            try
            {
               // var res = repositry.GetAll().ToList();
                var res = await context.Retrailers.ToListAsync();

                //var res =  await _context.Categoriess.Where(x=>x.Id==1).ToListAsync();

                if (res == null)
                {
                    return Ok(new ResultModel<List<Retrailer>> { Data = new List<Retrailer>(), Success = true, Massage = "successful " });
                }
                return Ok(new ResultModel<List<Retrailer>> { Data = res, Success = true, Massage = "successful " });

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<List<Retrailer>> { Data = new List<Retrailer>(), Success = false, Massage = e.Message });

            }

        }

        [HttpGet("GetById")]
        public async Task<ActionResult<Categories>> GetById(int id)
        {
            try
            {
                //  var Categoriess = repositry.GetById(id);
                var res = await context.Retrailers.FindAsync(id);

                if (res == null)
                {
                    return Ok(new ResultModel<Retrailer> { Data = new Retrailer(), Success = false, Massage = "Not found or id is not correct  " });
                }
                return Ok(new ResultModel<Retrailer> { Data = res, Success = true, Massage = "successful " });


            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Retrailer> { Data = new Retrailer(), Success = false, Massage = e.Message });

            }

        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(Retrailer entity)
        {
            if (entity.IdRetrail != 0)
            {
                return Ok(new ResultModel<Retrailer> { Data = entity, Success = false, Massage = "Not found or id not equale 0  " });
            }


            try
            {
                if (UsersExists(entity.IdRetrail))
                {
                    context.Entry(entity).State = EntityState.Modified;
                    await context.SaveChangesAsync();
                   // repositry.SaveChange();
                    return Ok(new ResultModel<Retrailer> { Data = entity, Success = true, Massage = "successful edit" });

                }
                else
                {
                    return Ok(new ResultModel<Retrailer> { Data = entity, Success = false, Massage = "id Not found  " });

                }

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Retrailer> { Data = entity, Success = false, Massage = e.Message });

            }

        }


        public class SignUpDto
        {
            public string email { get; set; }
            public string password { get; set; }
            public RetrailerVM Retrailer { get; set; }
        }






        // POST: api/Categoriess
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost("Add")]
        public async Task<ActionResult<ResultModel<Retrailer>>> Add([FromBody] SignUpDto dto)
        {
            try
            {
                // التحقق من وجود البريد الإلكتروني
                var existingUser = await userManager.FindByEmailAsync(dto.email);
                if (existingUser != null)
                {
                    return BadRequest(new ResultModel<Retrailer>
                    {
                        Data = new Retrailer(),
                        Success = false,
                        Massage = "البريد الإلكتروني موجود مسبقًا"
                    });
                }
                // dto.wholesaler.UserId = "";

                // إنشاء مستخدم جديد
                var newUser = new User
                {
                    Fullname = dto.Retrailer.FullName, // إذا كان الاسم الكامل موجود ضمن بيانات التاجر
                    Email = dto.email,
                    UserName = dto.email,
                };

                var userCreationResult = await  userManager.CreateAsync(newUser, dto.password);
                if (!userCreationResult.Succeeded)
                {

                    return BadRequest(new ResultModel<Retrailer>
                    {
                        Data = new Retrailer(),
                        Success = false,
                        Massage = "فشل إنشاء المستخدم"
                    });

                }

                // إنشاء بيانات التاجر وربطها بالمستخدم
                var newRetrailer = new Retrailer
                {
                    Address = dto.Retrailer.Address,
                    Phone = dto.Retrailer.Phone,
                    Nametrading = dto.Retrailer.Nametrading,
                    Contracttrading = dto.Retrailer.Contracttrading,
                    infocard = dto.Retrailer.infocard,
                   // IdSector = dto.Retrailer.IdSector,
                    UserId = newUser.Id,
                };

                newRetrailer.IdRetrail = 0; // تأكيد أنه سيتم إنشاء سجل جديد
                newRetrailer.UserId = newUser.Id;

                await context.Retrailers.AddAsync(newRetrailer);
                await context.SaveChangesAsync();

                return Ok(new ResultModel<Retrailer>
                {
                    Data = newRetrailer,
                    Success = true,
                    Massage = "تم الإنشاء بنجاح"
                });
            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Retrailer>
                {
                    Data = new Retrailer(),
                    Success = false,
                    Massage = e.Message
                });
            }
        }

      

        [HttpGet("DeleteById")]
        public async Task<IActionResult> DeleteById(int id)
        {
            try
            {
                var res = await context.Retrailers.FindAsync(id);
                if (res == null)
                {
                    return Ok(new ResultModel<Retrailer> { Data = new Retrailer(), Success = false, Massage = "id Not found  " });
                }

                context.Retrailers.Remove(res);
                await context.SaveChangesAsync();
                return Ok(new ResultModel<Retrailer> { Data = res, Success = true, Massage = "successful " });

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Retrailer> { Data = new Retrailer(), Success = false, Massage = e.Message });

            }
        }

        private bool UsersExists(int id)
        {
            return context.Retrailers.Any(e => e.IdRetrail == id);
        }

    }
}



//  POST: api/Users
// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//[HttpPost("Add")]
//public async Task<ActionResult<Wholesaler>> Add(Wholesaler entity)
//{
//    try
//    {
//        entity.IdWho = 0;
//        await _context.Wholesalers.AddAsync(entity);
//        await _context.SaveChangesAsync();

//        return Ok(new ResultModel<Wholesaler> { Data = entity, Success = true, Massage = "successful " });
//    }
//    catch (Exception e)
//    {
//        return Ok(new ResultModel<Wholesaler> { Data = new Wholesaler(), Success = false, Massage = e.Message });

//    }
//}