using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Media.Media3D;
using System.Windows.Shapes;

namespace Samatova_MDK0202
{
    /// <summary>
    /// Логика взаимодействия для ManagerWindow.xaml
    /// </summary>
    public partial class ManagerWindow : Window
    {
        MDK0202_SamatovaEntities db = new MDK0202_SamatovaEntities();
        Worker localWorker;
        public List<PartnerApplicationView> applicationViews { get; set; } = new List<PartnerApplicationView>();

        public ManagerWindow(Worker worker)
        {
            InitializeComponent();
            localWorker = worker;
            FIOL.Content = $"{worker.Фамилия} {worker.Имя} {worker.Отчество}";
            InitializeApplicationLB();
            InitializePartnersLB();
        }

        private void logoutB_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            this.Close();
            mainWindow.Show();
        }

        private void makeApplicationB_Click(object sender, RoutedEventArgs e)
        {
            ApplicationWindow applicationWindow = new ApplicationWindow(localWorker);
            this.Close();
            applicationWindow.Show();
        }

        public void InitializeApplicationLB()
        {
            foreach (Partner_Application application in db.Partner_Application)
            {
                Partners_ partner = db.Partners_.FirstOrDefault(p => p.Код == application.Партнер);
                Partner_type_ type = db.Partner_type_.FirstOrDefault(pt => pt.Код == partner.Тип_партнера);
                // Каждую заявку из базы формируем в представление заявки
                PartnerApplicationView currentPartnerAplicationView = new PartnerApplicationView(
                    application.Код,
                    $"{type} | {partner.Наименование_партнера}",
                    $"{partner.Юридический_адрес_партнера}",
                    $"+7 {partner.Телефон_партнера}",
                    $"Рейтинг: {partner.Рейтинг}",
                    $"{application.Стоимость}"
                );
                ApplicationLB.Items.Add(currentPartnerAplicationView);
            }
        }
        
        public void InitializePartnersLB()
        {
            partnersLB.Items.Clear();
            foreach (Partners_ partner in db.Partners_)
            {
                partnersLB.Items.Add(partner);
            }
        }

        private void registerPartnerB_Click(object sender, RoutedEventArgs e)
        {
            AddPartnerWindow addPartnerWindow = new AddPartnerWindow(localWorker);
            this.Close();
            addPartnerWindow.Show();
        }

        private void changeRatingB_Click(object sender, RoutedEventArgs e)
        {
            if (partnersLB.SelectedItem != null && newRatingTB.Text.Trim() != "")
            {
                try
                {
                    Partners_ Partners_ = partnersLB.SelectedItem as Partners_;
                    if (Partners_ != null)
                    {
                        int newRating = Convert.ToInt32(newRatingTB.Text);
                        Partners_.Рейтинг = newRating;
                        db.SaveChanges();

                        MessageBox.Show("Рейтинг партнера изменен.");
                        InitializePartnersLB();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Возникла ошибка при изменении рейтинга: {ex.Message}");
                }

            }
            else
            {
                MessageBox.Show("Выберите партнера из списка и введите новый рейтинг в поле слева.");
            }
        }

        private void ApplicationLB_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            PartnerApplicationView appView = ApplicationLB.SelectedItem as PartnerApplicationView;
            int applicationId = appView.id;
            ApplicationWindow applicationWindow = new ApplicationWindow(localWorker, applicationId);
            applicationWindow.Show();
            this.Close();
        }

        private void countMaterialB_Click(object sender, RoutedEventArgs e)
        {
            CountMaterialWindow countMaterialWindow = new CountMaterialWindow(localWorker);
            countMaterialWindow.Show();
            this.Close();
        }

        private void productListB_Click(object sender, RoutedEventArgs e)
        {
            string result = "Список продукции:";

            foreach (Products_ product in db.Products_)
            {
                result += $"\n {product.ToString()}";
            }
            MessageBox.Show(result);
        }
    }
}
