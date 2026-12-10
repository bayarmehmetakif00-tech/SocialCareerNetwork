using System;
using System.Collections.Generic;
using SocialCareerNetwork.DataStructures;
using SocialCareerNetwork.DomainModels;

namespace SocialCareerNetwork.Services
{
    /// <summary>
    /// Sağ paneldeki 3 takip isteği gönderebilecek aday kullanıcı kartını temsil eder.
    /// </summary>
    public class RequestCandidateCard
    {
        public string CandidateId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public List<string> Skills { get; set; } = new List<string>();
        public int FollowerCount { get; set; }
    }

    /// <summary>
    /// Modül 4: LIFO (Last-In-First-Out) Stack tabanlı takip isteği yönetim servisi.
    /// </summary>
    public class RequestService
    {
        private readonly CustomStack<ConnectionRequest> _requestStack = new CustomStack<ConnectionRequest>();
        private readonly List<ConnectionRequest> _decisionHistory = new List<ConnectionRequest>();
        private readonly List<RequestCandidateCard> _candidateCards = new List<RequestCandidateCard>();
        private int _sequence = 1;

        public int StackCount => _requestStack.Count;
        public int AcceptedCount { get; private set; } = 0;
        public int RejectedCount { get; private set; } = 0;

        /// <summary>
        /// Sağ panelde gösterilecek 3 aday kullanıcı kartını döndürür.
        /// </summary>
        public List<RequestCandidateCard> GetCandidateCards()
        {
            return _candidateCards;
        }

        /// <summary>
        /// Başlangıçtaki 3 aday kartını yapılandırır ve yığıtı sıfırlar.
        /// </summary>
        public void InitializeDefaultState()
        {
            _requestStack.Clear();
            _decisionHistory.Clear();
            _candidateCards.Clear();
            _sequence = 1;
            AcceptedCount = 0;
            RejectedCount = 0;

            _candidateCards.Add(new RequestCandidateCard
            {
                CandidateId = "U6",
                Name = "Ahmet Yılmaz",
                Sector = "Yapay Zeka",
                Title = "ML & NLP Araştırmacısı",
                Skills = new List<string> { "Python", "PyTorch" },
                FollowerCount = 34
            });

            _candidateCards.Add(new RequestCandidateCard
            {
                CandidateId = "U16",
                Name = "Oğuzhan Yavuz",
                Sector = "Siber Güvenlik",
                Title = "Sızma Testi Uzmanı",
                Skills = new List<string> { "Kriptoloji", "Linux" },
                FollowerCount = 41
            });

            _candidateCards.Add(new RequestCandidateCard
            {
                CandidateId = "U31",
                Name = "Furkan Taş",
                Sector = "Backend",
                Title = "Dağıtık Sistemler Mimarisi",
                Skills = new List<string> { "C#", "Docker" },
                FollowerCount = 29
            });
        }

        /// <summary>
        /// Seçilen aday kartından ana kullanıcıya (U1 - Merkez Düğüm) istek gönderir ve Stack.Push() ile en üste ekler.
        /// </summary>
        public ConnectionRequest? PushFromCandidate(string candidateId)
        {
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
                return null;
            }

            ConnectionRequest req = new ConnectionRequest
            {
                RequestId = $"REQ-{_sequence:D3}",
                SenderId = card.CandidateId,
                SenderName = $"{card.Name} ({card.Sector})",
                TargetId = "U1",
                TargetName = "Ana Kullanıcı (Merkez)",
                CreatedAt = DateTime.UtcNow,
                Status = "Bekliyor"
            };

            _sequence++;
            _requestStack.Push(req);
            return req;
        }

        /// <summary>
        /// LIFO kuralı gereği yığının en üstündeki (TOP) isteği Stack.Pop() ile çıkarır ve Kabul veya Ret olarak işler.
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