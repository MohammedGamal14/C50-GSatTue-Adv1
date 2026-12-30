namespace Adv1
{
    #region Helper types
    public class Container<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T? Get(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                return default;
            }
            return items[index];
        }
    }
    public class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
    public interface IRepository<T>
    {
        void Add(T item);
        T? GetById(int id);
        IEnumerable<T> GetAll();
        bool Remove(T item);
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
    }

    public class BookRepository : IRepository<Book>
    {
        private List<Book> books = new List<Book>();

        public void Add(Book item) { books.Add(item); }

        public Book? GetById(int id)
        {
            foreach (Book currentBook in books)
            {
                if (currentBook.Id == id)
                {
                    return currentBook;
                }
            }
            return null;
        }

        public IEnumerable<Book> GetAll() { return books; }

        public bool Remove(Book item) { return books.Remove(item); }
    }
    public interface IShape
    {
        double Area();
    }

    public class Animal
    {
        public string Name { get; set; } = "Animal";
    }

    public class Dog : Animal
    {
    }

    public class Square : IShape
    {
        public double Side { get; set; } = 2;
        public double Area() { return Side * Side; }
    }
    public class SafeList<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item) { items.Add(item); }

        public T? this[int index]
        {
            get
            {
                if (index < 0 || index >= items.Count)
                {
                    return default;
                }
                return items[index];
            }
        }
    }
    public interface IProducer<out T>
    {
        T Produce();
    }

    public class AnimalProducer : IProducer<Animal>
    {
        public Animal Produce() { return new Animal(); }
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog Produce() { return new Dog(); }
    }
    public interface IConsumer<in T>
    {
        void Consume(T item);
    }

    public class AnimalConsumer : IConsumer<Animal>
    {
        public void Consume(Animal item) { Console.WriteLine("Consumed: " + item.Name); }
    }
    public class Counter<T>
    {
        public static int Count = 0;
        public Counter() { Count++; }
    }
    public class Box<T>
    {
        public T? Value { get; set; }
    }

    public class IntBox : Box<int>
    {
    }
    public class NamedBox<T> : Box<T>
    {
        public string Name { get; set; } = "";
    }
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private class CacheItem
        {
            public TValue Value;
            public DateTime ExpiresAt;

            public CacheItem(TValue value, DateTime expiresAt)
            {
                Value = value;
                ExpiresAt = expiresAt;
            }
        }

        private Dictionary<TKey, CacheItem> items = new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, TimeSpan lifetime)
        {
            items[key] = new CacheItem(value, DateTime.Now.Add(lifetime));
        }
        public TValue? Get(TKey key)
        {
            if (!items.TryGetValue(key, out CacheItem? cacheItem))
            {
                return default;
            }

            if (DateTime.Now >= cacheItem.ExpiresAt)
            {
                items.Remove(key);
                return default;
            }

            return cacheItem.Value;
        }

        public bool Remove(TKey key)
        {
            return items.Remove(key);
        }
        public bool Contains(TKey key)
        {
            if (!items.TryGetValue(key, out CacheItem? cacheItem))
            {
                return false;
            }

            if (DateTime.Now >= cacheItem.ExpiresAt)
            {
                items.Remove(key);
                return false;
            }

            return true;
        }
    }
    #endregion


    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
