using System.Collections.Generic;

namespace SocialCareerNetwork.DTOs
{
    /// <summary>
    /// users.json dosyasından veri okuma ve yazma için kullanılan kullanıcı veri transfer modeli.
    /// </summary>
    public class UserJsonDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;
        public List<string> ProgrammingLanguages { get; set; } = new List<string>();
        public List<string> Organizations { get; set; } = new List<string>();
    }

    /// <summary>
    /// Graf kenarlarını (edges.csv) temsil eden veri transfer modeli.
    /// </summary>
    public class EdgeDto
    {
        public string SourceId { get; set; } = string.Empty;
        public string TargetId { get; set; } = string.Empty;
    }

    /// <summary>
    /// Frontend graf görselleştirmesi için hafifletilmiş düğüm modeli.
    /// </summary>
    public class GraphNodeViewDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;
        public List<string> ProgrammingLanguages { get; set; } = new List<string>();
        public List<string> Organizations { get; set; } = new List<string>();
        public int ConnectionCount { get; set; }
    }
}