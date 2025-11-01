using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
  public enum ClientType
  {
    Разовый,      // 0%
    Начинающий,   // 3% (от 250000 руб)
    Постоянный,   // 5% (от 500000 руб)  
    VIP,          // 10% (от 1000000 руб)
    Работник      // 15% (сотрудники)
  }

  public class Client
  {
    string name;
    ClientType type;
    DateTime registrationDate;
    double totalSpent;
    bool isEmployee;

    public string Name { get => name; }
    public ClientType Type { get => type; set => type = value; }
    public DateTime RegistrationDate { get => registrationDate; }
    public double TotalSpent { get => totalSpent; set => totalSpent = value; }
    public bool IsEmployee { get => isEmployee; set => isEmployee = value; }

    public Client(string ClientName, bool employee = false)
    {
      if (String.IsNullOrEmpty(ClientName))
        throw new Exception("Имя клиента не может быть пустым!");

      name = ClientName;
      registrationDate = DateTime.Now;
      totalSpent = 0;
      isEmployee = employee;
      UpdateClientType(); // Определяем начальный тип
    }

    public void UpdateClientType()
    {
      if (isEmployee)
      {
        type = ClientType.Работник;
        return;
      }

      if (totalSpent >= 1000000)
      {
        type = ClientType.VIP;
      }
      else if (totalSpent >= 500000)
      {
        type = ClientType.Постоянный;
      }
      else if (totalSpent >= 250000)
      {
        type = ClientType.Начинающий;
      }
      else
      {
        type = ClientType.Разовый;
      }
    }

    // Метод для ручного изменения типа клиента
    public void SetClientTypeManually(ClientType newType)
    {
      type = newType;
      // Если устанавливаем тип "Работник", автоматически ставим флаг
      if (newType == ClientType.Работник)
      {
        isEmployee = true;
      }
      else
      {
        isEmployee = false;
      }
    }

    public double GetDiscountPercent()
    {
      switch (type)
      {
        case ClientType.Работник: return 15;
        case ClientType.VIP: return 10;
        case ClientType.Постоянный: return 5;
        case ClientType.Начинающий: return 3;
        default: return 0;
      }
    }

  
  }
}