using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace DiscSoft.NET.Common.View.Controls.ComboBoxes
{
    public class BaseColoredComboBox : ComboBox
    {
        #region Dependency Properties

        #region Highlighted Properties

        public static readonly DependencyProperty IsHighlightedProperty = DependencyProperty.Register(
            "IsHighlighted", typeof(bool), typeof(BaseColoredComboBox), new PropertyMetadata(default(bool)));

        public bool IsHighlighted
        {
            get { return (bool)GetValue(IsHighlightedProperty); }
            set { SetValue(IsHighlightedProperty, value); }
        }

        public static readonly DependencyProperty HighlightedBackgroundProperty = DependencyProperty.Register(
            "HighlightedBackground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(null));

        public Brush HighlightedBackground
        {
            get { return (Brush)GetValue(HighlightedBackgroundProperty); }
            set { SetValue(HighlightedBackgroundProperty, value); }
        }

        public static readonly DependencyProperty HighlightedForegroundProperty = DependencyProperty.Register(
            "HighlightedForeground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(null));

        public Brush HighlightedForeground
        {
            get { return (Brush)GetValue(HighlightedForegroundProperty); }
            set { SetValue(HighlightedForegroundProperty, value); }
        }

        public static readonly DependencyProperty HighlightedBorderBrushProperty = DependencyProperty.Register(
            "HighlightedBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(null));

        public Brush HighlightedBorderBrush
        {
            get
            {
                return (Brush)GetValue(HighlightedBorderBrushProperty);
            }
            set { SetValue(HighlightedBorderBrushProperty, value); }
        }

        #endregion

        #region Disabled Properies

        public static readonly DependencyProperty DisabledBackgroundProperty = DependencyProperty.Register(
            "DisabledBackground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(null));

        public Brush DisabledBackground
        {
            get { return (Brush)GetValue(DisabledBackgroundProperty); }
            set { SetValue(DisabledBackgroundProperty, value); }
        }

        public static readonly DependencyProperty DisabledBorderBrushProperty = DependencyProperty.Register(
            "DisabledBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(null));

        public Brush DisabledBorderBrush
        {
            get { return (Brush)GetValue(DisabledBorderBrushProperty); }
            set { SetValue(DisabledBorderBrushProperty, value); }
        }
        public static readonly DependencyProperty DisabledForegroundProperty = DependencyProperty.Register(
            "DisabledForeground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(null));

        public Brush DisabledForeground
        {
            get { return (Brush)GetValue(DisabledForegroundProperty); }
            set { SetValue(DisabledForegroundProperty, value); }
        }
        #endregion

        #region Scrollbar properties

        #region Thumb

        public static readonly DependencyProperty ScrollThumbBackgroundProperty = DependencyProperty.Register(
            "ScrollThumbBackground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ScrollThumbBackground
        {
            get { return (Brush)GetValue(ScrollThumbBackgroundProperty); }
            set { SetValue(ScrollThumbBackgroundProperty, value); }
        }

        public static readonly DependencyProperty HighlightedScrollThumbBackgroundProperty = DependencyProperty.Register(
            "HighlightedScrollThumbBackground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush HighlightedScrollThumbBackground
        {
            get { return (Brush)GetValue(HighlightedScrollThumbBackgroundProperty); }
            set { SetValue(HighlightedScrollThumbBackgroundProperty, value); }
        }

        public static readonly DependencyProperty ScrollThumbBorderBrushProperty = DependencyProperty.Register(
            "ScrollThumbBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ScrollThumbBorderBrush
        {
            get { return (Brush)GetValue(ScrollThumbBorderBrushProperty); }
            set { SetValue(ScrollThumbBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty HighlightedScrollThumbBorderBrushProperty = DependencyProperty.Register(
            "HighlightedScrollThumbBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush HighlightedScrollThumbBorderBrush
        {
            get { return (Brush)GetValue(HighlightedScrollThumbBorderBrushProperty); }
            set { SetValue(HighlightedScrollThumbBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty ScrollThumbBorderThicknessProperty = DependencyProperty.Register(
            "ScrollThumbBorderThickness", typeof(Thickness), typeof(BaseColoredComboBox), new PropertyMetadata(default(Thickness)));

        public Thickness ScrollThumbBorderThickness
        {
            get { return (Thickness)GetValue(ScrollThumbBorderThicknessProperty); }
            set { SetValue(ScrollThumbBorderThicknessProperty, value); }
        }

        #endregion // End Thumb

        #region Scrollbar

        public static readonly DependencyProperty ScrollBarBackgroundProperty = DependencyProperty.Register(
            "ScrollBarBackground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ScrollBarBackground
        {
            get { return (Brush)GetValue(ScrollBarBackgroundProperty); }
            set { SetValue(ScrollBarBackgroundProperty, value); }
        }

        public static readonly DependencyProperty HighlightedScrollBarBackgroundProperty = DependencyProperty.Register(
            "HighlightedScrollBarBackground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush HighlightedScrollBarBackground
        {
            get { return (Brush)GetValue(HighlightedScrollBarBackgroundProperty); }
            set { SetValue(HighlightedScrollBarBackgroundProperty, value); }
        }

        public static readonly DependencyProperty ScrollBarBorderBrushProperty = DependencyProperty.Register(
            "ScrollBarBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ScrollBarBorderBrush
        {
            get { return (Brush)GetValue(ScrollBarBorderBrushProperty); }
            set { SetValue(ScrollBarBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty HighlightedScrollBarBorderBrushProperty = DependencyProperty.Register(
            "HighlightedScrollBarBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush HighlightedScrollBarBorderBrush
        {
            get { return (Brush)GetValue(HighlightedScrollBarBorderBrushProperty); }
            set { SetValue(HighlightedScrollBarBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty ScrollBarBorderThicknessProperty = DependencyProperty.Register(
            "ScrollBarBorderThickness", typeof(Thickness), typeof(BaseColoredComboBox), new PropertyMetadata(default(Thickness)));

        public Thickness ScrollBarBorderThickness
        {
            get { return (Thickness)GetValue(ScrollBarBorderThicknessProperty); }
            set { SetValue(ScrollBarBorderThicknessProperty, value); }
        }

        #endregion// End Scrollbar

        #endregion // End Scrollbar properties

        public static readonly DependencyProperty IsMouseOverHiglightEnabledProperty = DependencyProperty.Register(
            "IsMouseOverHiglightEnabled", typeof(bool), typeof(BaseColoredComboBox), new PropertyMetadata(true));

        public bool IsMouseOverHiglightEnabled
        {
            get { return (bool)GetValue(IsMouseOverHiglightEnabledProperty); }
            set { SetValue(IsMouseOverHiglightEnabledProperty, value); }
        }

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            "CornerRadius", typeof(CornerRadius), typeof(BaseColoredComboBox), new PropertyMetadata(default(CornerRadius)));

        public CornerRadius CornerRadius
        {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        public static readonly DependencyProperty ItemMinHeightProperty = DependencyProperty.Register(
            "ItemMinHeight", typeof(double), typeof(BaseColoredComboBox), new PropertyMetadata(default(double)));

        public double ItemMinHeight
        {
            get { return (double)GetValue(ItemMinHeightProperty); }
            set { SetValue(ItemMinHeightProperty, value); }
        }

        public static readonly DependencyProperty ItemBorderBrushProperty = DependencyProperty.Register(
            "ItemBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ItemBorderBrush
        {
            get { return (Brush)GetValue(ItemBorderBrushProperty); }
            set { SetValue(ItemBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty ItemBorderThicknessProperty = DependencyProperty.Register(
            "ItemBorderThickness", typeof(Thickness), typeof(BaseColoredComboBox), new PropertyMetadata(default(Thickness)));

        public Thickness ItemBorderThickness
        {
            get { return (Thickness)GetValue(ItemBorderThicknessProperty); }
            set { SetValue(ItemBorderThicknessProperty, value); }
        }

        public static readonly DependencyProperty ItemHighlightedBorderBrushProperty = DependencyProperty.Register(
            "ItemHighlightedBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ItemHighlightedBorderBrush
        {
            get { return (Brush)GetValue(ItemHighlightedBorderBrushProperty); }
            set { SetValue(ItemHighlightedBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty ItemHighlightedBackgroundProperty = DependencyProperty.Register(
            "ItemHighlightedBackground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ItemHighlightedBackground
        {
            get { return (Brush)GetValue(ItemHighlightedBackgroundProperty); }
            set { SetValue(ItemHighlightedBackgroundProperty, value); }
        }

        public static readonly DependencyProperty ItemHighlightedForegroundProperty = DependencyProperty.Register(
            "ItemHighlightedForeground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ItemHighlightedForeground
        {
            get { return (Brush)GetValue(ItemHighlightedForegroundProperty); }
            set { SetValue(ItemHighlightedForegroundProperty, value); }
        }

        public static readonly DependencyProperty ItemSelectedBorderBrushProperty = DependencyProperty.Register(
            "ItemSelectedBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ItemSelectedBorderBrush
        {
            get { return (Brush)GetValue(ItemSelectedBorderBrushProperty); }
            set { SetValue(ItemSelectedBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty ItemSelectedBackgroundProperty = DependencyProperty.Register(
            "ItemSelectedBackground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ItemSelectedBackground
        {
            get { return (Brush)GetValue(ItemSelectedBackgroundProperty); }
            set { SetValue(ItemSelectedBackgroundProperty, value); }
        }

        public static readonly DependencyProperty ItemSelectedForegroundProperty = DependencyProperty.Register(
            "ItemSelectedForeground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ItemSelectedForeground
        {
            get { return (Brush)GetValue(ItemSelectedForegroundProperty); }
            set { SetValue(ItemSelectedForegroundProperty, value); }
        }

        public static readonly DependencyProperty ActiveLineBrushProperty = DependencyProperty.Register(
            "ActiveLineBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ActiveLineBrush
        {
            get { return (Brush)GetValue(ActiveLineBrushProperty); }
            set { SetValue(ActiveLineBrushProperty, value); }
        }

        public static readonly DependencyProperty ActiveLineHeightProperty = DependencyProperty.Register(
            "ActiveLineHeight", typeof(double), typeof(BaseColoredComboBox), new PropertyMetadata(14.0));

        public double ActiveLineHeight
        {
            get { return (double)GetValue(ActiveLineHeightProperty); }
            set { SetValue(ActiveLineHeightProperty, value); }
        }

        public static readonly DependencyProperty ItemSelectedHighlightedBorderBrushProperty = DependencyProperty.Register(
            "ItemSelectedHighlightedBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ItemSelectedHighlightedBorderBrush
        {
            get { return (Brush)GetValue(ItemSelectedHighlightedBorderBrushProperty); }
            set { SetValue(ItemSelectedHighlightedBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty ItemSelectedHighlightedBackgroundProperty = DependencyProperty.Register(
            "ItemSelectedHighlightedBackground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ItemSelectedHighlightedBackground
        {
            get { return (Brush)GetValue(ItemSelectedHighlightedBackgroundProperty); }
            set { SetValue(ItemSelectedHighlightedBackgroundProperty, value); }
        }

        public static readonly DependencyProperty ItemSelectedHighlightedForegroundProperty = DependencyProperty.Register(
            "ItemSelectedHighlightedForeground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ItemSelectedHighlightedForeground
        {
            get { return (Brush)GetValue(ItemSelectedHighlightedForegroundProperty); }
            set { SetValue(ItemSelectedHighlightedForegroundProperty, value); }
        }

        public static readonly DependencyProperty ItemContainerBorderThicknessProperty = DependencyProperty.Register(
            "ItemContainerBorderThickness", typeof(Thickness), typeof(BaseColoredComboBox), new PropertyMetadata(default(Thickness)));

        public Thickness ItemContainerBorderThickness
        {
            get { return (Thickness)GetValue(ItemContainerBorderThicknessProperty); }
            set { SetValue(ItemContainerBorderThicknessProperty, value); }
        }

        public static readonly DependencyProperty ItemContainerBorderBrushProperty = DependencyProperty.Register(
            "ItemContainerBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush ItemContainerBorderBrush
        {
            get { return (Brush)GetValue(ItemContainerBorderBrushProperty); }
            set { SetValue(ItemContainerBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty ContentMarginProperty = DependencyProperty.Register(
            "ContentMargin", typeof(Thickness), typeof(BaseColoredComboBox), new PropertyMetadata(new Thickness(10, 3, 24, 3)));

        public Thickness ContentMargin
        {
            get { return (Thickness)GetValue(ContentMarginProperty); }
            set { SetValue(ContentMarginProperty, value); }
        }

        public static readonly DependencyProperty ToggleButtonMarginProperty = DependencyProperty.Register(
            "ToggleButtonMargin", typeof(Thickness), typeof(BaseColoredComboBox), new PropertyMetadata(default(Thickness)));

        public Thickness ToggleButtonMargin
        {
            get { return (Thickness)GetValue(ToggleButtonMarginProperty); }
            set { SetValue(ToggleButtonMarginProperty, value); }
        }

        public static readonly DependencyProperty WatermarkItemNotSelectedProperty = DependencyProperty.Register(
            "WatermarkItemNotSelected", typeof(string), typeof(BaseColoredComboBox), new PropertyMetadata(default(string)));

        public string WatermarkItemNotSelected
        {
            get { return (string)GetValue(WatermarkItemNotSelectedProperty); }
            set { SetValue(WatermarkItemNotSelectedProperty, value); }
        }

        public static readonly DependencyProperty WatermarkNoItemsProperty = DependencyProperty.Register(
            "WatermarkNoItems", typeof(string), typeof(BaseColoredComboBox), new PropertyMetadata(default(string)));

        public string WatermarkNoItems
        {
            get { return (string)GetValue(WatermarkNoItemsProperty); }
            set { SetValue(WatermarkNoItemsProperty, value); }
        }

        public static readonly DependencyProperty BlockKeyboardEventsProperty = DependencyProperty.Register(
            "BlockKeyboardEvents", typeof(bool), typeof(BaseColoredComboBox), new PropertyMetadata(default(bool)));

        public bool BlockKeyboardEvents
        {
            get { return (bool)GetValue(BlockKeyboardEventsProperty); }
            set { SetValue(BlockKeyboardEventsProperty, value); }
        }

        public static readonly DependencyProperty IsUWPModeProperty = DependencyProperty.Register(
            "IsUWPMode", typeof(bool), typeof(BaseColoredComboBox), new PropertyMetadata(default(bool), PropertyChangedCallback));

        private static void PropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var zis = d as BaseColoredComboBox;
            if (zis == null) return;

            zis.SetUWPMode();
        }

        public bool IsUWPMode
        {
            get { return (bool)GetValue(IsUWPModeProperty); }
            set { SetValue(IsUWPModeProperty, value); }
        }

        public static readonly DependencyProperty PopupPlacementCallbackProperty = DependencyProperty.Register(
            "PopupPlacementCallback", typeof(CustomPopupPlacementCallback), typeof(BaseColoredComboBox), new PropertyMetadata(default(CustomPopupPlacementCallback)));

        public CustomPopupPlacementCallback PopupPlacementCallback
        {
            get { return (CustomPopupPlacementCallback)GetValue(PopupPlacementCallbackProperty); }
            set { SetValue(PopupPlacementCallbackProperty, value); }
        }

        public static readonly DependencyProperty UWPModePopupMarginProperty = DependencyProperty.Register(
            "UWPModePopupMargin", typeof(Thickness), typeof(BaseColoredComboBox), new PropertyMetadata(default(Thickness)));

        public Thickness UWPModePopupMargin
        {
            get { return (Thickness)GetValue(UWPModePopupMarginProperty); }
            set { SetValue(UWPModePopupMarginProperty, value); }
        }

        public static readonly DependencyProperty PopupBackgroundProperty = DependencyProperty.Register(
            "PopupBackground", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush PopupBackground
        {
            get { return (Brush)GetValue(PopupBackgroundProperty); }
            set { SetValue(PopupBackgroundProperty, value); }
        }

        public static readonly DependencyProperty PopupBorderBrushProperty = DependencyProperty.Register(
            "PopupBorderBrush", typeof(Brush), typeof(BaseColoredComboBox), new PropertyMetadata(default(Brush)));

        public Brush PopupBorderBrush
        {
            get { return (Brush)GetValue(PopupBorderBrushProperty); }
            set { SetValue(PopupBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty SelectedItemTemplateProperty = DependencyProperty.Register(
            "SelectedItemTemplate", typeof(DataTemplate), typeof(BaseColoredComboBox), new PropertyMetadata(default(DataTemplate)));

        public DataTemplate SelectedItemTemplate
        {
            get { return (DataTemplate)GetValue(SelectedItemTemplateProperty); }
            set { SetValue(SelectedItemTemplateProperty, value); }
        }

        public static readonly DependencyProperty IsShadowPresentProperty = DependencyProperty.Register(
            "IsShadowPresent", typeof(bool), typeof(BaseColoredComboBox), new PropertyMetadata(default(bool)));

        public bool IsShadowPresent
        {
            get { return (bool)GetValue(IsShadowPresentProperty); }
            set { SetValue(IsShadowPresentProperty, value); }
        }

        public static readonly DependencyProperty MaxWidthPopupProperty = DependencyProperty.Register(
            "MaxWidthPopup", typeof(double), typeof(BaseColoredComboBox), new PropertyMetadata(default(double)));

        public double MaxWidthPopup
        {
            get { return (double)GetValue(MaxWidthPopupProperty); }
            set { SetValue(MaxWidthPopupProperty, value); }
        }

        public static readonly DependencyProperty PopupCornerRadiusProperty = DependencyProperty.Register(
            "PopupCornerRadius", typeof(CornerRadius), typeof(BaseColoredComboBox), new PropertyMetadata(default(CornerRadius)));

        public CornerRadius PopupCornerRadius
        {
            get { return (CornerRadius)GetValue(PopupCornerRadiusProperty); }
            set { SetValue(PopupCornerRadiusProperty, value); }
        }

        #endregion // End - Dependency Properties

        double _dpiCoefficient;

        public BaseColoredComboBox()
        {
            var dpiXProperty = typeof(SystemParameters).GetProperty("DpiX", BindingFlags.NonPublic | BindingFlags.Static);
            var dpiX = (int)dpiXProperty.GetValue(null, null);
            _dpiCoefficient = dpiX / 96.0;

            PopupPlacementCallback = CustomPopupPlacementCallback;

            Loaded += OnLoaded;
            LayoutUpdated += BaseColoredComboBox_LayoutUpdated;
        }

        private void BaseColoredComboBox_LayoutUpdated(object sender, EventArgs e)
        {
            MaxWidthPopup = ActualWidth + ShadowMargin.Left + ShadowMargin.Right + KeyboardFocusOffset;
        }

        private void OnLoaded(object sender, RoutedEventArgs routedEventArgs)
        {
            SetShadowPopupMargin();
            SetUWPMode();
        }

        protected virtual int KeyboardFocusOffset => ShadowMargin.Left == 0 && ShadowMargin.Right == 0 ? 0 : 2;

        protected Thickness ShadowMargin
        {
            get { return new Thickness(IsShadowPresent ? 8 * _dpiCoefficient : 0); }
        }

        bool _alreadySetShadowMargin = false;
        void SetShadowPopupMargin()
        {
            if (!IsShadowPresent || _alreadySetShadowMargin) return;
            _alreadySetShadowMargin = true;

            var popup = Template.FindName("PART_Popup", this) as Popup;
            var border = Template.FindName("DropDownBorder", this) as Border;

            if (popup == null || border == null) return;

            Thickness margin = popup.Margin;
            margin.Left -= ShadowMargin.Left;
            margin.Top -= ShadowMargin.Top;
            popup.Margin = margin;

            margin = border.Margin;
            margin.Left += ShadowMargin.Left;
            margin.Top += ShadowMargin.Top;
            margin.Right += ShadowMargin.Right;
            margin.Bottom += ShadowMargin.Bottom;
            border.Margin = margin;
        }

        private void SetUWPMode()
        {
            var popup = Template.FindName("PART_Popup", this) as Popup;
            if (popup == null) return;

            if (IsUWPMode)
            {
                popup.CustomPopupPlacementCallback += PopupPlacementCallback;
                popup.Placement = PlacementMode.Custom;
            }
            else
            {
                popup.CustomPopupPlacementCallback = null;
                popup.Placement = PlacementMode.Bottom;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (BlockKeyboardEvents)
            {
                e.Handled = true;
                return;
            }

            base.OnKeyDown(e);
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            if (BlockKeyboardEvents)
                return;

            base.OnPreviewKeyDown(e);
        }

        private CustomPopupPlacement[] CustomPopupPlacementCallback(Size popupSize, Size targetSize, Point offset)
        {
            var cmbItem = ItemContainerGenerator.ContainerFromIndex(SelectedIndex) as ComboBoxItem;
            if (cmbItem == null)
            {
                return null;
            }

            var height = cmbItem.ActualHeight;
            var resultingVerticalOffset = -(height * SelectedIndex * _dpiCoefficient + UWPModePopupMargin.Top * _dpiCoefficient);

            if (Math.Abs(resultingVerticalOffset) > popupSize.Height)
            {
                resultingVerticalOffset = -UWPModePopupMargin.Top * _dpiCoefficient;
            }

            double horisontalOffset = 0;
            if (IsShadowPresent)
            {
                horisontalOffset -= ShadowMargin.Left * _dpiCoefficient;
                resultingVerticalOffset -= ShadowMargin.Top * _dpiCoefficient;
            }

            return [new CustomPopupPlacement(new Point(horisontalOffset, resultingVerticalOffset), PopupPrimaryAxis.Vertical)];
        }
    }
}
