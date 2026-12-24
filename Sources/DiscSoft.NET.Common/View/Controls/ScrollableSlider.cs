using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace DiscSoft.NET.Common.View.Controls
{
    public class ScrollableSlider : Slider
    {
        public static readonly DependencyProperty ScrollStepProperty = DependencyProperty.Register(
            "ScrollStep", typeof(int), typeof(ScrollableSlider), new PropertyMetadata(1));

        public int ScrollStep
        {
            get { return (int)GetValue(ScrollStepProperty); }
            set { SetValue(ScrollStepProperty, value); }
        }

        public static readonly DependencyProperty InvertFillProperty = DependencyProperty.Register(
            "InvertFill", typeof(bool), typeof(ScrollableSlider), new PropertyMetadata(default(bool)));

        public bool InvertFill
        {
            get { return (bool)GetValue(InvertFillProperty); }
            set { SetValue(InvertFillProperty, value); }
        }

        public ScrollableSlider()
        {
            PreviewMouseWheel += SetValue;

            AddHandler(RepeatButton.ClickEvent, new RoutedEventHandler((sender, args) =>
            {
                var slider = args.Source as ScrollableSlider;
                if (slider == null) return;
                if (args.OriginalSource is RepeatButton)
                {
                    if (((RepeatButton) args.OriginalSource).Name == "increaseButton")
                    {
                        Value += SmallChange;
                    }
                    else
                    {
                        Value -= SmallChange;
                    }
                }
            }), true);
        }

        /// <summary>
        /// The base class moves the thumb to a click on the track and marks the click as handled.
        /// The click is then passed to the thumb, so that the same press can go on as a drag.
        /// </summary>
        protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnPreviewMouseLeftButtonDown(e);

            if (!e.Handled || GetTemplateChild("PART_Track") is not Track { Thumb: { } thumb })
                return;

            UpdateLayout();
            thumb.RaiseEvent(new MouseButtonEventArgs(e.MouseDevice, e.Timestamp, e.ChangedButton)
            {
                RoutedEvent = MouseLeftButtonDownEvent
            });
        }

        private void SetValue(Object sender, MouseWheelEventArgs e)
        {
            double newVal = Value;

            var delta = Math.Sign(e.Delta) * (ScrollStep == 0 ? SmallChange : ScrollStep);

            if (Math.Abs(delta) < SmallChange) { delta = SmallChange * Math.Sign(delta); }

            newVal += delta;

            if (newVal <= Minimum) { newVal = Minimum; }
            else if (newVal >= Maximum) { newVal = Maximum; }

            Value = newVal;

            e.Handled = true;
        }
    }
}
