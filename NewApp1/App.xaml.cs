using Microsoft.Extensions.DependencyInjection;

namespace NewApp1
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new FirstPage());
        }
    }
}