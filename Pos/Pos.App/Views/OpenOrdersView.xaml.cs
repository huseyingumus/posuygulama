using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Pos.Application.DTOs; // OrderListItemDto
using Pos.Domain.Enums;     // OrderType, OrderStatus (sende farklı namespace olabilir)

namespace Pos.App.ViewModels
{
    public class OpenOrdersViewModel : ObservableObject
    {
        public ObservableCollection<OrderListItemDto> Orders { get; } = new();

        public IAsyncRelayCommand LoadCommand { get; }

        public OpenOrdersViewModel()
        {
            LoadCommand = new AsyncRelayCommand(LoadAsync);
        }

        private async Task LoadAsync()
        {
            await Task.Delay(10);

            Orders.Clear();

            // ✅ Hata mesajındaki imzaya göre:
            // OrderListItemDto(Guid id, long orderNo, OrderType type, OrderStatus status, decimal total, string? areaName, string? tableName, DateTime createdAt)

            Orders.Add(new OrderListItemDto(
                Guid.NewGuid(), 1001,
                OrderType.Table, OrderStatus.Open,
                340m, "Salon", "Masa 3",
                DateTime.Now.AddMinutes(-10)));

            Orders.Add(new OrderListItemDto(
                Guid.NewGuid(), 1002,
                OrderType.Table, OrderStatus.Preparing,
                560m, "Bahçe", "Masa 7",
                DateTime.Now.AddMinutes(-25)));
        }
    }
}
