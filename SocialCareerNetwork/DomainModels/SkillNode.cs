using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SocialCareerNetwork.DomainModels
{
    /// <summary>
    /// Yönlü Döngüsüz Graf (DAG) üzerindeki her bir dersi ve uzmanlık düğümünü temsil eder.
    /// </summary>
    public class SkillNode
    {
        public string SkillId { get; set; } = string.Empty;
        public string SkillName { get; set; } = string.Empty;

        /// <summary>
        /// Dersin ait olduğu kategori veya hedef uzmanlık alanı.
        /// </summary>
        public string Sector { get; set; } = string.Empty;

        /// <summary>
        /// DAG diyagramındaki sütun katmanı (0: Temel Çekirdek, 1: Ara Yetkinlik, 2: İleri Modül, 3: Hedef Uzmanlık).
        /// </summary>
        public int Tier { get; set; } = 0;

        /// <summary>
        /// Düğümün nihai bir uzmanlık hedefi olup olmadığını belirtir.
        /// </summary>
        public bool IsSpecialization { get; set; } = false;

        /// <summary>
        /// Kahn algoritması için gelen ön koşul kenar sayısı (In-Degree).
        /// </summary>
        public int InDegree { get; set; } = 0;

        /// <summary>
        /// JSON üzerinde saklanan ön koşul ders ID listesi.
        /// </summary>
        public List<string> PrerequisiteIds { get; set; } = new List<string>();

        /// <summary>
        /// Bu ders tamamlandığında kilidi açılan sonraki ders düğümleri.
        /// </summary>
        [JsonIgnore]
        public List<SkillNode> Dependencies { get; set; } = new List<SkillNode>();
    }
}