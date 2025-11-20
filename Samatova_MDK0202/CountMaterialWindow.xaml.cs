using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Samatova_MDK0202
{
    /// <summary>
    /// Логика взаимодействия для CountMaterialWindow.xaml
    /// </summary>
    public partial class CountMaterialWindow : Window
    {
        MDK0202_SamatovaEntities db = new MDK0202_SamatovaEntities();
        Worker localWorker;
        CountMaterial countMaterial = new CountMaterial();
        public CountMaterialWindow(Worker worker)
        {
            InitializeComponent();
            localWorker = worker;
            InitizalizeProductTypes();
            InitizalizeMaterialType();
        }

        public void InitizalizeProductTypes()
        {
            foreach (Product_type_ productType in db.Product_type_)
            {
                productTypeCB.Items.Add(productType);
            }
        }

        public void InitizalizeMaterialType()
        {
            foreach (Material_type_ materialType in db.Material_type_)
            {
                materialTypeCB.Items.Add(materialType);
            }
        }

        private void returnB_Click(object sender, RoutedEventArgs e)
        {
            ManagerWindow managerWindow = new ManagerWindow(localWorker);
            managerWindow.Show();
            this.Close();
        }

        private void countB_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (productTypeCB.SelectedItem == null)
                {
                    MessageBox.Show("Выберите продукт из списка");
                    return;
                }

                int productTypeID = (productTypeCB.SelectedItem as Product_type_).Код;

                if (materialTypeCB.SelectedItem == null)
                {
                    MessageBox.Show("Выберите материал из списка");
                    return;
                }
                int materialTypeID = (materialTypeCB.SelectedItem as Material_type_).Код;

                int result = countMaterial.Count(productTypeID, materialTypeID,
                    Convert.ToInt32(neededQuantityTB.Text),
                    Convert.ToInt32(quantityTB.Text),
                    Convert.ToDouble(param1TB.Text),
                    Convert.ToDouble(param2TB.Text));

                string resultMessage = $"Потребуется {result} продукции";

                if (result == -1)
                {
                    resultMessage = $"Возникла ошибка при подсчете. Проверьте корректность данных";
                }

                MessageBox.Show(resultMessage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Возникла ошибка при выполнении расчета. Проверьте корректность заполненных данных.");
            }
        }
    }
}
