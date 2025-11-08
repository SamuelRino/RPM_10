using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RPM_10
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Museum museum;
        public MainWindow()
        {
            InitializeComponent();
            museum = new Museum();
        }

        private void btn_Add_Click(object sender, RoutedEventArgs e)
        {
            if (cb_type.SelectedIndex != -1)
            {
                if (!string.IsNullOrEmpty(tb_Name.Text) && !string.IsNullOrEmpty(tb_Age.Text) && !string.IsNullOrEmpty(tb_Country.Text))
                {
                    string name = tb_Name.Text;
                    int age = Convert.ToInt32(tb_Age.Text);
                    string country = tb_Country.Text;
                    Exponate exponate = null;

                    switch (cb_type.SelectedIndex)
                    {
                        case 0:
                            exponate = new Picture();
                            break;
                        case 1:
                            exponate = new Sculpture();
                            break;
                        case 2:
                            exponate = new Artefact();
                            break;
                    }
                    exponate.SetParams(name, age, country);
                    
                    museum.Add(exponate);
                    museum.Output(lbox_museum);
                }
                else MessageBox.Show("Заполните все поля!", "Предупреждение");
            }
            else MessageBox.Show("Выберите тип экспоната!", "Предупреждение");
        }

        private void lbox_museum_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbox_museum.SelectedIndex != -1)
            {
                int n = lbox_museum.SelectedIndex;
                Exponate exponate = museum.exponates[n];

                switch (exponate.Type)
                {
                    case "Картина":
                        cb_type.SelectedIndex = 0;
                        break;
                    case "Скульптура":
                        cb_type.SelectedIndex = 1;
                        break;
                    case "Артефакт":
                        cb_type.SelectedIndex = 2;
                        break;
                }
                cb_type.SelectedItem = exponate.Type;
                tb_Name.Text = exponate.Name;
                tb_Age.Text = exponate.Age.ToString();
                tb_Country.Text = exponate.Country;
            }
        }

        private void btn_Update_Click(object sender, RoutedEventArgs e)
        {
            if (lbox_museum.SelectedIndex != -1)
            {
                if (!string.IsNullOrEmpty(tb_Name.Text) && !string.IsNullOrEmpty(tb_Age.Text) && !string.IsNullOrEmpty(tb_Country.Text))
                {
                    string name = tb_Name.Text;
                    int age = Convert.ToInt32(tb_Age.Text);
                    string country = tb_Country.Text;

                    int n = lbox_museum.SelectedIndex;
                    museum.Update(n, name, age, country);

                    museum.Output(lbox_museum);
                }
                else MessageBox.Show("Заполните все поля!", "Предупреждение");
            }
            else MessageBox.Show("Выберите изменяемый элемент", "Предупреждение");
        }

        private void btn_Remove_Click(object sender, RoutedEventArgs e)
        {
            if (lbox_museum.SelectedIndex != -1)
            {
                int n = lbox_museum.SelectedIndex;

                museum.RemoveAt(n);

                museum.Output(lbox_museum);
            }
            else MessageBox.Show("Выберите изменяемый элемент", "Предупреждение");
        }

        private void PreviewKeyDown_InputTB(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Back || (e.Key >= Key.D0 && e.Key <= Key.D9)) return;
            else e.Handled = true;
        }

        private void btn_Info_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Базовый абстрактный класс: экспонат \nПроизводные классы: картина, скульптура, артефакт \nКласс-коллекция: музей");
        }

        private void btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }       
    }
}