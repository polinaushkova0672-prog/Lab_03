using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
  public class CargoCompany
  {
    List<Client> clients = new List<Client>();
    List<Tariff> tariffs = new List<Tariff>();
    List<Order> orders = new List<Order>();
    private static CargoCompany source = null;

    public static CargoCompany Source
    {
      get
      {
        if (source == null)
          source = new CargoCompany();

        return source;
      }
    }

    private CargoCompany()
    {
      InitializeTariffs();
    }

    private void InitializeTariffs()
    {
      AddTariff(new Tariff("Эконом", 1500, 0, 10));
      AddTariff(new Tariff("Стандарт", 1200, 10, 50));
      AddTariff(new Tariff("Бизнес", 1000, 50, 200));
      AddTariff(new Tariff("Премиум", 800, 200, double.MaxValue));
    }

    public void AddClient(string ClientName, bool isEmployee = false)
    {
      foreach (Client client in clients)
        if (client.Name == ClientName)
          throw new Exception("Клиент с таким именем уже существует");
      Client c = new Client(ClientName, isEmployee);
      clients.Add(c);
    }

    // Метод для изменения типа клиента
    public void ChangeClientType(string clientName, ClientType newType)
    {
      Client client = GetClientByName(clientName);
      if (client == null)
        throw new Exception("Клиент не найден");

      client.SetClientTypeManually(newType);
    }

    public bool IsClientExist(string ClientName)
    {
      foreach (Client c in clients)
        if (c.Name == ClientName) return true;
      return false;
    }

    public List<Client> GetClients()
    {
      return clients;
    }

    public void AddTariff(Tariff tariff)
    {
      tariffs.Add(tariff);
    }

    public Tariff SelectTariffByWeight(double weight)
    {
      return tariffs.FirstOrDefault(t => t.CanApply(weight));
    }

    public List<Tariff> GetTariffs()
    {
      return tariffs.OrderBy(t => t.MinWeight).ToList();
    }

    public Client GetClientByName(string name)
    {
      return clients.FirstOrDefault(t => t.Name == name);
    }

    public void AddOrder(string ClientName, double weight)
    {
      Client client = GetClientByName(ClientName);
      if (client == null)
      {
        Console.WriteLine($"Клиент с именем \"{ClientName}\" не найден, заказ не создан.");
        return;
      }

      Tariff selectedTariff = SelectTariffByWeight(weight);
      if (selectedTariff == null)
      {
        Console.WriteLine($"Не найден подходящий тариф для веса {weight} тонн");
        return;
      }

      try
      {
        Order o = new Order(client, selectedTariff, weight);
        orders.Add(o);

        client.TotalSpent += o.FinalPrice;

        // Автоматически обновляем тип клиента, только если он не был установлен вручную как "Работник"
        if (client.Type != ClientType.Работник)
        {
          ClientType oldType = client.Type;
          client.UpdateClientType();

          if (oldType != client.Type)
          {
            Console.WriteLine($"Тип клиента \"{client.Name}\" автоматически изменен на {client.Type} (скидка {client.GetDiscountPercent()}%)");
          }
        }

        Console.WriteLine($"\nЗаказ создан!");
        Console.WriteLine($"Тариф: {selectedTariff.Name}");
        Console.WriteLine($"Вес: {weight} тонн");
        Console.WriteLine($"Цена за тонну: {selectedTariff.Price} руб.");
        Console.WriteLine($"Скидка клиента: {client.GetDiscountPercent()}%");
        Console.WriteLine($"Итоговая сумма: {o.FinalPrice:F2} руб.");
      }
      catch (Exception e)
      {
        Console.WriteLine("Ошибка при создании заказа: " + e.Message);
      }
    }

    public List<Order> GetOrders()
    {
      return orders;
    }

    public double GetOrdersSum()
    {
      return orders.Sum(order => order.FinalPrice);
    }

    public List<Order> GetClientOrders(string clientName)
    {
      return orders.Where(o => o.Client.Name == clientName).ToList();
    }

    public double GetClientTotal(string clientName)
    {
      return GetClientOrders(clientName).Sum(o => o.FinalPrice);
    }
  }
}