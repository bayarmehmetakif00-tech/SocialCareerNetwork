using System;
using System.Collections.Generic;
using SocialCareerNetwork.DomainModels;

namespace SocialCareerNetwork.DataStructures
{
    /// <summary>
    /// Kahn algoritması sonucu üretilen FIFO öğrenim kuyruğunu ve özet yol bilgisini taşır.
    /// </summary>
    public class KahnRoadmapResult
    {
        public string TargetSpecialization { get; set; } = string.Empty;
        public List<SkillNode> OrderedQueueSteps { get; set; } = new List<SkillNode>();
        public List<string> TraceSteps { get; set; } = new List<string>();
    }

    /// <summary>
    /// 10 uzmanlık alanlı ve pedagojik katmanlı (Tier 0 -> Tier 3) Yönlü Döngüsüz Graf (DAG) yapısı.
    /// </summary>
    public class SkillDAG
    {
        private readonly Dictionary<string, SkillNode> _skills = new Dictionary<string, SkillNode>();
        private readonly List<SkillNode> _registry = new List<SkillNode>();

        public int SkillCount => _skills.Count;
        public IReadOnlyDictionary<string, SkillNode> Skills => _skills;

        public void AddSkill(SkillNode skill)
        {
            if (skill == null || string.IsNullOrWhiteSpace(skill.SkillId))
            {
                return;
            }

            if (!_skills.ContainsKey(skill.SkillId))
            {
                skill.InDegree = 0;
                skill.Dependencies.Clear();
                _skills[skill.SkillId] = skill;
                _registry.Add(skill);
            }
        }

        public bool AddDependency(string prerequisiteId, string targetSkillId)
        {
            if (string.IsNullOrWhiteSpace(prerequisiteId) ||
                string.IsNullOrWhiteSpace(targetSkillId) ||
                prerequisiteId == targetSkillId)
            {
                return false;
            }

            if (!_skills.TryGetValue(prerequisiteId, out SkillNode? prereq) ||
                !_skills.TryGetValue(targetSkillId, out SkillNode? target))
            {
                return false;
            }

            for (int i = 0; i < prereq.Dependencies.Count; i++)
            {
                if (prereq.Dependencies[i].SkillId == targetSkillId)
                {
                    return false;
                }
            }

            prereq.Dependencies.Add(target);
            target.InDegree++;
            return true;
        }

        /// <summary>
        /// Seçilen hedef uzmanlık alanına ulaşmak için gereken ön koşul alt-grafını çıkarır,
        /// Kahn Algoritması ile Tier 0 -> Tier 1 -> Tier 2 -> Tier 3 sırasında çözer ve CustomQueue (FIFO) içine aktarır.
        /// </summary>
        public KahnRoadmapResult BuildRoadmapForSpecialization(string targetSkillIdOrSector, out CustomQueue<SkillNode> learningQueue)
        {
            KahnRoadmapResult result = new KahnRoadmapResult();
            learningQueue = new CustomQueue<SkillNode>(_registry.Count);

            SkillNode? targetNode = null;
            for (int i = 0; i < _registry.Count; i++)
            {
                SkillNode candidate = _registry[i];
                if (string.Equals(candidate.SkillId, targetSkillIdOrSector, StringComparison.OrdinalIgnoreCase) ||
                    (candidate.IsSpecialization && string.Equals(candidate.Sector, targetSkillIdOrSector, StringComparison.OrdinalIgnoreCase)))
                {
                    targetNode = candidate;
                    break;
                }
            }

            HashSet<string> requiredIds = new HashSet<string>();
            if (targetNode != null)
            {
                result.TargetSpecialization = $"{targetNode.Sector} ({targetNode.SkillName})";
                CollectPrerequisitesBackward(targetNode, requiredIds);
            }
            else
            {
                result.TargetSpecialization = "Tüm Uzmanlık Rotaları";
                for (int i = 0; i < _registry.Count; i++)
                {
                    requiredIds.Add(_registry[i].SkillId);
                }
            }

            // Alt-graf üzerinde In-Degree değerlerini hesapla
            Dictionary<string, int> subInDegree = new Dictionary<string, int>(requiredIds.Count);
            foreach (string id in requiredIds)
            {
                subInDegree[id] = 0;
            }

            foreach (string id in requiredIds)
            {
                SkillNode node = _skills[id];
                for (int i = 0; i < node.Dependencies.Count; i++)
                {
                    SkillNode dep = node.Dependencies[i];
                    if (requiredIds.Contains(dep.SkillId))
                    {
                        subInDegree[dep.SkillId]++;
                    }
                }
            }

            // In-Degree == 0 olan kök dersleri Tier seviyesine göre sıralı olarak hazır listeye ekle
            List<SkillNode> readyList = new List<SkillNode>(requiredIds.Count);
            for (int i = 0; i < _registry.Count; i++)
            {
                SkillNode node = _registry[i];
                if (requiredIds.Contains(node.SkillId) && subInDegree[node.SkillId] == 0)
                {
                    InsertSortedByTier(readyList, node);
                }
            }

            int step = 1;
            while (readyList.Count > 0)
            {
                SkillNode current = readyList[0];
                readyList.RemoveAt(0);

                learningQueue.Enqueue(current);
                result.OrderedQueueSteps.Add(current);
                result.TraceSteps.Add($"{step++}. Ders: {current.SkillName} ({current.Sector})");

                for (int i = 0; i < current.Dependencies.Count; i++)
                {
                    SkillNode nextSkill = current.Dependencies[i];
                    if (!requiredIds.Contains(nextSkill.SkillId))
                    {
                        continue;
                    }

                    subInDegree[nextSkill.SkillId]--;
                    if (subInDegree[nextSkill.SkillId] == 0)
                    {
                        InsertSortedByTier(readyList, nextSkill);
                    }
                }
            }

            if (result.OrderedQueueSteps.Count != requiredIds.Count)
            {
                throw new InvalidOperationException("Yetenek DAG yapısında döngü (cycle) tespit edildi!");
            }

            return result;
        }

        private void InsertSortedByTier(List<SkillNode> list, SkillNode item)
        {
            int insertIndex = list.Count;
            for (int i = 0; i < list.Count; i++)
            {
                if (item.Tier < list[i].Tier)
                {
                    insertIndex = i;
                    break;
                }
            }
            list.Insert(insertIndex, item);
        }

        private void CollectPrerequisitesBackward(SkillNode node, HashSet<string> collected)
        {
            if (collected.Contains(node.SkillId))
            {
                return;
            }
            collected.Add(node.SkillId);

            for (int i = 0; i < node.PrerequisiteIds.Count; i++)
            {
                string preId = node.PrerequisiteIds[i];
                if (_skills.TryGetValue(preId, out SkillNode? preNode))
                {
                    CollectPrerequisitesBackward(preNode, collected);
                }
            }
        }

        public void Clear()
        {
            for (int i = 0; i < _registry.Count; i++)
            {
                _registry[i].Dependencies.Clear();
                _registry[i].InDegree = 0;
            }
            _skills.Clear();
            _registry.Clear();
        }
    }
}