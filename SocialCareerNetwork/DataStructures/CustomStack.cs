using System;

namespace SocialCareerNetwork.DataStructures
{
    /// <summary>
    /// LIFO (Last-In-First-Out) prensibiyle çalışan, LINQ kullanılmadan sıfırdan geliştirilmiş generic yığın veri yapısı.
    /// DFS gezintisi ve bağlantı istekleri geri alma (Undo) mekanizmalarında kullanılır.
    /// </summary>
    /// <typeparam name="T">Yığında saklanacak veri tipi.</typeparam>
    public class CustomStack<T>
    {
        private T[] _items;
        private int _top;
        private const int DefaultCapacity = 16;

        /// <summary>
        /// Varsayılan başlangıç kapasitesi ile yeni bir CustomStack örneği oluşturur.
        /// </summary>
        public CustomStack()
        {
            _items = new T[DefaultCapacity];
            _top = -1;
        }

        /// <summary>
        /// Belirtilen başlangıç kapasitesi ile yeni bir CustomStack örneği oluşturur.
        /// </summary>
        /// <param name="capacity">Başlangıç dizi kapasitesi.</param>
        public CustomStack(int capacity)
        {
            if (capacity <= 0)
            {
                capacity = DefaultCapacity;
            }
            _items = new T[capacity];
            _top = -1;
        }

        /// <summary>
        /// Yığındaki mevcut eleman sayısını döndürür. Zaman karmaşıklığı: O(1).
        /// </summary>
        public int Count => _top + 1;

        /// <summary>
        /// Yığının boş olup olmadığını kontrol eder. Zaman karmaşıklığı: O(1).
        /// </summary>
        public bool IsEmpty => _top == -1;

        /// <summary>
        /// Yığının en üstüne yeni bir eleman ekler. Amortize zaman karmaşıklığı: O(1).
        /// </summary>
        /// <param name="item">Eklenecek eleman.</param>
        public void Push(T item)
        {
            if (_top + 1 == _items.Length)
            {
                Resize(_items.Length * 2);
            }

            _top++;
            _items[_top] = item;
        }

        /// <summary>
        /// Yığının en üstündeki elemanı çıkarır ve döndürür. Zaman karmaşıklığı: O(1).
        /// </summary>
        /// <returns>Yığının en üstündeki eleman.</returns>
        /// <exception cref="InvalidOperationException">Yığın boşsa fırlatılır.</exception>
        public T Pop()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Yığın (Stack) boş olduğu için Pop işlemi gerçekleştirilemez.");
            }

            T poppedItem = _items[_top];
            _items[_top] = default!;
            _top--;
            return poppedItem;
        }

        /// <summary>
        /// Yığının en üstündeki elemanı çıkarmadan okur. Zaman karmaşıklığı: O(1).
        /// </summary>
        /// <returns>Yığının en üstündeki eleman.</returns>
        /// <exception cref="InvalidOperationException">Yığın boşsa fırlatılır.</exception>
        public T Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Yığın (Stack) boş olduğu için Peek işlemi gerçekleştirilemez.");
            }

            return _items[_top];
        }

        /// <summary>
        /// Yığındaki tüm elemanları temizler ve bellek referanslarını serbest bırakır. Zaman karmaşıklığı: O(N).
        /// </summary>
        public void Clear()
        {
            for (int i = 0; i <= _top; i++)
            {
                _items[i] = default!;
            }
            _top = -1;
        }

        /// <summary>
        /// Yığındaki elemanları en üstten (LIFO) en alta doğru yeni bir dizi olarak döndürür.
        /// </summary>
        /// <returns>Yığın elemanlarını içeren dizi.</returns>
        public T[] ToArray()
        {
            T[] result = new T[Count];
            int index = 0;
            for (int i = _top; i >= 0; i--)
            {
                result[index] = _items[i];
                index++;
            }
            return result;
        }

        private void Resize(int newCapacity)
        {
            T[] newArray = new T[newCapacity];
            for (int i = 0; i <= _top; i++)
            {
                newArray[i] = _items[i];
            }
            _items = newArray;
        }
    }
}