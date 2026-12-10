using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using SocialCareerNetwork.DataStructures;
using SocialCareerNetwork.DomainModels;
using SocialCareerNetwork.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DataService>(sp =>
{
    return new DataService(builder.Environment.ContentRootPath);
});

WebApplication app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// =========================================================================
// GENEL ÖZET METRİKLER
// =========================================================================
app.MapGet("/api/summary", (DataService ds) =>
{
    int edgeCount50 = CountUniqueEdges(ds.CoreGraph50);
    return Results.Ok(new
    {
        coreUsersCount = ds.CoreGraph50.UserCount,
        coreEdgesCount = edgeCount50,
        wideUsersCount = ds.WideUsers250.Length,
        isWideSorted = ds.IsWideArraySorted,
        learningQueueCount = ds.ActiveLearningQueue.Count,
        pendingRequestsCount = ds.Requests.StackCount,
        acceptedRequestsCount = ds.Requests.AcceptedCount,
        rejectedRequestsCount = ds.Requests.RejectedCount
    });
});

// =========================================================================
// MODÜL 1: 50 KİŞİLİK ÇEKİRDEK AĞ
// =========================================================================
app.MapGet("/api/module1/graph", (DataService ds) =>
{
    List<object> nodes = new List<object>(ds.CoreGraph50.UserCount);
    List<object> edges = new List<object>();
    HashSet<string> addedEdges = new HashSet<string>();

    foreach (UserNode u in ds.CoreGraph50.Nodes.Values)
    {
        List<string> neighborLabels = new List<string>(u.Neighbors.Count);
        for (int i = 0; i < u.Neighbors.Count; i++)
        {
            neighborLabels.Add($"{u.Neighbors[i].Id} {u.Neighbors[i].Name}");
        }

        nodes.Add(new
        {
            id = u.Id,
            name = u.Name,
            sector = u.Sector,
            title = u.Title,
            programmingLanguages = u.ProgrammingLanguages,
            organizations = u.Organizations,
            connectionCount = u.Neighbors.Count,
            neighborLabels = neighborLabels
        });

        for (int i = 0; i < u.Neighbors.Count; i++)
        {
            UserNode n = u.Neighbors[i];
            string key = string.CompareOrdinal(u.Id, n.Id) < 0 ? $"{u.Id}|{n.Id}" : $"{n.Id}|{u.Id}";
            if (!addedEdges.Contains(key))
            {
                addedEdges.Add(key);
                edges.Add(new
                {
                    sourceId = u.Id,
                    targetId = n.Id,
                    isBridge = !string.Equals(u.Sector, n.Sector, StringComparison.OrdinalIgnoreCase)
                });
            }
        }
    }

    return Results.Ok(new { nodes = nodes, edges = edges });
});

app.MapGet("/api/module1/bfs", (string startId, string targetId, DataService ds) =>
{
    List<UserNode> path = ds.CoreGraph50.BFS_ShortestPath(startId, targetId);
    List<object> pathDto = new List<object>(path.Count);
    for (int i = 0; i < path.Count; i++)
    {
        pathDto.Add(new
        {
            id = path[i].Id,
            name = path[i].Name,
            sector = path[i].Sector
        });
    }

    return Results.Ok(new
    {
        found = pathDto.Count > 0,
        hopCount = pathDto.Count > 0 ? pathDto.Count - 1 : -1,
        path = pathDto
    });
});

app.MapGet("/api/module1/dfs-islands", (string? startId, DataService ds) =>
{
    DfsIslandsResult res = ds.CoreGraph50.DFS_DominantSectorIslands(startId);
    return Results.Ok(res);
});

app.MapGet("/api/module1/recommendations/{userId}", (string userId, DataService ds) =>
{
    List<RecommendationResult> recs = ds.CoreGraph50.GetRecommendations(userId, 6);
    List<object> output = new List<object>(recs.Count);

    for (int i = 0; i < recs.Count; i++)
    {
        RecommendationResult r = recs[i];
        output.Add(new
        {
            id = r.Candidate.Id,
            name = r.Candidate.Name,
            sector = r.Candidate.Sector,
            title = r.Candidate.Title,
            totalScore = r.TotalScore,
            commonFriendsCount = r.CommonFriendsCount,
            commonLanguagesCount = r.CommonLanguagesCount,
            commonOrganizationsCount = r.CommonOrganizationsCount
        });
    }

    return Results.Ok(output);
});

// =========================================================================
// MODÜL 2: 250 KİŞİLİK BENZERSİZ GENİŞ AĞ
// =========================================================================
app.MapGet("/api/module2/users", (DataService ds) =>
{
    List<object> list = new List<object>(ds.WideUsers250.Length);
    for (int i = 0; i < ds.WideUsers250.Length; i++)
    {
        UserNode u = ds.WideUsers250[i];
        list.Add(new
        {
            rank = i + 1,
            id = u.Id,
            name = u.Name,
            sector = u.Sector,
            title = u.Title,
            followerCount = u.EffectiveFollowerCount
        });
    }

    return Results.Ok(new
    {
        isSorted = ds.IsWideArraySorted,
        users = list
    });
});

app.MapPost("/api/module2/mergesort", (DataService ds) =>
{
    UserNode[] top10 = ds.SortWideUsersWithMergeSort();
    List<object> top10Dto = new List<object>(top10.Length);

    for (int i = 0; i < top10.Length; i++)
    {
        UserNode u = top10[i];
        top10Dto.Add(new
        {
            rank = i + 1,
            id = u.Id,
            name = u.Name,
            sector = u.Sector,
            title = u.Title,
            followerCount = u.EffectiveFollowerCount
        });
    }

    return Results.Ok(new
    {
        isSorted = ds.IsWideArraySorted,
        top10 = top10Dto
    });
});

app.MapGet("/api/module2/binary-search", (int targetFollowers, DataService ds) =>
{
    BinarySearchResult bsResult = ds.SearchWideUsersBinary(targetFollowers);
    List<object> matched = new List<object>(bsResult.MatchedUsers.Count);

    for (int i = 0; i < bsResult.MatchedUsers.Count; i++)
    {
        UserNode u = bsResult.MatchedUsers[i];
        matched.Add(new
        {
            rank = i + 1,
            id = u.Id,
            name = u.Name,
            sector = u.Sector,
            title = u.Title,
            followerCount = u.EffectiveFollowerCount
        });
    }

    return Results.Ok(new
    {
        isFound = bsResult.IsFound,
        isLocked = bsResult.IsLocked,
        comparisonsCount = bsResult.ComparisonsCount,
        message = bsResult.Message,
        matchedUsers = matched
    });
});

app.MapGet("/api/module2/trie", (string? prefix, DataService ds) =>
{
    List<UserNode> matches = ds.WideTrie250.SearchPrefix(prefix ?? string.Empty);
    List<object> dto = new List<object>(matches.Count);

    for (int i = 0; i < matches.Count; i++)
    {
        UserNode u = matches[i];
        dto.Add(new
        {
            rank = i + 1,
            id = u.Id,
            name = u.Name,
            sector = u.Sector,
            title = u.Title,
            followerCount = u.EffectiveFollowerCount
        });
    }

    return Results.Ok(dto);
});

app.MapPost("/api/module2/shuffle-reset", (DataService ds) =>
{
    ds.ShuffleAndResetWideUsers();
    return Results.Ok(new
    {
        isSorted = ds.IsWideArraySorted,
        message = "250 kişilik dizi karıştırıldı ve Binary Search yeniden pasif hale getirildi."
    });
});

// =========================================================================
// MODÜL 3: 10 UZMANLIKLI YETENEK DAG & KAHN ÖĞRENİM KUYRUĞU (FIFO)
// =========================================================================
app.MapGet("/api/module3/dag", (DataService ds) =>
{
    List<object> nodes = new List<object>(ds.SkillHierarchy.SkillCount);
    List<object> edges = new List<object>();

    foreach (SkillNode s in ds.SkillHierarchy.Skills.Values)
    {
        nodes.Add(new
        {
            skillId = s.SkillId,
            skillName = s.SkillName,
            sector = s.Sector,
            tier = s.Tier,
            isSpecialization = s.IsSpecialization,
            inDegree = s.InDegree
        });

        for (int i = 0; i < s.Dependencies.Count; i++)
        {
            edges.Add(new
            {
                sourceId = s.SkillId,
                targetId = s.Dependencies[i].SkillId
            });
        }
    }

    return Results.Ok(new
    {
        nodes = nodes,
        edges = edges,
        activeSpecialization = ds.ActiveTargetSpecialization,
        totalSteps = ds.TotalRoadmapStepsCount,
        completedSteps = ds.CompletedRoadmapStepsCount,
        queueItems = ds.ActiveLearningQueue.ToArray()
    });
});

app.MapPost("/api/module3/enqueue-roadmap", (string specialization, DataService ds) =>
{
    KahnRoadmapResult res = ds.BuildAndEnqueueRoadmap(specialization);
    return Results.Ok(new
    {
        targetSpecialization = res.TargetSpecialization,
        queueItems = ds.ActiveLearningQueue.ToArray(),
        traceSteps = res.TraceSteps,
        totalSteps = ds.TotalRoadmapStepsCount,
        completedSteps = ds.CompletedRoadmapStepsCount
    });
});

app.MapPost("/api/module3/dequeue-step", (DataService ds) =>
{
    SkillNode? completed = ds.DequeueNextLearningStep();
    if (completed == null)
    {
        return Results.BadRequest(new { message = "Öğrenim kuyruğu boş veya tüm dersler tamamlandı." });
    }

    return Results.Ok(new
    {
        completedSkill = completed,
        remainingQueue = ds.ActiveLearningQueue.ToArray(),
        totalSteps = ds.TotalRoadmapStepsCount,
        completedSteps = ds.CompletedRoadmapStepsCount
    });
});

// =========================================================================
// MODÜL 4: İSTEK YÖNETİMİ PANELİ (7 DERİN KOPYA ADAY -> MEHMET YILMAZ)
// =========================================================================
app.MapGet("/api/module4/state", (DataService ds) =>
{
    return Results.Ok(new
    {
        targetUser = RequestService.FixedRecipientName,
        targetTitle = RequestService.FixedRecipientTitle,
        candidates = ds.Requests.GetCandidateCards(),
        stackItems = ds.Requests.GetStackItemsTopToBottom(),
        historyItems = ds.Requests.GetDecisionHistory(),
        acceptedCount = ds.Requests.AcceptedCount,
        rejectedCount = ds.Requests.RejectedCount
    });
});

app.MapPost("/api/module4/shuffle-candidates", (DataService ds) =>
{
    List<RequestCandidateCard> fresh7 = ds.ShuffleModule4Candidates();
    return Results.Ok(new
    {
        targetUser = RequestService.FixedRecipientName,
        targetTitle = RequestService.FixedRecipientTitle,
        candidates = fresh7
    });
});

app.MapPost("/api/module4/push", (string candidateId, DataService ds) =>
{
    ConnectionRequest? pushed = ds.Requests.PushFromCandidate(candidateId, out string errorMsg);
    if (pushed == null)
    {
        return Results.BadRequest(new { message = errorMsg });
    }
    return Results.Ok(pushed);
});

app.MapPost("/api/module4/pop", (bool accept, DataService ds) =>
{
    ConnectionRequest? popped = ds.Requests.PopAndDecide(ds.CoreGraph50, accept);
    if (popped == null)
    {
        return Results.BadRequest(new { message = "İstek yığıtı (Stack) şu an boş." });
    }
    return Results.Ok(popped);
});

app.MapPost("/api/module4/reset", (DataService ds) =>
{
    ds.Requests.InitializeDefaultState(ds.WideUsers250);
    return Results.Ok(new
    {
        message = "Bağlantı istekleri modülü başlangıç durumuna sıfırlandı."
    });
});

app.MapPost("/api/system/full-memory-reset", (DataService ds) =>
{
    ds.FullMemoryReset();
    return Results.Ok(new
    {
        message = "Tam Hafıza Sıfırlama tamamlandı. Tüm modüller başlangıç durumuna döndürüldü."
    });
});

app.Run();

static int CountUniqueEdges(CustomGraph graph)
{
    HashSet<string> keys = new HashSet<string>();
    foreach (UserNode u in graph.Nodes.Values)
    {
        for (int i = 0; i < u.Neighbors.Count; i++)
        {
            UserNode n = u.Neighbors[i];
            string key = string.CompareOrdinal(u.Id, n.Id) < 0 ? $"{u.Id}|{n.Id}" : $"{n.Id}|{u.Id}";
            keys.Add(key);
        }
    }
    return keys.Count;
}