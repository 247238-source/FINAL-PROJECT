using CafeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CafeManagementSystem.Services
{
    public class CafeService
    {
        public List<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
        public List<Order> Orders { get; set; } = new List<Order>();
        public List<Order> OrderHistory { get; set; } = new List<Order>();


        public string CurrentRole { get; private set; } = "Manager";
        public event Action? OnRoleChanged;

        public CafeService()
        {
            MenuItems.Add(new MenuItem { Id = 1, Name = "Espresso", Price = 3.50m, Category = "Coffee" });
            MenuItems.Add(new MenuItem { Id = 2, Name = "Croissant", Price = 4.00m, Category = "Bakery" });
            MenuItems.Add(new MenuItem { Id = 3, Name = "Iced Latte", Price = 4.50m, Category = "Coffee" });
            MenuItems.Add(new MenuItem { Id = 4, Name = "Matcha", Price = 5.00m, Category = "Tea" });
        }

        public void PlaceOrder(Order newOrder)
        {
            newOrder.Id = Orders.Count + 1;
            Orders.Add(newOrder);
        }

        public void SwitchRole(string newRole)
        {
            CurrentRole = newRole;

            if (OnRoleChanged != null)
            {
                OnRoleChanged.Invoke();
            }
        }

        
        public bool IsDarkMode { get; private set; } = false;
        public event Action? OnThemeChanged;

        public void ToggleGlobalTheme()
        {
            IsDarkMode = !IsDarkMode;

            if (OnThemeChanged != null)
            {
                OnThemeChanged.Invoke();
            }
        }
    }
}