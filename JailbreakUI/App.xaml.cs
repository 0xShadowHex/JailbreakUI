using System;
using System.Windows;

namespace JailbreakUI
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Ensure the .ipas directory exists
            var ipasPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".ipas");
            if (!System.IO.Directory.Exists(ipasPath))
            {
                System.IO.Directory.CreateDirectory(ipasPath);
            }
        }
    }
}

