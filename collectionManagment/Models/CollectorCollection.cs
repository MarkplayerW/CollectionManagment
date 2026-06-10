namespace collectionManagment.Models
{
    public class CollectorCollection
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public ObservableCollection<CollectionItem> Items { get; set; } = new();

        public List<CollectionItem> SortedItems()
        {
            return Items
                .OrderBy(item => item.Name)
                .ToList();
        }
    }
}
