using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
  public class BaseStrategy : IPriceStrategy
  {
    public double Calculate(Order order)
    {
      return order.T.CalculatePrice(order.Count, order.Client.GetDiscountPercent());
    }
  }
}