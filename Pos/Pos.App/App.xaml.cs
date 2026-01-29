using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Pos.App.Services;
using Pos.App.ViewModels;
using Pos.App.Views;
using System;
using System.Net.Http;
using System.Windows;

namespace Pos.App;

public partial class App : System.Windows.Application
{
    private readonly IHost _host;

    public App()
    {
        _host = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                services.AddSingleton(new HttpClient { BaseAddress = new Uri("https://localhost:5001/") });
                services.AddSingleton<ApiClient>();

                // Navigation
                services.AddSingleton<NavigationService>();

                // ✅ VIEWMODELS (EKLE!)
                services.AddSingleton<ShellViewModel>();
                services.AddTransient<SaleViewModel>();
                services.AddTransient<OpenOrdersViewModel>();
                services.AddTransient<CartPanelViewModel>();
                services.AddTransient<CategoriesPanelViewModel>();

                // VIEWS
                services.AddSingleton<ShellView>();
                services.AddTransient<SaleView>();
                services.AddTransient<OpenOrdersView>();
                services.AddTransient<CartPanelView>();
                services.AddTransient<CategoriesPanelView>();
            })
            .Build();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _host.Start();

        var shell = _host.Services.GetRequiredService<ShellView>();

        // ✅ DataContext = ShellViewModel
        shell.DataContext = _host.Services.GetRequiredService<ShellViewModel>();

        shell.Show();

        // ✅ ilk sayfayı aç (yoksa her panel null kalır)
        var vm = (ShellViewModel)shell.DataContext;
        vm.GoSaleCommand.Execute(null);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host.Dispose();
        base.OnExit(e);
    }
}
