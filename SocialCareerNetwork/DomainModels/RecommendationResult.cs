namespace SocialCareerNetwork.DomainModels
{
    /// <summary>
    /// +5/+3/+3 çok kriterli öneri motoru tarafından hesaplanan aday kullanıcı puan detaylarını tutar.
    /// </summary>
    public class RecommendationResult
    {
        /// <summary>
        /// Önerilen aday kullanıcı düğümü.
        /// </summary>
        public UserNode Candidate { get; set; } = new UserNode();

        /// <summary>
        /// Hesaplanan toplam öneri puanı.
        /// </summary>
        public int TotalScore { get; set; }

        /// <summary>
        /// Ortak arkadaş sayısı (Her biri +5 puan).
        /// </summary>
        public int CommonFriendsCount { get; set; }

        /// <summary>
        /// Ortak programlama dili sayısı (Her biri +3 puan).
        /// </summary>
        public int CommonLanguagesCount { get; set; }

        /// <summary>
        /// Ortak kulüp/organizasyon sayısı (Her biri +3 puan).
        /// </summary>
        public int CommonOrganizationsCount { get; set; }
    }
}