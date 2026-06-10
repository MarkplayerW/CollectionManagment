namespace collectionManagment
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

#if DEBUG
            Debug.WriteLine("========================================");
            Debug.WriteLine($"Ścieżka do danych aplikacji: {FileSystem.AppDataDirectory}");
            Debug.WriteLine("========================================");
#endif
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
