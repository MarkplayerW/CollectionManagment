namespace collectionManagment.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly CollectionStorageService storage = CollectionStorageService.Shared;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            RefreshCollections();
        }

        private async void OnAddCollectionClicked(object? sender, EventArgs e)
        {
            var name = await DisplayPromptAsync("Nowa kolekcja", "Podaj nazwę kolekcji:");
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            storage.AddCollection(name);
            RefreshCollections();
        }

        private async void OnOpenCollectionClicked(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.CommandParameter is not string collectionId)
            {
                return;
            }

            await Shell.Current.GoToAsync($"{nameof(CollectionPage)}?collectionId={Uri.EscapeDataString(collectionId)}");
        }

        private async void OnDeleteCollectionClicked(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.CommandParameter is not string collectionId)
            {
                return;
            }

            var collection = storage.GetCollection(collectionId);
            if (collection is null)
            {
                return;
            }

            var confirmed = await DisplayAlertAsync("Usuwanie", $"Usunąć kolekcję \"{collection.Name}\"?", "Tak", "Nie");
            if (!confirmed)
            {
                return;
            }

            storage.DeleteCollection(collectionId);
            RefreshCollections();
        }

        private void RefreshCollections()
        {
            var collections = storage.GetCollections();
            CollectionsView.ItemsSource = collections;
            EmptyLabel.IsVisible = collections.Count == 0;
        }
    }
}
