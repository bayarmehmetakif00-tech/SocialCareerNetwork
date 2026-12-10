using System;

namespace SocialCareerNetwork.DataStructures
{
    /// <summary>
    /// FIFO (First-In-First-Out) prensibiyle çalışan, dairesel dizi (Circular Buffer) tabanlı generic kuyruk veri yapısı.
    /// Garbage Collection (GC) baskısını minimize etmek üzere tasarlanmıştır. BFS ve Kahn Topolojik Sıralama algoritmalarında kullanılır.
    /// </summary>
    /// <typeparam name="T">Kuyrukta saklanacak veri tipi.</typeparam>
    public class CustomQueue<T>
    {
        private T[] _items;
        private int _head;
        private int _tail;
        private int _count;
        private const int DefaultCapacity = 16;

        /// <summary>
        /// Varsayılan başlangıç kapasitesi ile yeni bir CustomQueue örneği oluşturur.
        /// </summary>
        public CustomQueue()
        {
            _items = new T[DefaultCapacity];
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        /// <summary>
        /// Belirtilen başlangıç kapasitesi ile yeni bir CustomQueue örneği oluşturur.
        /// </summary>
        /// <param name="capacity">Başlangıç dizi kapasitesi.</param>
        public CustomQueue(int capacity)
        {
            if (capacity <= 0)
            {
                capacity = DefaultCapacity;
            }
            _items = new T[capacity];
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        /// <summary>
        /// Kuyruktaki mevcut eleman sayısını döndürür. Zaman karmaşıklığı: O(1).
        /// </summary>
        public int Count => _count;

        /// <summary>
        /// Kuyruğun boş olup olmadığını kontrol eder. Zaman karmaşıklığı: O(1).
        /// </summary>
        public bool IsEmpty => _count == 0;

        /// <summary>
        /// Kuyruğun sonuna yeni bir eleman ekler. Amortize zaman karmaşıklığı: O(1).
        /// </summary>
        /// <param name="item">Kuyruğa eklenecek eleman.</param>
        public void Enqueue(T item)
        {
            if (_count == _items.Length)
            {
                Resize(_items.Length * 2);
            }

            _items[_tail] = item;
            _tail = (_tail + 1) % _items.Length;
            _count++;
        }

        /// <summary>
        /// Kuyruğun başındaki elemanı çıkarır ve döndürür. Zaman karmaşıklığı: O(1).
        /// </summary>
        /// <returns>Kuyruğun başındaki eleman.</returns>
        /// <exception cref="InvalidOperationException">Kuyruk boşsa fırlatılır.</exception>
        public T Dequeue()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Kuyruk (Queue) boş olduğu için Dequeue işlemi gerçekleştirilemez.");
            }

            T dequeuedItem = _items[_head];
            _items[_head] = default!;
            _head = (_head + 1) % _items.Length;
            _count--;
            return dequeuedItem;
        }

        /// <summary>
        /// Kuyruğun başındaki elemanı çıkarmadan okur. Zaman karmaşıklığı: O(1).
        /// </summary>
        /// <returns>Kuyruğun başındaki eleman.</returns>
        /// <exception cref="InvalidOperationException">Kuyruk boşsa fırlatılır.</exception>
        public T Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Kuyruk (Queue) boş olduğu için Peek işlemi gerçekleştirilemez.");
            }

            return _items[_head];
        }

        /// <summary>
        /// Kuyruktaki tüm elemanları temizler ve bellek referanslarını serbest bırakır. Zaman karmaşıklığı: O(N).
        /// </summary>
        public void Clear()
        {
            for (int i = 0; i < _items.Length; i++)
            {
                _items[i] = default!;
            }
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        /// <summary>
        /// Kuyruktaki elemanları baştan sona (FIFO) sıralı bir dizi olarak döndürür.
        /// </summary>
        /// <returns>Kuyruk elemanlarını içeren dizi.</returns>
        public T[] ToArray()
        {
            T[] result = new T[_count];
            for (int i = 0; i < _count; i++)
            {
                result[i] = _items[(_head + i) % _items.Length];
            }
            return result;
        }

        private void Resize(int newCapacity)
        {
            T[] newArray = new T[newCapacity];
            for (int i = 0; i < _count; i++)
            {
                newArray[i] = _items[(_head + i) % _items.Length];
            }
            _items = newArray;
            _head = 0;
            _tail = _count;
        }
    }
}