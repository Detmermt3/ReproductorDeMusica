using System.Threading.Tasks;
using System.Windows;

namespace Ejercicio4_ReproductorMusica_
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            StartLoadingAnimation();
        }
       
        private async void StartLoadingAnimation()
        {
            // Espera 3 segundos
            await Task.Delay(3000);

            // Ocultar la animación de carga y mostrar el contenido principal
            LoadingAnimation.Visibility = Visibility.Hidden;
            MainContent.Visibility = Visibility.Visible;
        }
        
    }
}
