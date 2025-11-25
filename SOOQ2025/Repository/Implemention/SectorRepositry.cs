
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;

namespace SOOQ2025.Repository.Implemention
{
    public class SectorRepositry : GenericRepositry<Sector>, ISectorRepositry
    {
        public SectorRepositry(SOOQ2025Context context) : base(context)
        {
        }
    }
}
