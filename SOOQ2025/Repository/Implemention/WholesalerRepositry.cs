
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;
using SOOQ2025.ViewModel;

namespace SOOQ2025.Repository.Implemention
{
    public class WholesalerRepositry : GenericRepositry<Wholesaler>, IWholesalerRepositry
    {
        public WholesalerRepositry(SOOQ2025Context context) : base(context)
        {
        }

        //public void Add(User users)
        //{
        //    throw new NotImplementedException();
        //}

        //public object Delete(WholesalerVM obj)
        //{
        //    throw new NotImplementedException();
        //}

        //public object Update(WholesalerVM obj)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
