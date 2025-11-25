using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;

namespace SOOQ2025.Repository.Implemention
{
    public class CategoriesRepositry : GenericRepositry<Categories>,ICategoriesRepositry
    {
       public  CategoriesRepositry(SOOQ2025Context context) : base(context)
        {

        }
    }
   
}
