using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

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

        enum ToolOptions
        {
            Pencil,
            Line,
            Rectangle,
            Circle,
            Ellipse
        }

        double customBrushThickness = 1.0;
        private ToolOptions currentTool = ToolOptions.Pencil;
        private Point startPoint;

        public PaintStudioWindow()
        {
            InitializeComponent();
        }

        public PaintStudioWindow(string name)
        {
            InitializeComponent();
            this.Title = "Hi, " + name;
            SetupColourComboBox();
            SetupToolComboBox();
        }

        private void SetupColourComboBox()
        {
            cmbColourSelector.ItemsSource = Enum.GetValues<ColourOptions>();
            cmbColourSelector.SelectedIndex = (int)ColourOptions.Black;
            cmbColourSelector.SelectionChanged += cmbColourSelector_SelectionChanged;
        }

        private void SetupToolComboBox()
        {
            cmbToolSelector.ItemsSource = Enum.GetValues<ToolOptions>();
            cmbToolSelector.SelectedIndex = (int)ToolOptions.Pencil;
            cmbToolSelector.SelectionChanged += cmbToolSelector_SelectionChanged;
        }

        private void cmbToolSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbToolSelector.SelectedItem is ToolOptions selectedTool)
            {
                currentTool = selectedTool;
            }
        }

        private Polyline? currentStroke;
        private UIElement? currentShape;
        private bool isDrawing;
        private Brush currentPenBrush = Brushes.Black;
        private Stack<UIElement> strokeHistory = new Stack<UIElement>();

        private void cmbColourSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbColourSelector.SelectedItem is ColourOptions selectedColour)
            {
                currentPenBrush = GetBrush(selectedColour);
            }
        }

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

        /// <summary>
        /// Clamps a point to ensure it stays within Canvas bounds.
        /// </summary>
        private Point ClampPoint(Point point)
        {
            double canvasWidth = DrawingCanvas.ActualWidth;
            double canvasHeight = DrawingCanvas.ActualHeight;

            return new Point(
                Math.Max(0, Math.Min(point.X, canvasWidth)),
                Math.Max(0, Math.Min(point.Y, canvasHeight))
            );
        }

        private void drawingCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            isDrawing = true;
            DrawingCanvas.CaptureMouse();

            // Update brush thickness from textbox
            if (double.TryParse(txtBrushThickness.Text, out double thickness))
            {
                customBrushThickness = Math.Max(1, thickness);
            }

            startPoint = ClampPoint(e.GetPosition(DrawingCanvas));

            switch (currentTool)
            {
                case ToolOptions.Pencil:
                    CreatePencilStroke(startPoint);
                    break;
                case ToolOptions.Line:
                    CreateLine(startPoint);
                    break;
                case ToolOptions.Rectangle:
                    CreateRectangle(startPoint);
                    break;
                case ToolOptions.Circle:
                    CreateCircle(startPoint);
                    break;
                case ToolOptions.Ellipse:
                    CreateEllipse(startPoint);
                    break;
            }
        }

        private void drawingCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            isDrawing = false;
            DrawingCanvas.ReleaseMouseCapture();

            // Save the stroke to history for undo functionality
            if (currentStroke != null)
            {
                strokeHistory.Push(currentStroke);
            }
            else if (currentShape != null)
            {
                strokeHistory.Push(currentShape);
            }

            currentStroke = null;
            currentShape = null;
        }

        private void drawingCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing)
                return;

            Point currentPoint = ClampPoint(e.GetPosition(DrawingCanvas));

            switch (currentTool)
            {
                case ToolOptions.Pencil:
                    if (currentStroke != null)
                        currentStroke.Points.Add(currentPoint);
                    break;
                case ToolOptions.Line:
                    UpdateLine(currentPoint);
                    break;
                case ToolOptions.Rectangle:
                    UpdateRectangle(currentPoint);
                    break;
                case ToolOptions.Circle:
                    UpdateCircle(currentPoint);
                    break;
                case ToolOptions.Ellipse:
                    UpdateEllipse(currentPoint);
                    break;
            }
        }

        // Button event handlers for new WPF-UI controls
        private void CreatePencilStroke(Point point)
        {
            currentStroke = new Polyline
            {
                Stroke = currentPenBrush,
                StrokeThickness = customBrushThickness,
                StrokeLineJoin = PenLineJoin.Round,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
            };
            currentStroke.Points.Add(point);
            DrawingCanvas.Children.Add(currentStroke);
        }

        private void CreateLine(Point point)
        {
            currentStroke = new Polyline
            {
                Stroke = currentPenBrush,
                StrokeThickness = customBrushThickness,
                StrokeLineJoin = PenLineJoin.Round,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
            };
            currentStroke.Points.Add(startPoint);
            currentStroke.Points.Add(point);
            DrawingCanvas.Children.Add(currentStroke);
        }

        private void UpdateLine(Point point)
        {
            if (currentStroke == null)
                return;

            point = ClampPoint(point);

            // Update the end point of the line
            if (currentStroke.Points.Count >= 2)
                currentStroke.Points[1] = point;
            else
                currentStroke.Points.Add(point);
        }

        private void CreateRectangle(Point point)
        {
            var rectangle = new Rectangle
            {
                Stroke = currentPenBrush,
                StrokeThickness = customBrushThickness,
                Width = 0,
                Height = 0
            };
            Canvas.SetLeft(rectangle, startPoint.X);
            Canvas.SetTop(rectangle, startPoint.Y);
            DrawingCanvas.Children.Add(rectangle);
            currentShape = rectangle;
            currentStroke = null;
        }

        private void UpdateRectangle(Point point)
        {
            if (currentShape is Rectangle rectangle)
            {
                point = ClampPoint(point);
                double canvasWidth = DrawingCanvas.ActualWidth;
                double canvasHeight = DrawingCanvas.ActualHeight;

                double width = Math.Abs(point.X - startPoint.X);
                double height = Math.Abs(point.Y - startPoint.Y);
                double left = Math.Min(startPoint.X, point.X);
                double top = Math.Min(startPoint.Y, point.Y);

                // Clamp rectangle to canvas bounds
                width = Math.Min(width, canvasWidth - left);
                height = Math.Min(height, canvasHeight - top);

                rectangle.Width = width;
                rectangle.Height = height;
                Canvas.SetLeft(rectangle, left);
                Canvas.SetTop(rectangle, top);
            }
        }

        private void CreateCircle(Point point)
        {
            var circle = new Ellipse
            {
                Stroke = currentPenBrush,
                StrokeThickness = customBrushThickness,
                Width = 0,
                Height = 0
            };
            Canvas.SetLeft(circle, startPoint.X);
            Canvas.SetTop(circle, startPoint.Y);
            DrawingCanvas.Children.Add(circle);
            currentShape = circle;
            currentStroke = null;
        }

        private void UpdateCircle(Point point)
        {
            if (currentShape is Ellipse circle)
            {
                point = ClampPoint(point);
                double canvasWidth = DrawingCanvas.ActualWidth;
                double canvasHeight = DrawingCanvas.ActualHeight;

                double radius = Math.Sqrt(Math.Pow(point.X - startPoint.X, 2) + Math.Pow(point.Y - startPoint.Y, 2));
                double diameter = radius * 2;

                // Clamp circle to not exceed canvas bounds from center point
                double maxRadius = Math.Min(startPoint.X, Math.Min(startPoint.Y, Math.Min(canvasWidth - startPoint.X, canvasHeight - startPoint.Y)));
                radius = Math.Min(radius, maxRadius);
                diameter = radius * 2;

                circle.Width = diameter;
                circle.Height = diameter;
                Canvas.SetLeft(circle, startPoint.X - radius);
                Canvas.SetTop(circle, startPoint.Y - radius);
            }
        }

        private void CreateEllipse(Point point)
        {
            var ellipse = new Ellipse
            {
                Stroke = currentPenBrush,
                StrokeThickness = customBrushThickness,
                Width = 0,
                Height = 0
            };
            Canvas.SetLeft(ellipse, startPoint.X);
            Canvas.SetTop(ellipse, startPoint.Y);
            DrawingCanvas.Children.Add(ellipse);
            currentShape = ellipse;
            currentStroke = null;
        }

        private void UpdateEllipse(Point point)
        {
            if (currentShape is Ellipse ellipse)
            {
                point = ClampPoint(point);
                double canvasWidth = DrawingCanvas.ActualWidth;
                double canvasHeight = DrawingCanvas.ActualHeight;

                double width = Math.Abs(point.X - startPoint.X) * 2;
                double height = Math.Abs(point.Y - startPoint.Y) * 2;
                double left = Math.Min(startPoint.X, point.X);
                double top = Math.Min(startPoint.Y, point.Y);

                // Clamp ellipse to canvas bounds
                width = Math.Min(width, canvasWidth - left);
                height = Math.Min(height, canvasHeight - top);

                ellipse.Width = width;
                ellipse.Height = height;
                Canvas.SetLeft(ellipse, left);
                Canvas.SetTop(ellipse, top);
            }
        }
        private void btnThicknessUp_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(txtBrushThickness.Text, out double value))
            {
                value = Math.Min(50, value + 1);
                txtBrushThickness.Text = value.ToString();
                customBrushThickness = value;
            }
        }

        private void btnThicknessDown_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(txtBrushThickness.Text, out double value))
            {
                value = Math.Max(1, value - 1);
                txtBrushThickness.Text = value.ToString();
                customBrushThickness = value;
            }
        }

        private void btnClearCanvas_Click(object sender, RoutedEventArgs e)
        {
            DrawingCanvas.Children.Clear();
            strokeHistory.Clear();
        }

        private void btnUndo_Click(object sender, RoutedEventArgs e)
        {
            if (strokeHistory.Count > 0)
            {
                UIElement lastStroke = strokeHistory.Pop();
                DrawingCanvas.Children.Remove(lastStroke);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Create a RenderTargetBitmap to capture the canvas content
            RenderTargetBitmap renderBitmap = new RenderTargetBitmap(
                (int)DrawingCanvas.ActualWidth,
                (int)DrawingCanvas.ActualHeight,
                96, 96, PixelFormats.Pbgra32);

            renderBitmap.Render(DrawingCanvas);

            // Save to file using WPF's SaveFileDialog alternative
            var saveDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PNG Image|*.png|JPEG Image|*.jpg",
                FileName = $"painting_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}"
            };

            if (saveDialog.ShowDialog() == true)
            {
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(renderBitmap));

                using (System.IO.FileStream file = new System.IO.FileStream(saveDialog.FileName, System.IO.FileMode.Create))
                {
                    encoder.Save(file);
                }

                MessageBox.Show("Drawing saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
