using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using ConfuseFinder.Abstractions;
using ConfuseFinder.Services;
using ConfuseFinder.ViewModels;
using ConfuseFinder.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace ConfuseFinder
{
    public partial class App : Application
    {
        public static IServiceProvider? ServiceProvider { get; private set; }

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            var services = new ServiceCollection();

            services.AddSingleton<MainWindow>();

            services.AddTransient<ISearchService, SearchService>();
            services.AddSingleton<IFolderPickerService>(sp =>
    new FolderPickerService(() => sp.GetRequiredService<MainWindow>()));

            services.AddTransient<MainWindowViewModel>();

            ServiceProvider = services.BuildServiceProvider();

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}