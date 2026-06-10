namespace collectionManagment.Views
{
    [QueryProperty(nameof(CollectionId), "collectionId")]
    public partial class CollectionPage : ContentPage
    {
        private readonly CollectionStorageService storage = CollectionStorageService.Shared;
        private string collectionId = string.Empty;

        public string CollectionId
        {
            get => collectionId;
            set => collectionId = Uri.UnescapeDataString(value ?? string.Empty);
        }

        public CollectionPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            RefreshCollection();
        }

        private async void OnAddItemClicked(object? sender, EventArgs e)
        {
            var name = await DisplayPromptAsync("Nowy element", "Podaj nazwę elementu:");
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            storage.AddItem(collectionId, name);
            RefreshCollection();
        }

        private async void OnEditItemClicked(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.CommandParameter is not CollectionItem item)
            {
                return;
            }

            var name = await DisplayPromptAsync(
                "Edycja elementu",
                "Podaj nową nazwę:",
                initialValue: item.Name);

            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            storage.UpdateItem(collectionId, item.Id, name);
            RefreshCollection();
        }

        private async void OnDeleteItemClicked(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.CommandParameter is not CollectionItem item)
            {
                return;
            }

            var confirmed = await DisplayAlertAsync("Usuwanie", $"Usunąć element \"{item.Name}\"?", "Tak", "Nie");
            if (!confirmed)
            {
                return;
            }

            storage.DeleteItem(collectionId, item.Id);
            RefreshCollection();
        }

        private void RefreshCollection()
        {
            var collection = storage.GetCollection(collectionId);
            if (collection is null)
            {
                CollectionNameLabel.Text = "Nie znaleziono kolekcji";
                ItemsView.ItemsSource = null;
                EmptyLabel.IsVisible = false;
                return;
            }

            CollectionNameLabel.Text = collection.Name;

            var items = collection.SortedItems();
            ItemsView.ItemsSource = items;
            EmptyLabel.IsVisible = items.Count == 0;
        }
    }
}
