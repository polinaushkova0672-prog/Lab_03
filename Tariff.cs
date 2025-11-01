using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
  public class Tariff
  {
    static int TariffID = 0;
    string name;
    int num;
    double price;
    double minWeight;
    double maxWeight;

    public string Name { get => name; }
    public double Price { get => price; }
    public int Num { get => num; }
    public double MinWeight { get => minWeight; }
    public double MaxWeight { get => maxWeight; }

    public Tariff(string TariffName, double TariffPrice, double minWeight = 0, double maxWeight = double.MaxValue)
    {
      if (String.IsNullOrEmpty(TariffName))
        throw new Exception("Наименование тарифа не может быть пустым!");
      name = TariffName;

      if (TariffPrice <= 0.0)
        throw new Exception("Стоимость тарифа должна быть положительной!");
      price = TariffPrice;

      this.minWeight = minWeight;
      this.maxWeight = maxWeight;

      num = ++TariffID;
    }

    public bool CanApply(double weight)
    {
      return weight >= minWeight && weight <= maxWeight;
    }

    public double CalculatePrice(double weight, double discountPercent = 0)
    {
      double basePrice = price * weight;
      return basePrice * (1 - discountPercent / 100);
    }

    public string GetWeightRange()
    {
      if (maxWeight == double.MaxValue)
        return $"от {minWeight} т";
      else if (minWeight == 0)
        return $"до {maxWeight} т";
      else
        return $"{minWeight}-{maxWeight} т";
    }
  }
}