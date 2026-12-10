using System.Collections.Generic;
using SocialCareerNetwork.DomainModels;

namespace SocialCareerNetwork.DataStructures
{
    public class BinarySearchResult
    {
        public bool IsFound { get; set; }
        public bool IsLocked { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<UserNode> MatchedUsers { get; set; } = new List<UserNode>();
        public List<string> TraceLogs { get; set; } = new List<string>();
    }

    /// <summary>
    /// MergeSort ile sıralanmış 250 kişilik dizi üzerinde O(log N) ikili arama yapan ve
    /// "Adım 1: Low=0, High=249, Mid=124 (Değer=28) -> Low=125" formatında canlı izleme günlüğü üreten sınıf.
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
                result.Message = "KİLİTLİ: Binary Search yalnızca 'MergeSort ile Sırala' butonuna basıldıktan sonra aktif olur.";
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
                    result.TraceLogs.Add($"Adım {step}: Low={low}, High={high}, Mid={mid} (Değer={midVal}) -> HEDEF BULUNDU!");
                    foundIndex = mid;
                    break;
                }
                else if (midVal < targetFollowerCount)
                {
                    int nextLow = mid + 1;
                    result.TraceLogs.Add($"Adım {step}: Low={low}, High={high}, Mid={mid} (Değer={midVal}) -> Low={nextLow}");
                    low = nextLow;
                }
                else
                {
                    int nextHigh = mid - 1;
                    result.TraceLogs.Add($"Adım {step}: Low={low}, High={high}, Mid={mid} (Değer={midVal}) -> High={nextHigh}");
                    high = nextHigh;
                }
            }

            if (foundIndex == -1)
            {
                result.IsFound = false;
                result.Message = $"{targetFollowerCount} takipçili profil bulunamadı ({step} adımda tamamlandı).";
                return result;
            }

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
            result.Message = $"{targetFollowerCount} takipçiye sahip {result.MatchedUsers.Count} profil {step} adımda bulundu.";
            return result;
        }
    }
}