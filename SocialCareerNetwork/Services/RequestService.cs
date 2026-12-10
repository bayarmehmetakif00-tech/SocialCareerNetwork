using System;
using System.Collections.Generic;
using SocialCareerNetwork.DataStructures;
using SocialCareerNetwork.DomainModels;

namespace SocialCareerNetwork.Services
{
    /// <summary>
    /// 250 kişilik veri setinden bağımsız derin kopya (Deep Copy) olarak alınan
    /// ve sabit hedef "Mehmet Yılmaz" kullanıcısına istek atabilen aday kartı modelidir.
    /// </summary>
    public class RequestCandidateCard
    {
        public string CandidateId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public List<string> Skills { get; set; } = new List<string>();
        public int FollowerCount { get; set; }
        public string TargetName { get; set; } = RequestService.FixedRecipientName;
        public string TargetTitle { get; set; } = RequestService.FixedRecipientTitle;

        /// <summary>
        /// Kartın istek durumu: "None", "Pending", "Accepted", "Rejected"
        /// </summary>
        public string RequestStatus { get; set; } = "None";
    }

    /// <summary>
    /// Modül 4: LIFO (Last-In-First-Out) Stack tabanlı bağlantı isteği yönetim servisi.
    /// </summary>
    public class RequestService
    {
        public const string FixedRecipientName = "Mehmet Yılmaz";
        public const string FixedRecipientTitle = "Yazılım Mimarı";
        private const string FixedRecipientId = "TARGET_MEHMET_YILMAZ";
        private const int CandidateBatchSize = 7;

        private readonly CustomStack<ConnectionRequest> _requestStack = new CustomStack<ConnectionRequest>();
        private readonly List<ConnectionRequest> _decisionHistory = new List<ConnectionRequest>();
        private readonly List<RequestCandidateCard> _candidateCards = new List<RequestCandidateCard>(CandidateBatchSize);
        private readonly Random _rng = new Random();
        private int _sequence = 1;

        public int StackCount => _requestStack.Count;
        public int AcceptedCount { get; private set; } = 0;
        public int RejectedCount { get; private set; } = 0;

        public List<RequestCandidateCard> GetCandidateCards()
        {
            return _candidateCards;
        }

        /// <summary>
        /// Yığıtı ve karar geçmişini temizler; 250 kişilik havuzdan 7 yeni derin kopya aday seçer.
        /// </summary>
        public void InitializeDefaultState(UserNode[]? widePool250 = null)
        {
            _requestStack.Clear();
            _decisionHistory.Clear();
            _candidateCards.Clear();
            _sequence = 1;
            AcceptedCount = 0;
            RejectedCount = 0;

            if (widePool250 != null && widePool250.Length > 0)
            {
                PickRandom7CandidatesDeepCopy(widePool250);
            }
        }

        /// <summary>
        /// 250 kişilik diziyi bozmadan rastgele 7 benzersiz indeks seçer ve bağımsız derin kopya (Deep Copy) oluşturur.
        /// </summary>
        public List<RequestCandidateCard> PickRandom7CandidatesDeepCopy(UserNode[] widePool250)
        {
            _candidateCards.Clear();

            if (widePool250 == null || widePool250.Length == 0)
            {
                return _candidateCards;
            }

            int countToPick = widePool250.Length < CandidateBatchSize ? widePool250.Length : CandidateBatchSize;

            int[] indices = new int[widePool250.Length];
            for (int i = 0; i < indices.Length; i++)
            {
                indices[i] = i;
            }

            for (int i = 0; i < countToPick; i++)
            {
                int randomIdx = _rng.Next(i, indices.Length);
                int temp = indices[i];
                indices[i] = indices[randomIdx];
                indices[randomIdx] = temp;

                UserNode originalUser = widePool250[indices[i]];
                _candidateCards.Add(CloneUserAsCandidateCard(originalUser));
            }

            return _candidateCards;
        }

        private RequestCandidateCard CloneUserAsCandidateCard(UserNode source)
        {
            List<string> clonedSkills = new List<string>(source.ProgrammingLanguages.Count);
            for (int i = 0; i < source.ProgrammingLanguages.Count; i++)
            {
                clonedSkills.Add(new string(source.ProgrammingLanguages[i].ToCharArray()));
            }

            return new RequestCandidateCard
            {
                CandidateId = new string(source.Id.ToCharArray()),
                Name = new string(source.Name.ToCharArray()),
                Sector = new string(source.Sector.ToCharArray()),
                Title = new string(source.Title.ToCharArray()),
                Skills = clonedSkills,
                FollowerCount = source.EffectiveFollowerCount,
                TargetName = FixedRecipientName,
                TargetTitle = FixedRecipientTitle,
                RequestStatus = "None"
            };
        }

        /// <summary>
        /// Seçilen adaydan sabit hedef "Mehmet Yılmaz" kullanıcısına istek gönderir ve Stack.Push() ile en üste ekler.
        /// Yalnızca "None" veya "Rejected" (Tekrar Gönder) durumundaki kartlar istek gönderebilir.
        /// </summary>
        public ConnectionRequest? PushFromCandidate(string candidateId, out string errorMessage)
        {
            errorMessage = string.Empty;
            RequestCandidateCard? card = null;

            for (int i = 0; i < _candidateCards.Count; i++)
            {
                if (_candidateCards[i].CandidateId == candidateId)
                {
                    card = _candidateCards[i];
                    break;
                }
            }

            if (card == null)
            {
                errorMessage = "Aday kullanıcı kartı bulunamadı.";
                return null;
            }

            if (card.RequestStatus == "Pending")
            {
                errorMessage = $"{card.Name} için zaten bekleyen bir istek mevcut.";
                return null;
            }

            if (card.RequestStatus == "Accepted")
            {
                errorMessage = $"{card.Name} ile bağlantı zaten kabul edildi.";
                return null;
            }

            card.RequestStatus = "Pending";

            ConnectionRequest req = new ConnectionRequest
            {
                RequestId = $"REQ-{_sequence:D3}",
                SenderId = card.CandidateId,
                SenderName = $"{card.Name} ({card.Sector})",
                TargetId = FixedRecipientId,
                TargetName = FixedRecipientName,
                CreatedAt = DateTime.UtcNow,
                Status = "Bekliyor"
            };

            _sequence++;
            _requestStack.Push(req);
            return req;
        }

        /// <summary>
        /// Mehmet Yılmaz'ın yığıtın en üstündeki (TOP) isteği LIFO kuralıyla Stack.Pop() yaparak Kabul veya Ret etmesini sağlar
        /// ve sağ paneldeki ilgili aday kartının durumunu günceller.
        /// </summary>
        public ConnectionRequest? PopAndDecide(CustomGraph coreGraph, bool accept)
        {
            if (_requestStack.IsEmpty)
            {
                return null;
            }

            ConnectionRequest topRequest = _requestStack.Pop();

            if (accept)
            {
                topRequest.Status = "Kabul Edildi";
                AcceptedCount++;
                coreGraph.AddEdge(topRequest.SenderId, topRequest.TargetId);
            }
            else
            {
                topRequest.Status = "Reddedildi";
                RejectedCount++;
            }

            // Sağ paneldeki ilgili aday kartının buton durumunu güncelle
            for (int i = 0; i < _candidateCards.Count; i++)
            {
                if (_candidateCards[i].CandidateId == topRequest.SenderId)
                {
                    _candidateCards[i].RequestStatus = accept ? "Accepted" : "Rejected";
                    break;
                }
            }

            _decisionHistory.Insert(0, topRequest);
            return topRequest;
        }

        public ConnectionRequest[] GetStackItemsTopToBottom()
        {
            return _requestStack.ToArray();
        }

        public List<ConnectionRequest> GetDecisionHistory()
        {
            return _decisionHistory;
        }
    }
}