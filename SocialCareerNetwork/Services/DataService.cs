using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using SocialCareerNetwork.DataStructures;
using SocialCareerNetwork.DomainModels;

namespace SocialCareerNetwork.Services
{
    /// <summary>
    /// Modül 1 (50 Kişilik Çekirdek Ağ), Modül 2 (250 Kişilik Geniş Ağ), Modül 3 (Yetenek DAG & FIFO Kuyruk)
    /// ve Modül 4 (LIFO İstek Yığıtı) katmanlarını birbirinden tamamen izole biçimde yöneten veri servisi.
    /// </summary>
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

        // MODÜL 2: 250 Kişilik Geniş Ağ (Tamamen İzole Benchmark Kümesi)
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

        // MODÜL 4: LIFO İstek Yığıtı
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

        /// <summary>
        /// Bellek üzerindeki tüm yapıları sıfırlar, geçmişi temizler ve JSON dosyalarından başlangıç durumunu yükler.
        /// </summary>
        public void FullMemoryReset()
        {
            LoadCoreGraph50FromJson();
            LoadWideUsers250FromJson();
            LoadSkillsDagFromJson();

            ActiveLearningQueue.Clear();
            TotalRoadmapStepsCount = 0;
            CompletedRoadmapStepsCount = 0;
            ActiveTargetSpecialization = "Henüz Seçilmedi";

            Requests.InitializeDefaultState();
        }

        /// <summary>
        /// Modül 1: users_50.json dosyasını okuyarak 50 düğümlü yönsüz grafı inşa eder.
        /// </summary>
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

        /// <summary>
        /// Modül 2: users_250.json dosyasını okur (dosya yoksa 250 profillik veri setini JSON olarak üretip yazar)
        /// ve Trie ağacını oluşturur. Başlangıçta dizi sırasızdır (IsWideArraySorted = false).
        /// </summary>
        private void LoadWideUsers250FromJson()
        {
            WideTrie250.Clear();

            if (!File.Exists(_users250Path))
            {
                GenerateAndWriteUsers250Json();
            }

            string json = File.ReadAllText(_users250Path, Encoding.UTF8);
            List<UserNode>? users = JsonSerializer.Deserialize<List<UserNode>>(json, _jsonOptions);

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

        /// <summary>
        /// Modül 3: skills.json dosyasını okuyarak 10 uzmanlık alanlı dallanan DAG yapısını oluşturur.
        /// </summary>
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

        /// <summary>
        /// Modül 2: 250 kişilik diziyi MergeSort ile O(N log N) sürede sıralar, Binary Search kilidini açar
        /// ve Top 10 Lider Tablosunu döndürür.
        /// </summary>
        public UserNode[] SortWideUsersWithMergeSort()
        {
            WideUsers250 = MergeSorter.SortByFollowersAscending(WideUsers250);
            IsWideArraySorted = true;
            return MergeSorter.GetTop10Leaderboard(WideUsers250);
        }

        /// <summary>
        /// Modül 2: 250 kişilik diziyi Fisher-Yates ile karıştırır ve Binary Search'ü yeniden kilitler (RE-DISABLE).
        /// </summary>
        public void ShuffleAndResetWideUsers()
        {
            MergeSorter.ShuffleFisherYates(WideUsers250);
            IsWideArraySorted = false;
        }

        /// <summary>
        /// Modül 2: Yalnızca MergeSort çalıştırıldıktan sonra aktifleşen Binary Search aramasını yürütür.
        /// </summary>
        public BinarySearchResult SearchWideUsersBinary(int targetFollowerCount)
        {
            return BinarySearcher.SearchByFollowerCount(WideUsers250, targetFollowerCount, IsWideArraySorted);
        }

        /// <summary>
        /// Modül 3: Hedef uzmanlık için Kahn algoritmasını çalıştırır ve dersleri FIFO Öğrenim Kuyruğuna Enqueue eder.
        /// </summary>
        public KahnRoadmapResult BuildAndEnqueueRoadmap(string targetSpecialization)
        {
            KahnRoadmapResult result = SkillHierarchy.BuildRoadmapForSpecialization(targetSpecialization, out CustomQueue<SkillNode> queue);
            ActiveLearningQueue = queue;
            TotalRoadmapStepsCount = queue.Count;
            CompletedRoadmapStepsCount = 0;
            ActiveTargetSpecialization = result.TargetSpecialization;
            return result;
        }

        /// <summary>
        /// Modül 3: Öğrenim kuyruğunun başındaki dersi FIFO kuralıyla Dequeue eder ve ilerlemeyi günceller.
        /// </summary>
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

        /// <summary>
        /// Güncel graf ve geniş ağ verilerini JSON formatında diske yazar.
        /// </summary>
        public void SaveAllToJson()
        {
            List<UserNode> list50 = new List<UserNode>(CoreGraph50.UserCount);
            foreach (UserNode u in CoreGraph50.Nodes.Values)
            {
                list50.Add(u);
            }
            File.WriteAllText(_users50Path, JsonSerializer.Serialize(list50, _jsonOptions), Encoding.UTF8);

            List<UserNode> list250 = new List<UserNode>(WideUsers250.Length);
            for (int i = 0; i < WideUsers250.Length; i++)
            {
                list250.Add(WideUsers250[i]);
            }
            File.WriteAllText(_users250Path, JsonSerializer.Serialize(list250, _jsonOptions), Encoding.UTF8);
        }

        private void GenerateAndWriteUsers250Json()
        {
            string[] firstNames =
            {
                "Ayşe", "Mehmet", "Zeynep", "Can", "Hande", "Ceren", "Defne", "Ezgi", "Aslı", "Büşra",
                "Ahmet", "Emre", "Elif", "Burak", "Selin", "Caner", "Merve", "Kerem", "Deniz", "Ece",
                "Kaan", "İrem", "Tolga", "Buse", "Onur", "Dilara", "Mert", "Oğuzhan", "Seda", "Hakan",
                "Gamze", "Alperen", "Nisa", "Barış", "Sinan", "Furkan", "Gizem", "Yusuf", "Melis", "Taha",
                "Aslıhan", "Batuhan", "Ebrar", "Serkan", "Arda", "Beyza", "Enes", "Sude", "İlayda", "Görkem"
            };

            string[] lastNames =
            {
                "Kurt", "Şimşek", "Şahin", "Güneş", "Doğan", "Kara", "Aksoy", "Yıldız", "Polat", "Aydın",
                "Yılmaz", "Kaya", "Demir", "Çelik", "Arslan", "Özdemir", "Korkmaz", "Öztürk", "Erdoğan", "Koç",
                "Yavuz", "Karaca", "Tekin", "Bulut", "Çetin", "Kaplan", "Özkan", "Keskin", "Taş", "Avcı"
            };

            string[] sectors = { "Yapay Zeka", "Oyun", "Siber Güvenlik", "Backend", "Gömülü" };
            string[] titles =
            {
                "Veri Bilimci", "Oyun Motoru Geliştirici", "SOC Lideri", "API Mimarı", "RTOS Mühendisi",
                "ML Mühendisi", "Grafik Programcısı", "Sızma Testi Uzmanı", "Dağıtık Sistem Uzmanı", "IoT Geliştirici"
            };

            List<UserNode> generated = new List<UserNode>(250);
            Random rng = new Random(2026); // Tekrarlanabilir deterministik dağılım

            for (int i = 0; i < 250; i++)
            {
                string fName = firstNames[i % firstNames.Length];
                string lName = lastNames[(i * 7 + i / 5) % lastNames.Length];
                string sector = sectors[i % sectors.Length];
                string title = titles[(i % 2 == 0) ? (i % 5) : (5 + (i % 5))];

                // Bazı profillere özellikle 45 takipçi atayarak Binary Search testini garanti altına al
                int followers = (i == 37 || i == 142 || i == 211) ? 45 : rng.Next(4, 96);

                generated.Add(new UserNode
                {
                    Id = $"P-{i + 1:D3}",
                    Name = $"{fName} {lName}",
                    Sector = sector,
                    Title = title,
                    FollowerCount = followers,
                    ProgrammingLanguages = new List<string> { "C#", "Python" },
                    Organizations = new List<string> { "İMÜ Bilgisayar Kulübü" }
                });
            }

            string json = JsonSerializer.Serialize(generated, _jsonOptions);
            File.WriteAllText(_users250Path, json, Encoding.UTF8);
        }
    }
}