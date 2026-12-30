namespace Adv1
{

    #region Helper types
    // Q2: generic class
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

    // Q3: multiple type parameters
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

    // Q6: generic interface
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

    // Q10/Q11/Q12 helper types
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

    // Q14: SafeList returns default when the index is invalid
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

    // Q15: covariance (out): T is only returned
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

    // Q16: contravariance (in): T is only taken as input
    public interface IConsumer<in T>
    {
        void Consume(T item);
    }

    public class AnimalConsumer : IConsumer<Animal>
    {
        public void Consume(Animal item) { Console.WriteLine("Consumed: " + item.Name); }
    }

    // Q18: static members in generic types: one copy PER closed type
    public class Counter<T>
    {
        public static int Count = 0;
        public Counter() { Count++; }
    }

    // Q19: inheriting from a generic class
    public class Box<T>
    {
        public T? Value { get; set; }
    }

    // 1) closed type
    public class IntBox : Box<int>
    {
    }

    // 2) open type (child stays generic)
    public class NamedBox<T> : Box<T>
    {
        public string Name { get; set; } = "";
    }

    // Q20: Cache with expiration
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

        // Returns default when the key is missing or expired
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

        // False when the key is missing or the item expired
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
