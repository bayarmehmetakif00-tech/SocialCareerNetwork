using System.Collections.Generic;
using SocialCareerNetwork.DomainModels;

namespace SocialCareerNetwork.DataStructures
{
    /// <summary>
    /// Önek ağacı (Trie) üzerindeki her bir karakter düğümünü temsil eder.
    /// </summary>
    public class TrieNode
    {
        /// <summary>
        /// Mevcut karakterden sonra gelen alt karakter düğümlerinin haritası.
        /// </summary>
        public Dictionary<char, TrieNode> Children { get; set; } = new Dictionary<char, TrieNode>();

        /// <summary>
        /// Bu düğümün tam bir kullanıcı isminin son karakteri olup olmadığını belirtir.
        /// </summary>
        public bool IsEndOfWord { get; set; } = false;

        /// <summary>
        /// Bu isimle eşleşen kullanıcı düğümlerinin listesi (Aynı isimli kullanıcılar desteklenir).
        /// </summary>
        public List<UserNode> AssociatedUsers { get; set; } = new List<UserNode>();
    }

    /// <summary>
    /// Anlık (real-time) önek tabanlı kullanıcı ismi araması için sıfırdan geliştirilmiş Trie veri yapısı.
    /// Zaman Karmaşıklığı: Ekleme ve Arama O(L) (L: kelime uzunluğu).
    /// </summary>
    public class CustomTrie
    {
        private readonly TrieNode _root = new TrieNode();

        /// <summary>
        /// Kullanıcı ismini karakter karakter Trie ağacına ekler ve kullanıcı referansını son düğüme bağlar.
        /// </summary>
        /// <param name="name">Eklenecek kullanıcının adı.</param>
        /// <param name="user">İsme karşılık gelen UserNode nesnesi.</param>
        public void Insert(string name, UserNode user)
        {
            if (string.IsNullOrWhiteSpace(name) || user == null)
            {
                return;
            }

            TrieNode current = _root;
            string normalizedName = name.ToLowerInvariant();

            for (int i = 0; i < normalizedName.Length; i++)
            {
                char ch = normalizedName[i];
                if (!current.Children.TryGetValue(ch, out TrieNode? nextNode))
                {
                    nextNode = new TrieNode();
                    current.Children[ch] = nextNode;
                }
                current = nextNode;
            }

            current.IsEndOfWord = true;

            // Aynı kullanıcının mükerrer eklenmesini önle
            bool alreadyExists = false;
            for (int i = 0; i < current.AssociatedUsers.Count; i++)
            {
                if (current.AssociatedUsers[i].Id == user.Id)
                {
                    alreadyExists = true;
                    break;
                }
            }

            if (!alreadyExists)
            {
                current.AssociatedUsers.Add(user);
            }
        }

        /// <summary>
        /// Verilen önek (prefix) ile başlayan tüm kullanıcıları O(L) sürede bulup döndürür.
        /// </summary>
        /// <param name="prefix">Arama kutusuna yazılan metin öneki.</param>
        /// <returns>Önekle eşleşen UserNode listesi.</returns>
        public List<UserNode> SearchPrefix(string prefix)
        {
            if (string.IsNullOrEmpty(prefix))
            {
                return CollectAllUsers(_root);
            }

            TrieNode current = _root;
            string normalizedPrefix = prefix.ToLowerInvariant();

            for (int i = 0; i < normalizedPrefix.Length; i++)
            {
                char ch = normalizedPrefix[i];
                if (!current.Children.TryGetValue(ch, out TrieNode? nextNode))
                {
                    return new List<UserNode>();
                }
                current = nextNode;
            }

            return CollectAllUsers(current);
        }

        /// <summary>
        /// Belirtilen Trie düğümünün alt ağacındaki tüm kullanıcıları derinlemesine tarayarak toplar.
        /// </summary>
        /// <param name="node">Başlangıç Trie düğümü.</param>
        /// <returns>Alt ağaçta bulunan tüm kullanıcıların listesi.</returns>
        private List<UserNode> CollectAllUsers(TrieNode node)
        {
            List<UserNode> results = new List<UserNode>();

            if (node.IsEndOfWord)
            {
                for (int i = 0; i < node.AssociatedUsers.Count; i++)
                {
                    results.Add(node.AssociatedUsers[i]);
                }
            }

            foreach (TrieNode child in node.Children.Values)
            {
                List<UserNode> childUsers = CollectAllUsers(child);
                for (int i = 0; i < childUsers.Count; i++)
                {
                    results.Add(childUsers[i]);
                }
            }

            return results;
        }

        /// <summary>
        /// Memory Reset işlemi sırasında Trie ağacındaki tüm düğümleri temizler.
        /// </summary>
        public void Clear()
        {
            _root.Children.Clear();
            _root.IsEndOfWord = false;
            _root.AssociatedUsers.Clear();
        }
    }
}