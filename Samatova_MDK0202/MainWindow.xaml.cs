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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Samatova_MDK0202
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MDK0202_SamatovaEntities db = new MDK0202_SamatovaEntities();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void loginB_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Worker worker = db.Worker.FirstOrDefault(w => w.Логин == loginTB.Text);
                Partners_ partner = db.Partners_.FirstOrDefault(p => p.Логин == loginTB.Text);

                if (worker == null && partner == null)
                {
                    MessageBox.Show("Пользователь с таким логином не найден.");
                    return;
                }

                if (worker != null && worker.Логин == loginTB.Text && worker.Пароль == passwordTB.Text)
                {
                    Worker currentWorker = db.Worker.FirstOrDefault(p => p.Логин == loginTB.Text && p.Пароль == passwordTB.Text);
                    ChangeFormForWorker(currentWorker);
                }
                else if (partner != null && partner.Логин == loginTB.Text && partner.Пароль == passwordTB.Text)
                {
                    Partners_ currentPartner = db.Partners_.FirstOrDefault(p => p.Логин == loginTB.Text && p.Пароль == passwordTB.Text);
                    ChangeFormForPartner(currentPartner);
                }
                else
                {
                    MessageBox.Show("Введен неверный пароль.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Проверьте корректность заполненных полей и повторите попытку.");
            }
        }

        public void ChangeFormForPartner(Partners_ partner)
        {
            PartnerWindow partnerWindow = new PartnerWindow(partner);
            this.Close();
            partnerWindow.Show();
        }

        public void ChangeFormForWorker(Worker worker)
        {
            ManagerWindow managerWindow = new ManagerWindow(worker);
            this.Close();
            managerWindow.Show();
        }
    }
    }

