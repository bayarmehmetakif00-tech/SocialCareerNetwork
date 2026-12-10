using System;
using System.Collections.Generic;
using SocialCareerNetwork.DomainModels;

namespace SocialCareerNetwork.DataStructures
{
    /// <summary>
    /// Animasyonlu DFS sırasında ziyaret edilen her düğümün ada indeksini, rengini ve adım bilgisini tutar.
    /// </summary>
    public class DfsIslandStep
    {
        public int StepNumber { get; set; }
        public int IslandIndex { get; set; }
        public string IslandSector { get; set; } = string.Empty;
        public string? FromNodeId { get; set; }
        public string ToNodeId { get; set; } = string.Empty;
        public string ToNodeName { get; set; } = string.Empty;
        public bool IsBacktrackJump { get; set; }
    }

    /// <summary>
    /// 5 sektörel adanın tamamını gezen DFS sonucunu ve ada bazlı özet logları taşır.
    /// </summary>
    public class DfsIslandsResult
    {
        public int IslandCount { get; set; }
        public int FilteredBridgeEdgesCount { get; set; }
        public List<DfsIslandStep> AnimationSteps { get; set; } = new List<DfsIslandStep>();
        public List<string> IslandSummaries { get; set; } = new List<string>();
    }

    /// <summary>
    /// 50 kişilik çekirdek sosyal ağı Komşuluk Listesi (Adjacency List) ile modelleyen Yönsüz Graf yapısı.
    /// </summary>
    public class CustomGraph
    {
        private readonly Dictionary<string, UserNode> _nodes = new Dictionary<string, UserNode>();

        public int UserCount => _nodes.Count;
        public IReadOnlyDictionary<string, UserNode> Nodes => _nodes;

        public void AddUser(UserNode user)
        {
            if (user == null || string.IsNullOrWhiteSpace(user.Id))
            {
                return;
            }

            if (!_nodes.ContainsKey(user.Id))
            {
                _nodes[user.Id] = user;
            }
        }

        public UserNode? GetUser(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }
            _nodes.TryGetValue(userId, out UserNode? user);
            return user;
        }

        public bool AddEdge(string sourceId, string targetId)
        {
            if (string.IsNullOrWhiteSpace(sourceId) || string.IsNullOrWhiteSpace(targetId) || sourceId == targetId)
            {
                return false;
            }

            if (!_nodes.TryGetValue(sourceId, out UserNode? sourceNode) ||
                !_nodes.TryGetValue(targetId, out UserNode? targetNode))
            {
                return false;
            }

            for (int i = 0; i < sourceNode.Neighbors.Count; i++)
            {
                if (sourceNode.Neighbors[i].Id == targetId)
                {
                    return false;
                }
            }

            sourceNode.Neighbors.Add(targetNode);
            targetNode.Neighbors.Add(sourceNode);

            if (!ContainsString(sourceNode.NeighborIds, targetId))
            {
                sourceNode.NeighborIds.Add(targetId);
            }
            if (!ContainsString(targetNode.NeighborIds, sourceId))
            {
                targetNode.NeighborIds.Add(sourceId);
            }

            return true;
        }

        public bool RemoveEdge(string sourceId, string targetId)
        {
            if (!_nodes.TryGetValue(sourceId, out UserNode? sourceNode) ||
                !_nodes.TryGetValue(targetId, out UserNode? targetNode))
            {
                return false;
            }

            bool removed1 = RemoveNeighborById(sourceNode, targetId);
            bool removed2 = RemoveNeighborById(targetNode, sourceId);
            sourceNode.NeighborIds.Remove(targetId);
            targetNode.NeighborIds.Remove(sourceId);
            return removed1 && removed2;
        }

        /// <summary>
        /// BFS (Breadth-First Search) ile iki kullanıcı arasındaki en kısa tanışma yolunu O(V + E) sürede bulur.
        /// </summary>
        public List<UserNode> BFS_ShortestPath(string startId, string targetId)
        {
            List<UserNode> path = new List<UserNode>();

            if (!_nodes.TryGetValue(startId, out UserNode? startNode) ||
                !_nodes.TryGetValue(targetId, out UserNode? targetNode))
            {
                return path;
            }

            if (startId == targetId)
            {
                path.Add(startNode);
                return path;
            }

            CustomQueue<UserNode> queue = new CustomQueue<UserNode>(_nodes.Count);
            HashSet<string> visited = new HashSet<string>();
            Dictionary<string, string> parentMap = new Dictionary<string, string>();

            visited.Add(startNode.Id);
            queue.Enqueue(startNode);
            bool found = false;

            while (!queue.IsEmpty)
            {
                UserNode current = queue.Dequeue();
                if (current.Id == targetId)
                {
                    found = true;
                    break;
                }

                for (int i = 0; i < current.Neighbors.Count; i++)
                {
                    UserNode neighbor = current.Neighbors[i];
                    if (!visited.Contains(neighbor.Id))
                    {
                        visited.Add(neighbor.Id);
                        parentMap[neighbor.Id] = current.Id;
                        queue.Enqueue(neighbor);
                    }
                }
            }

            if (!found)
            {
                return path;
            }

            List<UserNode> reversed = new List<UserNode>();
            string cursor = targetId;
            while (cursor != startId)
            {
                reversed.Add(_nodes[cursor]);
                cursor = parentMap[cursor];
            }
            reversed.Add(startNode);

            for (int i = reversed.Count - 1; i >= 0; i--)
            {
                path.Add(reversed[i]);
            }

            return path;
        }

        /// <summary>
        /// Dominant Sektör Filtreli DFS:
        /// Her düğümün en çok bağlantısı olduğu dominant sektörü hesaplar, sektörler arası köprü kenarlarını geçici olarak maskeler,
        /// seçilen başlangıç düğümünden başlayarak 1. adayı derinlemesine tarar, bitince backtrack yapıp 2., 3., 4. ve 5. izole
        /// sektörel adalara geçerek tüm 5 adayı farklı renklerde işaretler.
        /// Zaman Karmaşıklığı: O(V + E).
        /// </summary>
        public DfsIslandsResult DFS_DominantSectorIslands(string? preferredStartId = null)
        {
            DfsIslandsResult result = new DfsIslandsResult();
            if (_nodes.Count == 0)
            {
                return result;
            }

            // 1. Her düğümün dominant sektörünü (kendi sektörü ve komşularının ağırlıklı sektörü) belirle
            Dictionary<string, string> dominantSectorMap = new Dictionary<string, string>(_nodes.Count);
            foreach (UserNode user in _nodes.Values)
            {
                dominantSectorMap[user.Id] = ComputeDominantSector(user);
            }

            // 2. Sektörler arası köprü kenar sayısını hesapla
            HashSet<string> countedBridges = new HashSet<string>();
            foreach (UserNode user in _nodes.Values)
            {
                string userDom = dominantSectorMap[user.Id];
                for (int i = 0; i < user.Neighbors.Count; i++)
                {
                    UserNode neighbor = user.Neighbors[i];
                    string neighborDom = dominantSectorMap[neighbor.Id];
                    if (!string.Equals(userDom, neighborDom, StringComparison.OrdinalIgnoreCase))
                    {
                        string key = string.CompareOrdinal(user.Id, neighbor.Id) < 0
                            ? $"{user.Id}|{neighbor.Id}"
                            : $"{neighbor.Id}|{user.Id}";
                        countedBridges.Add(key);
                    }
                }
            }
            result.FilteredBridgeEdgesCount = countedBridges.Count;

            // 3. Ziyaret sırasını oluştur (Varsa kullanıcının seçtiği başlangıç düğümü ilk sırada)
            List<UserNode> traversalCandidates = new List<UserNode>(_nodes.Count);
            if (!string.IsNullOrWhiteSpace(preferredStartId) && _nodes.TryGetValue(preferredStartId, out UserNode? firstNode))
            {
                traversalCandidates.Add(firstNode);
            }
            foreach (UserNode user in _nodes.Values)
            {
                if (preferredStartId == null || user.Id != preferredStartId)
                {
                    traversalCandidates.Add(user);
                }
            }

            HashSet<string> visited = new HashSet<string>();
            int stepCounter = 1;
            int islandCounter = 0;

            for (int c = 0; c < traversalCandidates.Count; c++)
            {
                UserNode seed = traversalCandidates[c];
                if (visited.Contains(seed.Id))
                {
                    continue;
                }

                islandCounter++;
                string islandSector = dominantSectorMap[seed.Id];
                List<string> islandOrderIds = new List<string>();

                CustomStack<(UserNode Node, string? ParentId)> stack = new CustomStack<(UserNode, string?)>(_nodes.Count);
                stack.Push((seed, null));

                while (!stack.IsEmpty)
                {
                    var currentEntry = stack.Pop();
                    UserNode current = currentEntry.Node;

                    if (visited.Contains(current.Id))
                    {
                        continue;
                    }

                    visited.Add(current.Id);
                    islandOrderIds.Add(current.Id);

                    result.AnimationSteps.Add(new DfsIslandStep
                    {
                        StepNumber = stepCounter++,
                        IslandIndex = islandCounter,
                        IslandSector = islandSector,
                        FromNodeId = currentEntry.ParentId,
                        ToNodeId = current.Id,
                        ToNodeName = current.Name,
                        IsBacktrackJump = currentEntry.ParentId == null && islandCounter > 1
                    });

                    // Yalnızca dominant sektörü eşleşen komşular üzerinden derine in
                    for (int i = current.Neighbors.Count - 1; i >= 0; i--)
                    {
                        UserNode neighbor = current.Neighbors[i];
                        if (!visited.Contains(neighbor.Id) &&
                            string.Equals(dominantSectorMap[neighbor.Id], islandSector, StringComparison.OrdinalIgnoreCase))
                        {
                            stack.Push((neighbor, current.Id));
                        }
                    }
                }

                string chainText = string.Join(" -> ", islandOrderIds);
                result.IslandSummaries.Add($"Ada {islandCounter} ({islandSector}): {islandOrderIds.Count} kişi | DFS sırası: {chainText}");
            }

            result.IslandCount = islandCounter;
            return result;
        }

        /// <summary>
        /// +5/+3/+3 Çok Kriterli Arkadaş Öneri Motoru:
        /// Ortak Arkadaş: +5 Puan, Ortak Dil: +3 Puan, Ortak STK/Kulüp: +3 Puan.
        /// </summary>
        public List<RecommendationResult> GetRecommendations(string targetUserId, int limit = 8)
        {
            List<RecommendationResult> recommendations = new List<RecommendationResult>();

            if (!_nodes.TryGetValue(targetUserId, out UserNode? targetUser))
            {
                return recommendations;
            }

            HashSet<string> excludedIds = new HashSet<string>();
            excludedIds.Add(targetUser.Id);
            for (int i = 0; i < targetUser.Neighbors.Count; i++)
            {
                excludedIds.Add(targetUser.Neighbors[i].Id);
            }

            foreach (UserNode candidate in _nodes.Values)
            {
                if (excludedIds.Contains(candidate.Id))
                {
                    continue;
                }

                int commonFriends = 0;
                for (int i = 0; i < candidate.Neighbors.Count; i++)
                {
                    string nId = candidate.Neighbors[i].Id;
                    if (nId != targetUser.Id && excludedIds.Contains(nId))
                    {
                        commonFriends++;
                    }
                }

                int commonLangs = CountCommonStrings(targetUser.ProgrammingLanguages, candidate.ProgrammingLanguages);
                int commonOrgs = CountCommonStrings(targetUser.Organizations, candidate.Organizations);
                int totalScore = (commonFriends * 5) + (commonLangs * 3) + (commonOrgs * 3);

                if (totalScore > 0)
                {
                    recommendations.Add(new RecommendationResult
                    {
                        Candidate = candidate,
                        TotalScore = totalScore,
                        CommonFriendsCount = commonFriends,
                        CommonLanguagesCount = commonLangs,
                        CommonOrganizationsCount = commonOrgs
                    });
                }
            }

            // Manuel sıralama: Puan büyükten küçüğe, eşitlikte isim A-Z
            for (int i = 1; i < recommendations.Count; i++)
            {
                RecommendationResult key = recommendations[i];
                int j = i - 1;
                while (j >= 0 && IsRecommendationLower(recommendations[j], key))
                {
                    recommendations[j + 1] = recommendations[j];
                    j--;
                }
                recommendations[j + 1] = key;
            }

            if (limit > 0 && recommendations.Count > limit)
            {
                List<RecommendationResult> trimmed = new List<RecommendationResult>(limit);
                for (int i = 0; i < limit; i++)
                {
                    trimmed.Add(recommendations[i]);
                }
                return trimmed;
            }

            return recommendations;
        }

        public void Clear()
        {
            foreach (UserNode user in _nodes.Values)
            {
                user.Neighbors.Clear();
            }
            _nodes.Clear();
        }

        private string ComputeDominantSector(UserNode user)
        {
            Dictionary<string, int> sectorCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(user.Sector))
            {
                sectorCounts[user.Sector] = 2; // Kullanıcının kendi sektörü +2 taban ağırlığa sahiptir
            }

            for (int i = 0; i < user.Neighbors.Count; i++)
            {
                string s = user.Neighbors[i].Sector;
                if (string.IsNullOrWhiteSpace(s))
                {
                    continue;
                }
                if (sectorCounts.ContainsKey(s))
                {
                    sectorCounts[s]++;
                }
                else
                {
                    sectorCounts[s] = 1;
                }
            }

            string bestSector = user.Sector;
            int maxCount = -1;
            foreach (KeyValuePair<string, int> kv in sectorCounts)
            {
                if (kv.Value > maxCount)
                {
                    maxCount = kv.Value;
                    bestSector = kv.Key;
                }
            }
            return bestSector;
        }

        private int CountCommonStrings(List<string> listA, List<string> listB)
        {
            int count = 0;
            for (int i = 0; i < listA.Count; i++)
            {
                for (int j = 0; j < listB.Count; j++)
                {
                    if (string.Equals(listA[i], listB[j], StringComparison.OrdinalIgnoreCase))
                    {
                        count++;
                        break;
                    }
                }
            }
            return count;
        }

        private bool IsRecommendationLower(RecommendationResult left, RecommendationResult right)
        {
            if (left.TotalScore < right.TotalScore)
            {
                return true;
            }
            if (left.TotalScore == right.TotalScore)
            {
                return string.Compare(left.Candidate.Name, right.Candidate.Name, StringComparison.OrdinalIgnoreCase) > 0;
            }
            return false;
        }

        private bool ContainsString(List<string> list, string value)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == value)
                {
                    return true;
                }
            }
            return false;
        }

        private bool RemoveNeighborById(UserNode node, string neighborId)
        {
            for (int i = 0; i < node.Neighbors.Count; i++)
            {
                if (node.Neighbors[i].Id == neighborId)
                {
                    node.Neighbors.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
    }
}