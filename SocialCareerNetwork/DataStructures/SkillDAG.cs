using System;
using System.Collections.Generic;
using SocialCareerNetwork.DomainModels;

namespace SocialCareerNetwork.DataStructures
{
    /// <summary>
    /// Kahn algoritması sonucu üretilen FIFO öğrenim kuyruğunu ve adım adım In-Degree günlüğünü taşır.
    /// </summary>
    public class KahnRoadmapResult
    {
        public string TargetSpecialization { get; set; } = string.Empty;
        public List<SkillNode> OrderedQueueSteps { get; set; } = new List<SkillNode>();
        public List<string> TraceSteps { get; set; } = new List<string>();
    }

    /// <summary>
    /// 10 genişletilmiş uzmanlık alanlı ve ara ders basamaklı Yönlü Döngüsüz Graf (DAG) yapısı.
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
        /// Seçilen hedef uzmanlık alanına ulaşmak için gereken tüm ön koşul derslerini geriye doğru izler,
        /// ilgili alt-graf üzerinde Kahn Algoritmasını çalıştırır ve dersleri CustomQueue (FIFO) içine Enqueue eder.
        /// </summary>
        public KahnRoadmapResult BuildRoadmapForSpecialization(string targetSkillIdOrSector, out CustomQueue<SkillNode> learningQueue)
        {
            KahnRoadmapResult result = new KahnRoadmapResult();
            learningQueue = new CustomQueue<SkillNode>(_registry.Count);

            // Hedef düğümü SkillId veya Sector adına göre bul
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

            // Hedef belirtilmediyse tüm DAG düğümlerini kapsa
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

            // In-Degree == 0 olan kök dersleri başlangıç kuyruğuna ekle
            CustomQueue<SkillNode> zeroQueue = new CustomQueue<SkillNode>(requiredIds.Count);
            for (int i = 0; i < _registry.Count; i++)
            {
                SkillNode node = _registry[i];
                if (requiredIds.Contains(node.SkillId) && subInDegree[node.SkillId] == 0)
                {
                    zeroQueue.Enqueue(node);
                    result.TraceSteps.Add($"[INIT] Kök Ders (In-Degree=0): {node.SkillId} - {node.SkillName} -> Kuyruğa eklendi.");
                }
            }

            int step = 1;
            while (!zeroQueue.IsEmpty)
            {
                SkillNode current = zeroQueue.Dequeue();
                learningQueue.Enqueue(current);
                result.OrderedQueueSteps.Add(current);
                result.TraceSteps.Add($"Adım {step++}: Dequeue({current.SkillId}) -> '{current.SkillName}' Öğrenim Kuyruğuna Enqueue edildi.");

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
                        zeroQueue.Enqueue(nextSkill);
                        result.TraceSteps.Add($"   ↳ Ön koşul tamamlandı: {nextSkill.SkillId} ({nextSkill.SkillName}) In-Degree=0 oldu.");
                    }
                }
            }

            if (result.OrderedQueueSteps.Count != requiredIds.Count)
            {
                throw new InvalidOperationException("Yetenek DAG yapısında döngü (cycle) tespit edildi!");
            }

            return result;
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