using System;

namespace SocialCareerNetwork.DomainModels
{
    /// <summary>
    /// LIFO yığın (Stack) üzerinde yönetilen bağlantı isteği ve geri alma (Undo) kaydını temsil eder.
    /// </summary>
    public class ConnectionRequest
    {
        /// <summary>
        /// Bağlantı isteğinin benzersiz kimliği.
        /// </summary>
        public string RequestId { get; set; } = string.Empty;

        /// <summary>
        /// İsteği gönderen kullanıcının ID bilgisi.
        /// </summary>
        public string SenderId { get; set; } = string.Empty;

        /// <summary>
        /// İsteği gönderen kullanıcının adı.
        /// </summary>
        public string SenderName { get; set; } = string.Empty;

        /// <summary>
        /// İsteğin gönderildiği hedef kullanıcının ID bilgisi.
        /// </summary>
        public string TargetId { get; set; } = string.Empty;

        /// <summary>
        /// İsteğin gönderildiği hedef kullanıcının adı.
        /// </summary>
        public string TargetName { get; set; } = string.Empty;

        /// <summary>
        /// İsteğin oluşturulma zamanı.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// İsteğin güncel durumu (Pending, Accepted, Rejected).
        /// </summary>
        public string Status { get; set; } = "Pending";
    }
}