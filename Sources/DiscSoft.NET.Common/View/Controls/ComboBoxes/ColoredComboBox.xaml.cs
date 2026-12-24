using System.Windows;

namespace DiscSoft.NET.Common.View.Controls.ComboBoxes
{
    /// <summary>
    /// Interaction logic for ColoredComboBox.xaml
    /// </summary>
    public partial class ColoredComboBox : BaseColoredComboBox
    {

        public static readonly DependencyProperty LimitPopupWidthToComboBoxWidthProperty = DependencyProperty.Register(
            "LimitPopupWidthToComboBoxWidth", typeof(bool), typeof(ColoredComboBox), new PropertyMetadata(true));

        public bool LimitPopupWidthToComboBoxWidth
        {
            get { return (bool) GetValue(LimitPopupWidthToComboBoxWidthProperty); }
            set { SetValue(LimitPopupWidthToComboBoxWidthProperty, value); }
        }

        public ColoredComboBox()
        {
            InitializeComponent();
        }
    }
}
