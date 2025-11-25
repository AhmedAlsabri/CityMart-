using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;

namespace SOOQ2025.ApiController
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesApiController : ControllerBase
    {
        private readonly ICategoriesRepositry repositry;
        private readonly IWebHostEnvironment env;
        private readonly SOOQ2025Context context;
        public CategoriesApiController(ICategoriesRepositry repositry, IWebHostEnvironment env, SOOQ2025Context context)
        {
            this.context = context;
            this.repositry = repositry;
            this.env = env;
        }
        // GET: CategoriesController
        [HttpGet("GetAll")]
        public async Task<ActionResult<ResultModel<List<Categories>>>> GetAll()
        {
            try
            {
                var res =  repositry.GetAll().ToList();
                //var res =  await _context.Categoriess.Where(x=>x.Id==1).ToListAsync();

                if (res == null)
                {
                    return Ok(new ResultModel<List<Categories>> { Data = new List<Categories>(), Success = true, Massage = "successful " });
                }
                return Ok(new ResultModel<List<Categories>> { Data = res, Success = true, Massage = "successful " });

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<List<Categories>> { Data = new List<Categories>(), Success = false, Massage = e.Message });

            }

        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<Categories>> GetById(int id)
        {
            try
            {
                var Categoriess =  repositry.GetById(id);

                if (Categoriess == null)
                {
                    return Ok(new ResultModel<Categories> { Data = new Categories(), Success = false, Massage = "Not found or id is not correct  " });
                }
                return Ok(new ResultModel<Categories> { Data = Categoriess, Success = true, Massage = "successful " });


            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Categories> { Data = new Categories(), Success = false, Massage = e.Message });

            }

        }

        [HttpPost("Edit/{id}")]
        public async Task<IActionResult> Edit([FromBody] Categories entity, int id)
        {
            try
            {
                var category = await context.Categoriess.FindAsync(id);
                if (category == null)
                {
                    return NotFound(new ResultModel<Categories> { Data = null, Success = false, Massage = "Category not found" });
                }

                // تحديث البيانات المستقبلة فقط
                category.name = entity.name;  // تحديث الاسم فقط
                category.idsections = entity.idsections;
                category.catImage = entity.catImage;

                context.Entry(category).State = EntityState.Modified;
                await context.SaveChangesAsync();

                return Ok(new ResultModel<Categories> { Data = category, Success = true, Massage = "Successful edit" });
            }
            catch (Exception e)
            {
                return StatusCode(500, new ResultModel<Categories> { Data = null, Success = false, Massage = e.Message });
            }
        }






        //[HttpPost("Edit/{id}")]
        //public async Task<IActionResult> Edit(Categories entity,int id)
        //{
        //    if (entity.Idcategories != 0)
        //    {
        //        return Ok(new ResultModel<Categories> { Data = entity, Success = false, Massage = "Not found or id not equale 0  " });
        //    }


        //    try
        //    {
        //        if (context.Categoriess.Any(e => e.Idcategories==id))
        //        {
        //            context.Entry(entity).State = EntityState.Modified;
        //           // context.Categoriess.Remove();
        //            await context.SaveChangesAsync();
        //           // repositry.SaveChange();
        //            return Ok(new ResultModel<Categories> { Data = entity, Success = true, Massage = "successful edit" });

        //        }
        //        else
        //        {
        //            return Ok(new ResultModel<Categories> { Data = entity, Success = false, Massage = "id Not found  " });

        //        }

        //    }
        //    catch (Exception e)
        //    {
        //        return Ok(new ResultModel<Categories> { Data = entity, Success = false, Massage = e.Message });

        //    }

        //}

        // POST: api/Categoriess
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost("Add")]
        public async Task<ActionResult<Categories>> Add([FromForm] string entity, IFormFile imgFile)
        {
            try
            {
                // تحويل JSON string إلى كائن Product
                var product = JsonConvert.DeserializeObject<Categories>(entity);

                var finalName = "";
                if (imgFile != null && imgFile.Length > 0)
                {
                    var folderName = Path.Combine(env.WebRootPath, "images");
                    if (!Directory.Exists(folderName))
                    {
                        Directory.CreateDirectory(folderName);
                    }
                    var ext = Path.GetExtension(imgFile.FileName);
                    var uqName = DateTime.Now.ToString("yyyyMMddhhmmssfff");

                    var imgName = Path.Combine(folderName, $"{uqName}{ext}");

                    using (FileStream str = new FileStream(imgName, FileMode.Create))
                    {
                        imgFile.CopyTo(str);
                    }

                    finalName = Path.Combine("images", $"{uqName}{ext}");
                }

                if (!string.IsNullOrEmpty(finalName))
                {
                    product.catImage = finalName;
                }

                product.Idcategories = 0;
                repositry.Add(product);
                repositry.SaveChange();

                return Ok(new ResultModel<Categories> { Data = product, Success = true, Massage = "successful " });
            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Categories> { Data = new Categories(), Success = false, Massage = e.Message });
            }
        }

        [HttpPost("DeleteById/{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            try
            {
                var res = await context.Categoriess.FindAsync(id);
                if (res == null)
                {
                    return Ok(new ResultModel<Categories> { Data = new Categories(), Success = false, Massage = "id Not found  " });
                }

                context.Categoriess.Remove(res);
                await context.SaveChangesAsync();
                return Ok(new ResultModel<Categories> { Data = res, Success = true, Massage = "successful " });

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Categories> { Data = new Categories(), Success = false, Massage = e.Message });

            }
        }


        //[HttpPost("DeleteById/{id}")]
        //public async Task<IActionResult> DeleteById(int id)
        //{
        //    try
        //    {
        //        var Categoriess =  repositry.GetById(id);
        //        if (Categoriess == null)
        //        {
        //            return Ok(new ResultModel<Categories> { Data = new Categories(), Success = false, Massage = "id Not found  " });
        //        }

        //        repositry.Delete(Categoriess);
        //         repositry.SaveChange();
        //        return Ok(new ResultModel<Categories> { Data = Categoriess, Success = true, Massage = "successful " });

        //    }
        //    catch (Exception e)
        //    {
        //        return Ok(new ResultModel<Categories> { Data = new Categories(), Success = false, Massage = e.Message });

        //    }
        //}

        private bool EntityExists(int id)
        {
            return context.Categoriess.Any(e => e.Idcategories == id);
        }
    }
}
