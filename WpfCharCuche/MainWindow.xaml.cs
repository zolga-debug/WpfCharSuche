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
using WpfCharSuche;

namespace WpfCharCuche
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private PatternCounter pc = new PatternCounter();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            bool ignoreCase = CheckBoxCase.IsChecked == true;

            string text = ignoreCase ? TextBoxText.Text : TextBoxText.Text.ToLower();
            string pattern = ignoreCase ? TextBoxWort.Text : TextBoxWort.Text.ToLower();

            if (string.IsNullOrWhiteSpace(pattern))
            {
                LabelResult.Content = "Bitte geben Sie ein Wort ein.";
                return;
            }

            int count = pc.CountPattern(text, pattern);


            LabelResult.Content = $"Das Wort/Zeichen '{pattern}' kommt '{count}' Mal im Text vor.";
        }
    }
}