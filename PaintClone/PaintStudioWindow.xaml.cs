using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit;

namespace PaintClone
{
    /// <summary>
    /// Interaction logic for PaintStudioWindow.xaml
    /// </summary>
    public partial class PaintStudioWindow : Window
    {
        enum ColourOptions
        {
            Black,
            Red,
            Green,
            Blue,
            Yellow,
            Orange,
            Purple
        }

        public PaintStudioWindow()
        {
            InitializeComponent();
        }

        public PaintStudioWindow(string name)
        {
            InitializeComponent();
            this.Title = "Hi, " + name;
            SetupColourComboBox();
        }

        private void SetupColourComboBox()
        {
            cmbColourSelector.ItemsSource = Enum.GetValues<ColourOptions>();
            cmbColourSelector.SelectedIndex = (int)ColourOptions.Black;

            //ADD ME
            cmbColourSelector.SelectionChanged += cmbColourSelector_SelectionChanged;
        }

        private Polyline? currentStroke;
        private bool isDrawing;

        //ADD ME
        private Brush currentPenBrush = Brushes.Black;

        //ADD ME
        private void cmbColourSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbColourSelector.SelectedItem is ColourOptions selectedColour)
            {
                currentPenBrush = GetBrush(selectedColour);
            }
        }

        //ADD ME
        private static Brush GetBrush(ColourOptions colour) => colour switch
        {
            ColourOptions.Black => Brushes.Black,
            ColourOptions.Red => Brushes.Red,
            ColourOptions.Green => Brushes.Green,
            ColourOptions.Blue => Brushes.Blue,
            ColourOptions.Yellow => Brushes.Yellow,
            ColourOptions.Orange => Brushes.Orange,
            ColourOptions.Purple => Brushes.Purple,
            _ => Brushes.Black
        };

        private void drawingCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            isDrawing = true;
            DrawingCanvas.CaptureMouse();

            Point startPoint = e.GetPosition(DrawingCanvas);
            currentStroke = new Polyline
            {
                Stroke = currentPenBrush, //<- change this 
                StrokeThickness = 2,
                StrokeLineJoin = PenLineJoin.Round,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
            };

            currentStroke.Points.Add(startPoint);
            DrawingCanvas.Children.Add(currentStroke);
        }

        private void drawingCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            isDrawing = false;
            DrawingCanvas.ReleaseMouseCapture();
            currentStroke = null;
        }

        private void drawingCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing || currentStroke is null)
            {
                return;
            }

            Point currentPoint = e.GetPosition(DrawingCanvas);
            currentStroke.Points.Add(currentPoint);
        }

        private void spnrBrushThickness_Spin(object sender, SpinEventArgs e)
        {
            ButtonSpinner spinner = (ButtonSpinner)sender;
            TextBox txtBox = (TextBox)spinner.Content;

            double value = String.IsNullOrEmpty(txtBox.Text) ? 0 : Convert.ToDouble(txtBox.Text);
            if (e.Direction == SpinDirection.Increase)
                value += 0.5;
            else
                value -= 0.5;
            txtBox.Text = value.ToString();
        }
    }
}
