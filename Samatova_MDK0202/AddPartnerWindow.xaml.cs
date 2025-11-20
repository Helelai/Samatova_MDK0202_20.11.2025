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
    /// Логика взаимодействия для AddPartnerWindow.xaml
    /// </summary>
    public partial class AddPartnerWindow : Window
    {
        MDK0202_SamatovaEntities db = new MDK0202_SamatovaEntities();
        Worker localWorker;
        public AddPartnerWindow(Worker worker)
        {
            InitializeComponent();
            InitializeTypes();
            phoneNumberTB.MaxLength = 8;
            innTB.MaxLength = 10;
            ratingTB.MaxLength = 2;
            localWorker = worker;
        }

        private void registerPartnerB_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = nameTB.Text;
                string director = directorTB.Text;
                string email = emailTB.Text;
                string number = phoneNumberTB.Text;
                string address = addressTB.Text;
                string inn = Convert.ToString(innTB.Text);
                int rating = Convert.ToInt32(ratingTB.Text);
                string login = loginTB.Text;
                string password = passwordTB.Text;


                if (CheckNumbers(number) == false)
                {
                    MessageBox.Show("Проверьте корректность заполненного номера. В нем могут быть только цифры.");
                    return;
                }

                if (CheckNumbers(inn) == false)
                {
                    MessageBox.Show("Проверьте корректность заполненного ИНН. В нем могут быть только цифры.");
                    return;
                }


                if (rating < 0 || rating > 10)
                {
                    MessageBox.Show("Рейтинг должен быть от 0 до 10.");
                }

                if (typeCB.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тип партнера из списка.");
                    return;
                }

                Partner_type_ type = typeCB.SelectedItem as Partner_type_;
                string[] directorSplitted = director.Split(' ');

                string directorName = "";
                string directorSurname = "";
                string directorPatronymic = "";

                if (directorSplitted[0].Length == 0 || directorSplitted[1].Length == 0)
                {
                    MessageBox.Show("Проверьте корректность заполненного ФИО");
                }
                ;

                if (directorSplitted.Count() == 3)
                {
                    directorName = directorSplitted[0];
                    directorSurname = directorSplitted[1];
                    directorPatronymic = directorSplitted[2];
                }
                else
                {
                    directorName = directorSplitted[0];
                    directorSurname = directorSplitted[1];
                }

                Partners_ partner = new Partners_
                {
                    Тип_партнера = type.Код,
                    Наименование_партнера = name,
                    Фамилия = directorSurname,
                    Имя = directorName,
                    Отчество = directorPatronymic,
                    Электронная_почта_партнера = email,
                    Телефон_партнера = number,
                    Юридический_адрес_партнера = address,
                    ИНН = inn.ToString(),
                    Рейтинг = rating,
                    Логин = login,
                    Пароль = password
                };

                db.Partners_.Add(partner);
                db.SaveChanges();

                MessageBox.Show("Партнер успешно добавлен");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Возникла ошибка при регистрации партнера: {ex.Message}");
            }
        }

        public void InitializeTypes()
        {
            typeCB.Items.Clear();
            foreach (Partner_type_ type in db.Partner_type_)
            {
                typeCB.Items.Add(type);
            }
        }

        public bool CheckNumbers(string number)
        {
            foreach (char c in number)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }

            return true;
        }

        private void returnB_Click(object sender, RoutedEventArgs e)
        {
            ManagerWindow managerWindow = new ManagerWindow(localWorker);
            managerWindow.Show();
            this.Close();
        }
    }
    }
