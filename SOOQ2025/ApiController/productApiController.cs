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
    public class productApiController : ControllerBase
    {

        private readonly IProductRepositry repositry;
        private readonly IWebHostEnvironment env;
        private readonly SOOQ2025Context context;
        public productApiController(IProductRepositry repositry, IWebHostEnvironment env, SOOQ2025Context context)
        {
            this.context = context;
            this.repositry = repositry;
            this.env = env;
        }
        // GET: CategoriesController
        [HttpGet("GetAll")]
        public async Task<ActionResult<ResultModel<List<Product>>>> GetAll()
        {
            try
            {
                var res = repositry.GetAll().ToList();
                //var res =  await _context.Categoriess.Where(x=>x.Id==1).ToListAsync();

                if (res == null)
                {
                    return Ok(new ResultModel<List<Product>> { Data = new List<Product>(), Success = true, Massage = "successful " });
                }
                return Ok(new ResultModel<List<Product>> { Data = res, Success = true, Massage = "successful " });

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<List<Product>> { Data = new List<Product>(), Success = false, Massage = e.Message });

            }

        }

        [HttpPost("GetById/{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            try
            {
                var Products = repositry.GetById(id);

                if (Products == null)
                {
                    return Ok(new ResultModel<Product> { Data = new Product(), Success = false, Massage = "Not found or id is not correct  " });
                }
                return Ok(new ResultModel<Product> { Data = Products, Success = true, Massage = "successful " });


            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Product> { Data = new Product(), Success = false, Massage = e.Message });

            }

        }

         [HttpPost("Edit/{id}")]
        public async Task<IActionResult> Edit([FromBody] Product entity, int id)
        {
            try
            {
                var Producted = await context.Products.FindAsync(id);
                if (Producted == null)
                {
                    return NotFound(new ResultModel<Product> { Data = null, Success = false, Massage = "Category not found" });
                }

                // تحديث البيانات المستقبلة فقط
                Producted.IdPro = entity.IdPro;  // تحديث الاسم فقط
                Producted.Name = entity.Name;
                Producted.prodImage = entity.prodImage;  // تحديث الاسم فقط
                                               // تحديث الاسم فقط
                Producted.Descrption = entity.Descrption;
                Producted.Unite = entity.Unite;

                context.Entry(Producted).State = EntityState.Modified;
                await context.SaveChangesAsync();

                return Ok(new ResultModel<Product> { Data = Producted, Success = true, Massage = "Successful edit" });
            }
            catch (Exception e)
            {
                return StatusCode(500, new ResultModel<Product> { Data = null, Success = false, Massage = e.Message });
            }
        }


        // POST: api/Categoriess
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost("Add")]
        public async Task<ActionResult<Product>> Add([FromForm] string entity, IFormFile imgFile)
        {
            try
            {
                // تحويل JSON string إلى كائن Product
                var product = JsonConvert.DeserializeObject<Product>(entity);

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
                    product.prodImage = finalName;
                }

                product.IdPro = 0;
                repositry.Add(product);
                repositry.SaveChange();

                return Ok(new ResultModel<Product> { Data = product, Success = true, Massage = "successful " });
            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Product> { Data = new Product(), Success = false, Massage = e.Message });
            }
        }

        [HttpPost("DeleteById/{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            try
            {
                var res = await context.Products.FindAsync(id);
                if (res == null)
                {
                    return Ok(new ResultModel<Product> { Data = new Product(), Success = false, Massage = "id Not found  " });
                }

                context.Products.Remove(res);
                await context.SaveChangesAsync();
                return Ok(new ResultModel<Product> { Data = res, Success = true, Massage = "successful " });

            }
            catch (Exception e)
            {
                return Ok(new ResultModel<Product> { Data = new Product(), Success = false, Massage = e.Message });

            }
        }


        private bool EntityExists(int id)
        {
            return context.Categoriess.Any(e => e.Idcategories == id);
        }
    }
}
