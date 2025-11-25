
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;

namespace SOOQ2025.Repository.Implemention
{
    public class UserRepositry : GenericRepositry<User>, IUserRepositry

    {
        public UserRepositry(SOOQ2025Context context) : base(context)
        {
        }
    }
}



