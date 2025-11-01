using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
  public interface IPriceStrategy
  {
    double Calculate(Order order);
  }
}