using System.Collections.Generic;
using SocialCareerNetwork.DomainModels;

namespace SocialCareerNetwork.DataStructures
{
    /// <summary>
    /// Binary Search işleminin sonucunu ve eşleşen benzersiz kullanıcı listesini taşır.
    /// </summary>
    public class BinarySearchResult
    {
        public bool IsFound { get; set; }
        public bool IsLocked { get; set; }
        public int ComparisonsCount { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<UserNode> MatchedUsers { get; set; } = new List<UserNode>();
        public List<string> TraceLogs { get; set; } = new List<string>();
    }

    /// <summary>
    /// MergeSort ile sıralanmış 250 kişilik dizi üzerinde O(log N) zaman karmaşıklığı ile
    /// takipçi sayısına göre ikili arama gerçekleştiren sınıftır.
    /// </summary>
    public class BinarySearchAlgorithm
    {
        public BinarySearchResult SearchByFollowerCount(UserNode[] users, int targetFollowerCount, bool isSorted)
        {
            BinarySearchResult result = new BinarySearchResult();

            if (!isSorted)
            {
                result.IsLocked = true;
                result.IsFound = false;
                result.Message = "Binary Search kilitli. Önce '[MergeSort ile Sırala]' butonuna basın.";
                return result;
            }

            if (users == null || users.Length == 0)
            {
                result.IsFound = false;
                result.Message = "250 kişilik kullanıcı dizisi boş.";
                return result;
            }

            int low = 0;
            int high = users.Length - 1;
            int step = 0;
            int foundIndex = -1;

            while (low <= high)
            {
                step++;
                int mid = low + (high - low) / 2;
                int midVal = users[mid].EffectiveFollowerCount;

                if (midVal == targetFollowerCount)
                {
                    foundIndex = mid;
                    break;
                }
                else if (midVal < targetFollowerCount)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            result.ComparisonsCount = step;

            if (foundIndex == -1)
            {
                result.IsFound = false;
                result.Message = $"{targetFollowerCount} takipçiye sahip kullanıcı bulunamadı ({step} karşılaştırma).";
                return result;
            }

            // Aynı takipçi sayısına sahip komşu indekslerdeki tüm eşleşen kullanıcıları topla
            int leftCursor = foundIndex;
            while (leftCursor - 1 >= 0 && users[leftCursor - 1].EffectiveFollowerCount == targetFollowerCount)
            {
                leftCursor--;
            }

            int rightCursor = foundIndex;
            while (rightCursor + 1 < users.Length && users[rightCursor + 1].EffectiveFollowerCount == targetFollowerCount)
            {
                rightCursor++;
            }

            for (int i = leftCursor; i <= rightCursor; i++)
            {
                result.MatchedUsers.Add(users[i]);
            }

            result.IsFound = true;
            result.Message = $"{targetFollowerCount} takipçiye sahip {result.MatchedUsers.Count} benzersiz kullanıcı {step} karşılaştırmada bulundu.";
            return result;
        }
    }
}