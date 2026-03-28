using System.Windows.Controls;
using System.Windows.Input;
using System.Text.RegularExpressions;

namespace DcaSimulator.Views.Controls
{
    /// <summary>
    /// NumericInput.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class NumericInput : UserControl
    {
        public NumericInput()
        {
            InitializeComponent();
        }

        private void EditValue_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex reg = new Regex("[^0-9]+");
            e.Handled = reg.IsMatch(e.Text);
        }
    }
}
