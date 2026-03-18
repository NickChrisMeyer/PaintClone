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

namespace PaintClone
{
    /// <summary>
    /// Interaction logic for LaunchWindow.xaml
    /// </summary>
    public partial class LaunchWindow : Window
    {

        public LaunchWindow()
        {
            InitializeComponent();

        }

        private void btnStartPaintStudio_Click(object sender, RoutedEventArgs e)
        {
            PaintStudioWindow psw = new PaintStudioWindow(userNameInput.Text.ToString());
            psw.Show();

            this.Close();
        }
    }
}