using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SocialCareerNetwork.DomainModels
{
    /// <summary>
    /// Sosyal ağ grafı üzerindeki kullanıcı düğümlerini ve 250 kişilik geniş ağ profillerini temsil eder.
    /// </summary>
    public class UserNode
    {
        /// <summary>
        /// Kullanıcının benzersiz kimliği (Örn: U1..U50 veya P1..P250).
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Kullanıcının adı ve soyadı.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Kullanıcının uzmanlık sektörü (Yapay Zeka, Oyun, Siber Güvenlik, Backend, Gömülü).
        /// </summary>
        public string Sector { get; set; } = string.Empty;

        /// <summary>
        /// Kullanıcının uzmanlık alt unvanı (Örn: Veri Bilimci, SOC Lideri).
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Kullanıcının bildiği programlama dilleri ve teknolojiler.
        /// </summary>
        public List<string> ProgrammingLanguages { get; set; } = new List<string>();

        /// <summary>
        /// Kullanıcının üye olduğu STK ve öğrenci kulüpleri.
        /// </summary>
        public List<string> Organizations { get; set; } = new List<string>();

        /// <summary>
        /// JSON dosyasında saklanan doğrudan komşu ID listesi.
        /// </summary>
        public List<string> NeighborIds { get; set; } = new List<string>();

        /// <summary>
        /// 250 kişilik geniş veri setindeki takipçi/bağlantı sayısı.
        /// </summary>
        public int FollowerCount { get; set; } = 0;

        /// <summary>
        /// Yönsüz graf üzerindeki doğrudan komşu düğüm referansları (Komşuluk Listesi).
        /// </summary>
        [JsonIgnore]
        public List<UserNode> Neighbors { get; set; } = new List<UserNode>();

        /// <summary>
        /// Graf düğümleri için komşu sayısını, 250 kişilik bağımsız profiller için FollowerCount değerini döndürür.
        /// </summary>
        [JsonIgnore]
        public int EffectiveFollowerCount => Neighbors.Count > 0 ? Neighbors.Count : FollowerCount;
    }
}