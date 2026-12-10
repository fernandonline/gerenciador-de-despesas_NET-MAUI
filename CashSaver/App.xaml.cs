using CashSaver.Views;

namespace CashSaver
{
    public partial class App : Application
    {
        public App(TransactionList listPage)
        {
            InitializeComponent();

            MainPage = new NavigationPage (listPage);
        }
    }
}
