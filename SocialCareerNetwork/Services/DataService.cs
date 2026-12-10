using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using SocialCareerNetwork.DataStructures;
using SocialCareerNetwork.DomainModels;

namespace SocialCareerNetwork.Services
{
    public class DataService
    {
        private readonly string _dataDirectory;
        private readonly string _users50Path;
        private readonly string _users250Path;
        private readonly string _skillsPath;

        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        // MODÜL 1: 50 Kişilik Çekirdek Ağ (Yönsüz Graf)
        public CustomGraph CoreGraph50 { get; } = new CustomGraph();

        // MODÜL 2: 250 Kişilik Benzersiz Geniş Ağ (Tamamen İzole Benchmark Kümesi)
        public UserNode[] WideUsers250 { get; private set; } = Array.Empty<UserNode>();
        public CustomTrie WideTrie250 { get; } = new CustomTrie();
        public MergeSortAlgorithm MergeSorter { get; } = new MergeSortAlgorithm();
        public BinarySearchAlgorithm BinarySearcher { get; } = new BinarySearchAlgorithm();
        public bool IsWideArraySorted { get; private set; } = false;

        // MODÜL 3: 10 Uzmanlık Alanlı Yetenek DAG & FIFO Öğrenim Kuyruğu
        public SkillDAG SkillHierarchy { get; } = new SkillDAG();
        public CustomQueue<SkillNode> ActiveLearningQueue { get; private set; } = new CustomQueue<SkillNode>();
        public int TotalRoadmapStepsCount { get; private set; } = 0;
        public int CompletedRoadmapStepsCount { get; private set; } = 0;
        public string ActiveTargetSpecialization { get; private set; } = "Henüz Seçilmedi";

        // MODÜL 4: LIFO İstek Yığıtı (Sabit Hedef: Mehmet Yılmaz)
        public RequestService Requests { get; } = new RequestService();

        public DataService(string contentRootPath)
        {
            _dataDirectory = Path.Combine(contentRootPath, "Data");
            _users50Path = Path.Combine(_dataDirectory, "users_50.json");
            _users250Path = Path.Combine(_dataDirectory, "users_250.json");
            _skillsPath = Path.Combine(_dataDirectory, "skills.json");

            if (!Directory.Exists(_dataDirectory))
            {
                Directory.CreateDirectory(_dataDirectory);
            }

            FullMemoryReset();
        }

        public void FullMemoryReset()
        {
            LoadCoreGraph50FromJson();
            LoadWideUsers250FromJson();
            LoadSkillsDagFromJson();

            ActiveLearningQueue.Clear();
            TotalRoadmapStepsCount = 0;
            CompletedRoadmapStepsCount = 0;
            ActiveTargetSpecialization = "Henüz Seçilmedi";

            // 250 kişilik havuzdan 7 derin kopya (Deep Copy) aday ile Modül 4'ü başlat
            Requests.InitializeDefaultState(WideUsers250);
        }

        private void LoadCoreGraph50FromJson()
        {
            CoreGraph50.Clear();

            if (!File.Exists(_users50Path))
            {
                return;
            }

            string json = File.ReadAllText(_users50Path, Encoding.UTF8);
            List<UserNode>? users = JsonSerializer.Deserialize<List<UserNode>>(json, _jsonOptions);
            if (users == null)
            {
                return;
            }

            for (int i = 0; i < users.Count; i++)
            {
                CoreGraph50.AddUser(users[i]);
            }

            for (int i = 0; i < users.Count; i++)
            {
                UserNode user = users[i];
                for (int j = 0; j < user.NeighborIds.Count; j++)
                {
                    CoreGraph50.AddEdge(user.Id, user.NeighborIds[j]);
                }
            }
        }

        private void LoadWideUsers250FromJson()
        {
            WideTrie250.Clear();

            bool needsRegeneration = !File.Exists(_users250Path);
            List<UserNode>? users = null;

            if (!needsRegeneration)
            {
                string json = File.ReadAllText(_users250Path, Encoding.UTF8);
                users = JsonSerializer.Deserialize<List<UserNode>>(json, _jsonOptions);

                if (users == null || users.Count != 250 || HasDuplicateNames(users))
                {
                    needsRegeneration = true;
                }
            }

            if (needsRegeneration)
            {
                GenerateAndWriteUsers250Json();
                string freshJson = File.ReadAllText(_users250Path, Encoding.UTF8);
                users = JsonSerializer.Deserialize<List<UserNode>>(freshJson, _jsonOptions);
            }

            if (users == null || users.Count == 0)
            {
                WideUsers250 = Array.Empty<UserNode>();
                IsWideArraySorted = false;
                return;
            }

            WideUsers250 = new UserNode[users.Count];
            for (int i = 0; i < users.Count; i++)
            {
                WideUsers250[i] = users[i];
                WideTrie250.Insert(users[i].Name, users[i]);
            }

            IsWideArraySorted = false;
        }

        private bool HasDuplicateNames(List<UserNode> users)
        {
            HashSet<string> seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < users.Count; i++)
            {
                if (!seenNames.Add(users[i].Name.Trim()))
                {
                    return true;
                }
            }
            return false;
        }

        private void LoadSkillsDagFromJson()
        {
            SkillHierarchy.Clear();

            if (!File.Exists(_skillsPath))
            {
                return;
            }

            string json = File.ReadAllText(_skillsPath, Encoding.UTF8);
            List<SkillNode>? skills = JsonSerializer.Deserialize<List<SkillNode>>(json, _jsonOptions);

            if (skills == null)
            {
                return;
            }

            for (int i = 0; i < skills.Count; i++)
            {
                SkillHierarchy.AddSkill(skills[i]);
            }

            for (int i = 0; i < skills.Count; i++)
            {
                SkillNode skill = skills[i];
                for (int j = 0; j < skill.PrerequisiteIds.Count; j++)
                {
                    SkillHierarchy.AddDependency(skill.PrerequisiteIds[j], skill.SkillId);
                }
            }
        }

        public UserNode[] SortWideUsersWithMergeSort()
        {
            WideUsers250 = MergeSorter.SortByFollowersAscending(WideUsers250);
            IsWideArraySorted = true;
            return MergeSorter.GetTop10Leaderboard(WideUsers250);
        }

        public void ShuffleAndResetWideUsers()
        {
            MergeSorter.ShuffleFisherYates(WideUsers250);
            IsWideArraySorted = false;
        }

        public BinarySearchResult SearchWideUsersBinary(int targetFollowerCount)
        {
            return BinarySearcher.SearchByFollowerCount(WideUsers250, targetFollowerCount, IsWideArraySorted);
        }

        public KahnRoadmapResult BuildAndEnqueueRoadmap(string targetSpecialization)
        {
            KahnRoadmapResult result = SkillHierarchy.BuildRoadmapForSpecialization(targetSpecialization, out CustomQueue<SkillNode> queue);
            ActiveLearningQueue = queue;
            TotalRoadmapStepsCount = queue.Count;
            CompletedRoadmapStepsCount = 0;
            ActiveTargetSpecialization = result.TargetSpecialization;
            return result;
        }

        public SkillNode? DequeueNextLearningStep()
        {
            if (ActiveLearningQueue.IsEmpty)
            {
                return null;
            }

            SkillNode completed = ActiveLearningQueue.Dequeue();
            CompletedRoadmapStepsCount++;
            return completed;
        }

        public List<RequestCandidateCard> ShuffleModule4Candidates()
        {
            return Requests.PickRandom7CandidatesDeepCopy(WideUsers250);
        }

        private void GenerateAndWriteUsers250Json()
        {
            string[] firstNames =
            {
                "Ayşe", "Mehmet", "Zeynep", "Can", "Hande",
                "Ceren", "Defne", "Ezgi", "Aslı", "Büşra",
                "Ahmet", "Emre", "Elif", "Burak", "Selin",
                "Caner", "Merve", "Kerem", "Deniz", "Ece",
                "Kaan", "İrem", "Tolga", "Onur", "Dilara"
            };

            string[] lastNames =
            {
                "Kurt", "Şimşek", "Şahin", "Güneş", "Doğan",
                "Kara", "Aksoy", "Yıldız", "Polat", "Aydın",
                "Kaya", "Demir", "Çelik", "Arslan", "Özdemir"
            };

            List<string> uniqueFullNames = new List<string>(firstNames.Length * lastNames.Length);
            for (int f = 0; f < firstNames.Length; f++)
            {
                for (int l = 0; l < lastNames.Length; l++)
                {
                    uniqueFullNames.Add($"{firstNames[f]} {lastNames[l]}");
                }
            }

            Random rng = new Random(2026);
            for (int i = uniqueFullNames.Count - 1; i > 0; i--)
            {
                int swapIdx = rng.Next(0, i + 1);
                string temp = uniqueFullNames[i];
                uniqueFullNames[i] = uniqueFullNames[swapIdx];
                uniqueFullNames[swapIdx] = temp;
            }

            string[] sectors = { "Yapay Zeka", "Oyun", "Siber Güvenlik", "Backend", "Gömülü" };
            string[] titles =
            {
                "Veri Bilimci", "Oyun Motoru Geliştirici", "SOC Lideri", "API Mimarı", "RTOS Mühendisi",
                "ML Mühendisi", "Grafik Programcısı", "Sızma Testi Uzmanı", "Dağıtık Sistem Uzmanı", "IoT Geliştirici"
            };

            string[][] sectorLangs =
            {
                new[] { "Python", "PyTorch", "SQL" },
                new[] { "C++", "C#", "HLSL" },
                new[] { "Python", "Bash", "C" },
                new[] { "C#", "Go", "SQL" },
                new[] { "C", "C++", "Rust" }
            };

            string[] clubs =
            {
                "İMÜ Yapay Zeka Kulübü", "İMÜ Oyun Geliştirme Topluluğu", "İMÜ Siber Güvenlik Kulübü",
                "İMÜ Yazılım Mühendisliği Topluluğu", "İMÜ Robotik ve Otonom Sistemler"
            };

            List<UserNode> generated = new List<UserNode>(250);

            for (int i = 0; i < 250; i++)
            {
                int sectorIdx = i % sectors.Length;
                string sector = sectors[sectorIdx];
                string title = titles[(i % 2 == 0) ? sectorIdx : (5 + sectorIdx)];
                int followers = (i == 37 || i == 142 || i == 211) ? 45 : rng.Next(4, 98);

                List<string> langs = new List<string>(sectorLangs[sectorIdx].Length);
                for (int k = 0; k < sectorLangs[sectorIdx].Length; k++)
                {
                    langs.Add(sectorLangs[sectorIdx][k]);
                }

                generated.Add(new UserNode
                {
                    Id = $"P-{i + 1:D3}",
                    Name = uniqueFullNames[i],
                    Sector = sector,
                    Title = title,
                    FollowerCount = followers,
                    ProgrammingLanguages = langs,
                    Organizations = new List<string> { clubs[sectorIdx] }
                });
            }

            string json = JsonSerializer.Serialize(generated, _jsonOptions);
            File.WriteAllText(_users250Path, json, Encoding.UTF8);
        }
    }
}