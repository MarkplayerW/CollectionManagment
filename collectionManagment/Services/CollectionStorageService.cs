namespace collectionManagment.Services
{
    public class CollectionStorageService
    {
        private const string CollectionStart = "COLLECTION";
        private const string CollectionEnd = "ENDCOLLECTION";
        private const string ItemStart = "ITEM";
        private const string ItemEnd = "ENDITEM";

        private readonly List<CollectorCollection> collections = new();

        public static CollectionStorageService Shared { get; } = new();

        public string DataDirectory { get; }
        public string DataFilePath { get; }

        private CollectionStorageService()
        {
            DataDirectory = FileSystem.AppDataDirectory;
            DataFilePath = Path.Combine(DataDirectory, "kolekcje.txt");

            Directory.CreateDirectory(DataDirectory);
            Load();
        }

        public List<CollectorCollection> GetCollections()
        {
            return collections
                .OrderBy(collection => collection.Name)
                .ToList();
        }

        public CollectorCollection? GetCollection(string id)
        {
            return collections.FirstOrDefault(collection => collection.Id == id);
        }

        public CollectorCollection AddCollection(string name)
        {
            var collection = new CollectorCollection
            {
                Id = Guid.NewGuid().ToString(),
                Name = name.Trim()
            };

            collections.Add(collection);
            Save();
            return collection;
        }

        public void DeleteCollection(string id)
        {
            var collection = GetCollection(id);
            if (collection is null)
            {
                return;
            }

            collections.Remove(collection);
            Save();
        }

        public void AddItem(string collectionId, string name)
        {
            var collection = GetCollection(collectionId);
            if (collection is null || string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            collection.Items.Add(new CollectionItem
            {
                Id = Guid.NewGuid().ToString(),
                Name = name.Trim()
            });

            SortItems(collection);
            Save();
        }

        public void UpdateItem(string collectionId, string itemId, string name)
        {
            var collection = GetCollection(collectionId);
            var item = collection?.Items.FirstOrDefault(savedItem => savedItem.Id == itemId);
            if (collection is null || item is null || string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            item.Name = name.Trim();
            SortItems(collection);
            Save();
        }

        public void DeleteItem(string collectionId, string itemId)
        {
            var collection = GetCollection(collectionId);
            var item = collection?.Items.FirstOrDefault(savedItem => savedItem.Id == itemId);
            if (collection is null || item is null)
            {
                return;
            }

            collection.Items.Remove(item);
            Save();
        }

        private void Load()
        {
            collections.Clear();

            if (!File.Exists(DataFilePath))
            {
                Save();
                return;
            }

            CollectorCollection? currentCollection = null;
            CollectionItem? currentItem = null;

            foreach (var line in File.ReadAllLines(DataFilePath))
            {
                if (line == CollectionStart)
                {
                    currentCollection = new CollectorCollection();
                    currentItem = null;
                    continue;
                }

                if (line == CollectionEnd)
                {
                    if (currentCollection is not null)
                    {
                        collections.Add(currentCollection);
                    }

                    currentCollection = null;
                    currentItem = null;
                    continue;
                }

                if (line == ItemStart)
                {
                    currentItem = new CollectionItem();
                    continue;
                }

                if (line == ItemEnd)
                {
                    if (currentCollection is not null && currentItem is not null)
                    {
                        currentCollection.Items.Add(currentItem);
                    }

                    currentItem = null;
                    continue;
                }

                var separatorIndex = line.IndexOf('=');
                if (separatorIndex < 0)
                {
                    continue;
                }

                var key = line[..separatorIndex];
                var value = Unescape(line[(separatorIndex + 1)..]);

                if (currentItem is not null)
                {
                    ReadItemValue(currentItem, key, value);
                }
                else if (currentCollection is not null)
                {
                    ReadCollectionValue(currentCollection, key, value);
                }
            }

            foreach (var collection in collections)
            {
                SortItems(collection);
            }
        }

        private void Save()
        {
            var lines = new List<string>();

            foreach (var collection in collections.OrderBy(collection => collection.Name))
            {
                lines.Add(CollectionStart);
                lines.Add($"Id={Escape(collection.Id)}");
                lines.Add($"Name={Escape(collection.Name)}");

                foreach (var item in collection.SortedItems())
                {
                    lines.Add(ItemStart);
                    lines.Add($"Id={Escape(item.Id)}");
                    lines.Add($"Name={Escape(item.Name)}");
                    lines.Add(ItemEnd);
                }

                lines.Add(CollectionEnd);
            }

            File.WriteAllLines(DataFilePath, lines);
        }

        private static void SortItems(CollectorCollection collection)
        {
            var sortedItems = collection.SortedItems();
            collection.Items.Clear();

            foreach (var item in sortedItems)
            {
                collection.Items.Add(item);
            }
        }

        private static void ReadCollectionValue(CollectorCollection collection, string key, string value)
        {
            if (key == "Id")
            {
                collection.Id = value;
            }
            else if (key == "Name")
            {
                collection.Name = value;
            }
        }

        private static void ReadItemValue(CollectionItem item, string key, string value)
        {
            if (key == "Id")
            {
                item.Id = value;
            }
            else if (key == "Name")
            {
                item.Name = value;
            }
        }

        private static string Escape(string value)
        {
            return value
                .Replace("\\", "\\\\")
                .Replace("\r", string.Empty)
                .Replace("\n", "\\n");
        }

        private static string Unescape(string value)
        {
            var result = new List<char>();
            var escaping = false;

            foreach (var character in value)
            {
                if (escaping)
                {
                    result.Add(character == 'n' ? '\n' : character);
                    escaping = false;
                    continue;
                }

                if (character == '\\')
                {
                    escaping = true;
                    continue;
                }

                result.Add(character);
            }

            if (escaping)
            {
                result.Add('\\');
            }

            return new string(result.ToArray());
        }
    }
}
