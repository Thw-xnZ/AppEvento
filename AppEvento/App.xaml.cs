using AppEvento.Models;
using AppEvento.Telas;

namespace AppEvento
{
    public partial class App : Application
    {
        public List<Periodo> result_Periodo = new List<Periodo>()
        {
            new Periodo()
            {
                Tipo = "Diaria",
                ValorDia = 120
            },
            new Periodo()
            {
                Tipo = "Periodo Prolongado",
                ValorDia = 135
            },
        };

        public App()
        {
            InitializeComponent();
        }

        public string TipoEscolhido { get; set; }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window
            {
                Width = 500,
                Height = 700,
                Page = new NavigationPage(new Telas.TelaInicio())
            };

            return window;
        }
    }
}