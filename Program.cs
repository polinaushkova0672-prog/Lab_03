using System;
using System.Linq;
using System.Collections.Generic;

namespace Lab_02
{
  public class Program
  {
    static void Main(string[] args)
    {
      CargoCompany company = CargoCompany.Source;
      InitializeTestData(company);

      int i1 = 1;
      while (i1 != 0)
      {
        i1 = ShowMenu("Главное меню: ", new string[] {
          "Клиенты",
          "Заказы",
          "Тарифы",
          "Отчеты"
        });

        switch (i1)
        {
          case 1: ShowClientMenu(company); break;
          case 2: ShowOrderMenu(company); break;
          case 3: ShowTariffMenu(company); break;
          case 4: ShowReportMenu(company); break;
        }
      }
    }

    static void InitializeTestData(CargoCompany company)
    {
      company.AddClient("Коля");
      company.AddClient("Оля");
      company.AddClient("Святослав");
      company.AddClient("Иван", true); // Работник

      AddTestOrders(company);
    }

    static void AddTestOrders(CargoCompany company)
    {
      company.AddOrder("Коля", 25);
      company.AddOrder("Коля", 176);
      company.AddOrder("Оля", 80);
      company.AddOrder("Святослав", 500);
      company.AddOrder("Иван", 15);
    }

    static void ShowClientMenu(CargoCompany company)
    {
      int i2 = 1;
      while (i2 != 0)
      {
        i2 = ShowMenu("Меню клиентов: ", new string[] {
          "Список клиентов",
          "Найти клиента",
          "Добавить клиента",
          "Изменить тип клиента", // НОВЫЙ ПУНКТ
          "Заказы клиента"
        });

        switch (i2)
        {
          case 1:
            Console.WriteLine("\n--- Список клиентов ---");
            foreach (Client c in company.GetClients())
              Console.WriteLine($"{c.Name}: {c.Type} (скидка {c.GetDiscountPercent()}%), потрачено: {c.TotalSpent:F2} руб.");
            break;
          case 2:
            Console.Write("Введите имя клиента: ");
            string name = Console.ReadLine().Trim();
            Client client = company.GetClientByName(name);
            if (client != null)
              Console.WriteLine($"Найден: {client.Name}, Тип: {client.Type}, Скидка: {client.GetDiscountPercent()}%, Потрачено: {client.TotalSpent:F2} руб.");
            else
              Console.WriteLine("Клиент не найден");
            break;
          case 3:
            Console.Write("Введите имя нового клиента: ");
            string newName = Console.ReadLine().Trim();
            try
            {
              if (String.IsNullOrEmpty(newName))
              {
                Console.WriteLine("Имя клиента не может быть пустым!");
                break;
              }
              company.AddClient(newName);
              Console.WriteLine($"Клиент '{newName}' добавлен");
            }
            catch (Exception e) { Console.WriteLine("Ошибка: " + e.Message); }
            break;
          case 4: // НОВЫЙ ПУНКТ - Изменить тип клиента
            ChangeClientTypeMenu(company);
            break;
          case 5:
            Console.Write("Введите имя клиента: ");
            string clientName = Console.ReadLine().Trim();
            var clientOrders = company.GetClientOrders(clientName);
            if (clientOrders.Any())
            {
              Console.WriteLine($"\n--- Заказы клиента {clientName} ---");
              foreach (var order in clientOrders)
              {
                Console.WriteLine($"Заказ {order.Num}: {order.T.Name} ({order.Count}т) = {order.FinalPrice:F2} руб.");
              }
              Console.WriteLine($"Всего: {company.GetClientTotal(clientName):F2} руб.");
            }
            else
              Console.WriteLine("Заказы не найдены");
            break;
        }
      }
    }

    // НОВЫЙ МЕТОД - меню изменения типа клиента
    static void ChangeClientTypeMenu(CargoCompany company)
    {
      Console.Write("Введите имя клиента: ");
      string clientName = Console.ReadLine().Trim();

      Client client = company.GetClientByName(clientName);
      if (client == null)
      {
        Console.WriteLine("Клиент не найден");
        return;
      }

      Console.WriteLine($"\nТекущий тип клиента {clientName}: {client.Type} (скидка {client.GetDiscountPercent()}%)");
      Console.WriteLine("Выберите новый тип клиента:");

      string[] clientTypes = Enum.GetNames(typeof(ClientType));
      int choice = ShowMenu("Типы клиентов: ", clientTypes);

      if (choice > 0 && choice <= clientTypes.Length)
      {
        ClientType newType = (ClientType)(choice - 1);
        try
        {
          company.ChangeClientType(clientName, newType);
          Console.WriteLine($"Тип клиента '{clientName}' изменен на {newType} (скидка {client.GetDiscountPercent()}%)");
        }
        catch (Exception e)
        {
          Console.WriteLine("Ошибка: " + e.Message);
        }
      }
    }

    // Остальные методы без изменений...
    static void ShowOrderMenu(CargoCompany company)
    {
      int i3 = 1;
      while (i3 != 0)
      {
        i3 = ShowMenu("Меню заказов: ", new string[] {
          "Все заказы",
          "Создать заказ"
        });

        switch (i3)
        {
          case 1:
            Console.WriteLine("\n--- Все заказы ---");
            var allOrders = company.GetOrders();
            if (!allOrders.Any())
            {
              Console.WriteLine("Заказов нет");
              break;
            }

            foreach (Order o in allOrders)
            {
              Console.WriteLine($"{o.Num}. {o.Client.Name}: {o.T.Name} ({o.Count}т), скидка {o.Client.GetDiscountPercent()}% = {o.FinalPrice:F2} руб.");
            }
            Console.WriteLine($"\nОбщая сумма: {company.GetOrdersSum():F2} руб.");
            break;
          case 2:
            CreateOrder(company);
            break;
        }
      }
    }

    static void ShowTariffMenu(CargoCompany company)
    {
      int i4 = 1;
      while (i4 != 0)
      {
        i4 = ShowMenu("Меню тарифов: ", new string[] {
          "Все тарифы"
        });

        switch (i4)
        {
          case 1:
            Console.WriteLine("\n--- Тарифы по весу заказа ---");
            foreach (Tariff t in company.GetTariffs())
            {
              Console.WriteLine($"{t.Name}: {t.Price} руб/т ({t.GetWeightRange()})");
            }
            break;
        }
      }
    }

    static void ShowReportMenu(CargoCompany company)
    {
      int i5 = 1;
      while (i5 != 0)
      {
        i5 = ShowMenu("Отчеты: ", new string[] {
          "Общая статистика",
          "Статистика по клиентам",
          "Популярность тарифов"
        });

        switch (i5)
        {
          case 1:
            Console.WriteLine("\n--- Общая статистика ---");
            Console.WriteLine($"Всего клиентов: {company.GetClients().Count}");
            Console.WriteLine($"Всего заказов: {company.GetOrders().Count}");
            Console.WriteLine($"Общая выручка: {company.GetOrdersSum():F2} руб.");

            var clientTypes = company.GetClients()
              .GroupBy(c => c.Type)
              .Select(g => new { Type = g.Key, Count = g.Count() });

            Console.WriteLine("\nТипы клиентов:");
            foreach (var type in clientTypes)
              Console.WriteLine($"  {type.Type}: {type.Count} клиентов");
            break;
          case 2:
            Console.WriteLine("\n--- Статистика по клиентам ---");
            var clients = company.GetClients().OrderByDescending(c => c.TotalSpent).ToList();
            foreach (Client c in clients)
            {
              double total = company.GetClientTotal(c.Name);
              int orderCount = company.GetClientOrders(c.Name).Count;
              Console.WriteLine($"{c.Name}: {c.Type} (скидка {c.GetDiscountPercent()}%), Заказов: {orderCount}, Сумма: {total:F2} руб.");
            }
            break;
          case 3:
            Console.WriteLine("\n--- Популярность тарифов ---");
            var tariffUsage = company.GetOrders()
              .GroupBy(o => o.T.Name)
              .Select(g => new { Name = g.Key, Count = g.Count() })
              .OrderByDescending(x => x.Count);

            foreach (var usage in tariffUsage)
            {
              Console.WriteLine($"{usage.Name}: {usage.Count} заказов");
            }
            break;
        }
      }
    }

    static void CreateOrder(CargoCompany company)
    {
      Console.WriteLine("\n--- Создание заказа ---");

      Console.Write("Введите имя клиента: ");
      string clientName = Console.ReadLine().Trim();
      if (!company.IsClientExist(clientName))
      {
        Console.WriteLine("Клиент не найден");
        return;
      }

      Console.Write("Введите вес груза (тонн): ");
      if (!double.TryParse(Console.ReadLine(), out double weight) || weight <= 0)
      {
        Console.WriteLine("Неверный вес");
        return;
      }

      try
      {
        company.AddOrder(clientName, weight);
      }
      catch (Exception e)
      {
        Console.WriteLine("Ошибка: " + e.Message);
      }
    }

    static int ShowMenu(string MenuName, string[] MenuItems)
    {
      int result = 0;
      bool isValid = false;

      while (!isValid)
      {
        Console.WriteLine();
        Console.WriteLine(MenuName);
        for (int i = 0; i < MenuItems.Length; i++)
          Console.WriteLine($"{i + 1} - {MenuItems[i]}");
        Console.WriteLine("0 - Назад");

        char ch = Console.ReadKey().KeyChar;
        if (char.IsDigit(ch))
        {
          int choice = ch - '0';
          if (choice >= 0 && choice <= MenuItems.Length)
          {
            isValid = true;
            result = choice;
          }
        }

        if (!isValid)
          Console.WriteLine("\nНеверный выбор!");
      }

      Console.WriteLine();
      return result;
    }
  }
}