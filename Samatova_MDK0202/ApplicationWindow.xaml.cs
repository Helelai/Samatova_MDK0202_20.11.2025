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
    /// Логика взаимодействия для ApplicationWindow.xaml
    /// </summary>
    public partial class ApplicationWindow : Window
    {
        MDK0202_SamatovaEntities db = new MDK0202_SamatovaEntities();
        Worker localWorker;
        int localApplicationId;
        Partner_Application application;
        bool IsEdit = false;
        public ApplicationWindow(Worker worker)
        {
            InitializeComponent();
            localWorker = worker;

            InitializeComboBoxes();
        }

        public ApplicationWindow(Worker worker, int applicationId)
        {
            InitializeComponent();
            localWorker = worker;
            localApplicationId = applicationId;
            application = db.Partner_Application.FirstOrDefault(a => a.Код == localApplicationId);
            IsEdit = true;
            InitializeComboBoxes();
            productQuantityTB.IsEnabled = false;
            ProductCB.IsEnabled = false;
            addProductB.IsEnabled = false;
            saleTB.Text = application.Скидка.ToString();
            sumL.Content = application.Стоимость;
            creatingTimeTB.Text = application.Срок_изготовления.ToString();

            createApplicationB.Content = "Редактировать";

            foreach (Partner_products_request_ product in db.Partner_products_request_)
            {
                if (product.Заявка == localApplicationId)
                {
                    productsLB.Items.Add(product);
                }
            }
        }

        // Инициализация всех полей
        public void InitializeComboBoxes()
        {
            foreach (Partners_ partner in db.Partners_)
            {
                partnerCB.Items.Add(partner);
            }

            if (IsEdit)
            {
                Partners_ partner = db.Partners_.FirstOrDefault(p => p.Код == application.Партнер);
                partnerCB.SelectedItem = partner;
            }

            foreach (Worker worker in db.Worker)
            {
                ManagerCB.Items.Add(worker);
            }

            ManagerCB.SelectedItem = localWorker;

            if (IsEdit)
            {
                Worker worker = db.Worker.FirstOrDefault(w => w.Код == application.Сотрудник);
                ManagerCB.SelectedItem = worker;
            }

            foreach (Application_status status in db.Application_status)
            {
                statusCB.Items.Add(status);
            }

            if (IsEdit)
            {
                Application_status status = db.Application_status.FirstOrDefault(s => s.Код == application.Статус);
                statusCB.SelectedItem = status;
            }

            foreach (Delivery_type delivery in db.Delivery_type)
            {
                deliveryTypeCB.Items.Add(delivery);
            }

            if (IsEdit)
            {
                Delivery_type deliveryType = db.Delivery_type.FirstOrDefault(d => d.Код == application.Тип_доставки);
                deliveryTypeCB.SelectedItem = deliveryType;
            }

            foreach (Products_ product in db.Products_)
            {
                ProductCB.Items.Add(product);
            }

        }

        private void addB_Click(object sender, RoutedEventArgs e)
        {

            if (partnerCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите партнера из списка.");
                return;
            }

            if (statusCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус заявки из списка.");
                return;
            }

            if (deliveryTypeCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип доставки из списка.");
                return;
            }

            if (productsLB.Items.Count <= 0)
            {
                MessageBox.Show("Добавьте хотя бы один продукт из списка.");
                return;
            }

            if (IsEdit)
            {
                application.Партнер = (partnerCB.SelectedItem as Partners_).Код;
                application.Статус = (statusCB.SelectedItem as Application_status).Код;
                application.Сотрудник = (ManagerCB.SelectedItem as Worker).Код;
                application.Тип_доставки = (deliveryTypeCB.SelectedItem as Delivery_type).Код;
                application.Скидка = Convert.ToInt32(saleTB.Text);
                int sale = Convert.ToInt32(saleTB.Text);

                double sum = 0;

                foreach (Partner_products_request_ productString in productsLB.Items)
                {
                    Products_ product = db.Products_.FirstOrDefault(p => p.Код == productString.Продукция);
                    double price = product.Минимальная_стоимость_для_партнера ?? 0;
                    double quantity = productString.Количество_продукции ?? 0;

                    double temp_price = price * quantity;
                    sum += temp_price;
                }

                sum = sum - ((sum / 100) * sale);
                sumL.Content = Math.Round(sum, 2);

                application.Стоимость = Math.Round(sum, 2);
                db.SaveChanges();

                MessageBox.Show("Заявка успешно отредактирована!");

                try
                {

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Возникла ошибка при редактировании заявки. Проверьте заполненность всех данных и повторите попытку.\n{ex.Message}");
                }
            }
            else
            {
                try
                {
                    Partners_ partnerFromCB = partnerCB.SelectedItem as Partners_;
                    Partners_ selectedPartner = db.Partners_.FirstOrDefault(p => p.Код == partnerFromCB.Код);
                    Application_status selectedStatus = statusCB.SelectedItem as Application_status;
                    Application_status status = db.Application_status.FirstOrDefault(s => s.Код == selectedStatus.Код);
                    Worker worker = db.Worker.FirstOrDefault(w => w.Код == localWorker.Код);
                    Delivery_type selectedDelivery = deliveryTypeCB.SelectedItem as Delivery_type;
                    Delivery_type delivery = db.Delivery_type.FirstOrDefault(s => s.Код == selectedDelivery.Код);
                    int creatingTime = Convert.ToInt32(creatingTimeTB.Text);
                    int sale = Convert.ToInt32(saleTB.Text);

                    double sum = 0;

                    foreach (string productString in productsLB.Items)
                    {
                        string[] splitted = productString.Split('|');

                        string[] splittedPrice = splitted[1].Split(' ');
                        double price = Convert.ToDouble(splittedPrice[0]);
                        string[] splittedQuantity = splitted[2].Split(' ');
                        double quantity = Convert.ToInt32(splittedQuantity[0]);

                        double temp_price = price * quantity;
                        sum += temp_price;
                    }

                    sum = sum - ((sum / 100) * sale);
                    sumL.Content = Math.Round(sum, 2);

                    Partner_Application applicationForMaking = new Partner_Application
                    {
                        Стоимость = Math.Round(sum, 2),
                        Дата_оформления = DateTime.Now,
                        Партнер = selectedPartner.Код,
                        Срок_изготовления = creatingTime,
                        Статус = selectedStatus.Код,
                        Скидка = sale,
                        Тип_доставки = delivery.Код,
                        Сотрудник = worker.Код
                    };

                    db.Partner_Application.Add(applicationForMaking);
                    db.SaveChanges();

                    int applicationCode = Convert.ToInt32(db.Partner_Application.Count());

                    foreach (string productString in productsLB.Items)
                    {
                        string[] splitted = productString.Split('|');
                        string[] splittedPrice = splitted[1].Split(' ');
                        double price = Convert.ToDouble(splittedPrice[0]);
                        string[] splittedQuantity = splitted[2].Split(' ');
                        int quantity = Convert.ToInt32(splittedQuantity[0]);
                        string productName = splitted[0];

                        Products_ product = db.Products_.FirstOrDefault(p => p.Наименование_продукции == productName);

                        Partner_products_request_ application_Product = new Partner_products_request_
                        {
                            Заявка = applicationCode,
                            Продукция = product.Код,
                            Количество_продукции = quantity
                        };

                        db.Partner_products_request_.Add(application_Product);
                        db.SaveChanges();
                    }
                    MessageBox.Show("Заявка успешно отправлена!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Возникла ошибка при формировании заявки. Проверьте заполненность всех данных и повторите попытку.");
                }
            }

        }

        private void addProductB_Click(object sender, RoutedEventArgs e)
        {
            if (ProductCB.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар для добавления в заявку на производство.");
                return;
            }

            try
            {
                Products_ productFromCB = ProductCB.SelectedItem as Products_;
                Products_ selectedProduct = db.Products_.FirstOrDefault(p => p.Код == productFromCB.Код);
                int quantity = Convert.ToInt32(productQuantityTB.Text);
                productsLB.Items.Add($"{selectedProduct.Наименование_продукции}|{selectedProduct.Минимальная_стоимость_для_партнера} руб.|{quantity} шт.");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Возникла ошибка при добавлении товара. \n" + ex.Message);
            }
        }

        private void returnB_Click(object sender, RoutedEventArgs e)
        {
            ManagerWindow managerWindow = new ManagerWindow(localWorker);
            this.Close();
            managerWindow.Show();
        }
    }
}
