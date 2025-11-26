using campusasset.Views;

namespace campusasset
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            // Register routes
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(ReportAssetPage), typeof(ReportAssetPage));
            Routing.RegisterRoute(nameof(ViewMyReportsPage), typeof(ViewMyReportsPage));
            Routing.RegisterRoute(nameof(AdminDashboardPage), typeof(AdminDashboardPage));
        }
    }
}
