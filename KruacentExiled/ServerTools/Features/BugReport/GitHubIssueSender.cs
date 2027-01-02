using Exiled.API.Features;
using MEC;
using System;
using System.Collections.Generic;
using Utf8Json;

namespace KruacentExiled.ServerTools.Features.BugReport
{
    internal static class GitHubIssueSender
    {
        public static void Send(Config config, string title, string body)
        {
            string json = "{\"title\":" + JsonSerializer.ToJsonString(title) + ",\"body\":" + JsonSerializer.ToJsonString(body) + ",\"type\":\"Bug\"}";
            Timing.RunCoroutine(Send(config.GitHubAppId, config.GitHubPrivateKeyFile, config.GitHubRepository, json));
        }

        private static IEnumerator<float> Send(string appId, string privateKeyFile, string repository, string json)
        {
            GitHubAppAuth.HttpResult result = new GitHubAppAuth.HttpResult();

            yield return Timing.WaitUntilDone(Timing.RunCoroutine(SafeGetToken(appId, privateKeyFile, repository, result)));
            if (!result.Ok)
            {
                Log.Error("issue wasn't created (token) : " + result.Error);
                yield break;
            }

            yield return Timing.WaitUntilDone(Timing.RunCoroutine(
                GitHubAppAuth.Request("POST", "https://api.github.com/repos/" + repository + "/issues", result.Body, json, result)));

            if (result.Ok)
            {
                Log.Info("issue created");
                yield break;
            }

            if (result.Code == 401) GitHubAppAuth.InvalidateToken();
            Log.Error("issue wasn't created : " + result.Error);
        }
        private static IEnumerator<float> SafeGetToken(string appId, string privateKeyFile, string repository, GitHubAppAuth.HttpResult result)
        {
            IEnumerator<float> inner = GitHubAppAuth.GetInstallationToken(appId, privateKeyFile, repository, result);
            while (true)
            {
                try
                {
                    if (!inner.MoveNext()) yield break;
                }
                catch (Exception e)
                {
                    result.Ok = false;
                    result.Error = e.ToString();
                    yield break;
                }
                yield return inner.Current;
            }
        }
    }
}