
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Interface;

namespace SOOQ2025.Repository.Implemention
{
    public class OrdersRepositry : GenericRepositry<Order>, IOrdersRepositry
    {
       // private readonly SOOQ2025Context context;

        public OrdersRepositry(SOOQ2025Context context) : base(context)
        {
           // this.context = context;
        }

        //public IEnumerable<Order> GetAllWithItems(string UserId)
        //{
        //    return context.Orders.Where(b => b.IdRetrail == UserId).Include(b => b.StatueOrders);
        //}

        //public IEnumerable<Order> GetItems(string IdOrder)
        //{
        //    return context.StatueOrders.Where(o => o.IdOrder == IdOrder);
        //}
    }
}
