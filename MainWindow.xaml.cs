using System.Windows;
using System.Windows.Input;

namespace BankApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Перемещение окна
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);

            if (e.ButtonState == MouseButtonState.Pressed)
            {
                if (WindowState == WindowState.Maximized)
                {
                    var mousePos = e.GetPosition(this);
                    WindowState = WindowState.Normal;
                    Left = mousePos.X - Width / 2;
                    Top = mousePos.Y - 30;
                }

                this.DragMove();
            }
        }
    } 
    }