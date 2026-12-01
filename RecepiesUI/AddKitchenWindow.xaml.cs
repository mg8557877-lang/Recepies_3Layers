using BLLRecepies;
using DALRecepies;
using System;
using System.Windows;
using Entities;
namespace RecepiesUI
{
    public partial class AddKitchenWindow : Window
    {
        private readonly KitchenBL _bl = new KitchenBL();

        public AddKitchenWindow()
        {
            InitializeComponent();
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Kitchen newKitchen = new Kitchen
                {
                    Name = txtKitchenName.Text
                };

                _bl.AddNew(newKitchen);
                MessageBox.Show("המטבח נוסף בהצלחה!", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}