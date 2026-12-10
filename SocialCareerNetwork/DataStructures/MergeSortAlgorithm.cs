using System;
using SocialCareerNetwork.DomainModels;

namespace SocialCareerNetwork.DataStructures
{
    /// <summary>
    /// 250 kişilik kullanıcı dizisini takipçi sayısına (FollowerCount) göre O(N log N) sürede
    /// artan sırada sıralayan manuel MergeSort ve Fisher-Yates Shuffle sınıfıdır.
    /// </summary>
    public class MergeSortAlgorithm
    {
        /// <summary>
        /// Diziyi takipçi sayısına göre küçükten büyüğe (Ascending) sıralar.
        /// Böylece Binary Search artan sıra üzerinde çalışırken Top 10 Lider Tablosu dizinin en yüksek ucundan alınır.
        /// </summary>
        public UserNode[] SortByFollowersAscending(UserNode[] users)
        {
            if (users == null || users.Length == 0)
            {
                return Array.Empty<UserNode>();
            }

            UserNode[] copy = new UserNode[users.Length];
            for (int i = 0; i < users.Length; i++)
            {
                copy[i] = users[i];
            }

            if (copy.Length > 1)
            {
                UserNode[] temp = new UserNode[copy.Length];
                MergeSortRecursive(copy, temp, 0, copy.Length - 1);
            }

            return copy;
        }

        /// <summary>
        /// Artan sıralanmış dizinin en yüksek takipçili son 10 elemanını büyükten küçüğe Top 10 Lider Tablosu olarak döndürür.
        /// </summary>
        public UserNode[] GetTop10Leaderboard(UserNode[] ascendingSortedUsers)
        {
            if (ascendingSortedUsers == null || ascendingSortedUsers.Length == 0)
            {
                return Array.Empty<UserNode>();
            }

            int count = ascendingSortedUsers.Length < 10 ? ascendingSortedUsers.Length : 10;
            UserNode[] top10 = new UserNode[count];

            int idx = 0;
            for (int i = ascendingSortedUsers.Length - 1; i >= ascendingSortedUsers.Length - count; i--)
            {
                top10[idx] = ascendingSortedUsers[i];
                idx++;
            }

            return top10;
        }

        /// <summary>
        /// Fisher-Yates algoritması ile 250 kişilik diziyi O(N) sürede rastgele karıştırır.
        /// </summary>
        public void ShuffleFisherYates(UserNode[] users)
        {
            if (users == null || users.Length <= 1)
            {
                return;
            }

            Random rng = new Random();
            for (int i = users.Length - 1; i > 0; i--)
            {
                int j = rng.Next(0, i + 1);
                UserNode temp = users[i];
                users[i] = users[j];
                users[j] = temp;
            }
        }

        private void MergeSortRecursive(UserNode[] array, UserNode[] temp, int left, int right)
        {
            if (left >= right)
            {
                return;
            }

            int mid = left + (right - left) / 2;
            MergeSortRecursive(array, temp, left, mid);
            MergeSortRecursive(array, temp, mid + 1, right);
            Merge(array, temp, left, mid, right);
        }

        private void Merge(UserNode[] array, UserNode[] temp, int left, int mid, int right)
        {
            for (int i = left; i <= right; i++)
            {
                temp[i] = array[i];
            }

            int iLeft = left;
            int iRight = mid + 1;
            int k = left;

            while (iLeft <= mid && iRight <= right)
            {
                if (temp[iLeft].EffectiveFollowerCount <= temp[iRight].EffectiveFollowerCount)
                {
                    array[k] = temp[iLeft];
                    iLeft++;
                }
                else
                {
                    array[k] = temp[iRight];
                    iRight++;
                }
                k++;
            }

            while (iLeft <= mid)
            {
                array[k] = temp[iLeft];
                iLeft++;
                k++;
            }

            while (iRight <= right)
            {
                array[k] = temp[iRight];
                iRight++;
                k++;
            }
        }
    }
}