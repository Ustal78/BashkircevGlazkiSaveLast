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

namespace BashkircevGlazkiSave
{
    /// <summary>
    /// Логика взаимодействия для ChangePriorityWindow.xaml
    /// </summary>
    public partial class ChangePriorityWindow : Window
    {
        public int NewPriority { get; private set; }

        public ChangePriorityWindow(int defaultValue)
        {
            InitializeComponent();

            PriorityBox.Text = defaultValue.ToString();
        }

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            int value;

            if (int.TryParse(PriorityBox.Text, out value) && value >= 0)
            {
                NewPriority = value;
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Введите корректное число");
            }
        }
    }
}
