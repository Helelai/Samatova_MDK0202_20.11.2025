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
    /// Логика взаимодействия для PartnerWindow.xaml
    /// </summary>
    public partial class PartnerWindow : Window
    {
        MDK0202_SamatovaEntities db = new MDK0202_SamatovaEntities();
        Partners_ currentPartner;
        public PartnerWindow(Partners_ partner)
        {
            InitializeComponent();
            currentPartner = db.Partners_.FirstOrDefault(cp => cp.Код == partner.Код);
            CompanyL.Content = currentPartner.Наименование_партнера;
            InitializeApplications();
        }

        private void logoutB_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            this.Close();
            mainWindow.Show();
        }

        public void InitializeApplications()
        {
            ApplicationsLB.Items.Clear();
            foreach (Partner_Application application in db.Partner_Application)
            {
                if (application.Партнер == currentPartner.Код)
                {
                    ApplicationsLB.Items.Add(application);
                }

            }
        }

        private void rejectApplicationB_Click(object sender, RoutedEventArgs e)
        {
            if (ApplicationsLB.SelectedItem == null)
            {
                MessageBox.Show("Выберите заявку для отмены");
                return;
            }

            string[] splitted = ApplicationsLB.SelectedItem.ToString().Split(')');
            string[] splitted2 = splitted[0].Split('(');
            int applicationID = Convert.ToInt32(splitted2[1]);
            Partner_Application application = db.Partner_Application.FirstOrDefault(a => a.Код == applicationID);

            if (application.Application_status == db.Application_status.FirstOrDefault(s => s.Наименование == "Принята"))
            {
                Application_status rejectStatus = db.Application_status.FirstOrDefault(s => s.Наименование == "Отменена");
                application.Статус = rejectStatus.Код;
                db.SaveChanges();
                MessageBox.Show("Заявка отменена");
                InitializeApplications();
            }
            else
            {
                MessageBox.Show("Невозможно отменить заявку, так как она уже прошла оплату.");
                return;
            }
        }

        private void moreInfoB_Click(object sender, RoutedEventArgs e)
        {
            if (ApplicationsLB.SelectedItem != null)
            {
                string[] splitted = ApplicationsLB.SelectedItem.ToString().Split(')');
                string[] splitted2 = splitted[0].Split('(');
                int applicationID = Convert.ToInt32(splitted2[1]);
                Partner_Application application = db.Partner_Application.FirstOrDefault(a => a.Код == applicationID);

                string result = "";

                foreach (Partner_products_request_ application_Product in db.Partner_products_request_)
                {
                    if (application_Product.Заявка == application.Код)
                    {
                        Products_ product = db.Products_.FirstOrDefault(p => p.Код == application_Product.Продукция);
                        result += $"\n{product.Наименование_продукции} {product.Минимальная_стоимость_для_партнера}руб {application_Product.Количество_продукции}шт";
                    }
                }

                MessageBox.Show(result);
            }
            else
            {
                MessageBox.Show("Выберите заявку, о которой хотите посмотреть информацию.");
            }
        }
    }
}
