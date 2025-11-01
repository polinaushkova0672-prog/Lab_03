using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
  public class Order
  {
    public static readonly int MaxCount = 1000000;

    static int OrderID = 0;

    int num;
    DateTime dt;
    Tariff t;
    double count;
    Client client;
    private IPriceStrategy priceStrategy;
    private double finalPrice;

    public int Num { get => num; }
    public DateTime Dt { get => dt; }
    public Tariff T { get => t; set => t = value; }
    public double Count
    {
      get => count;
      set
      {
        if (value <= 0.0)
          throw new Exception("Количество перевозимого груза должно быть положительным числом!");
        if (value > MaxCount)
          throw new Exception($"Количество перевозимого груза не может превышать {MaxCount}");

        count = value;
      }
    }

    public Client Client { get => client; set => client = value; }
    public double FinalPrice { get => finalPrice; }

    public Order(Client client, Tariff orderTariff, double orderCount)
    {
      this.dt = DateTime.Now;
      T = orderTariff;
      Count = orderCount;
      Client = client;
      num = ++OrderID;
      priceStrategy = new BaseStrategy();

      finalPrice = Calculate();
    }

    public double Calculate()
    {
      return priceStrategy.Calculate(this);
    }
  }
}