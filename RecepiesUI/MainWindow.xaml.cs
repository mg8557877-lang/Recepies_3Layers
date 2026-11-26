using BLLRecepies;
using System.Windows;

using DALRecepies;
namespace RecepiesUI
{
    public partial class MainWindow : Window
    {
        private readonly KitchenBL _bl = new KitchenBL();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgKitchens.ItemsSource = null;
            dgKitchens.ItemsSource = _bl.GetAll();
        }

        private void BtnOpenAdd_Click(object sender, RoutedEventArgs e)
        {
            AddKitchenWindow addWindow = new AddKitchenWindow();
            addWindow.ShowDialog();
            LoadData();
        }
    }
}