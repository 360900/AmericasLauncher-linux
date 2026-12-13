// SPDX-License-Identifier: GPL-2.0-only
using System.Net;
using System.Security.Cryptography;
using System.Text;
using AmericasLauncher.Services;

void Check(bool ok, string what) { if (!ok) throw new Exception("Failed: " + what); }

var bytes = Encoding.UTF8.GetBytes("the release");
var good = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
var bad = new string('a', 64);
const string Url = "https://github.com/owner/repo/releases/download/v1.0/tool.zip";

Check(DownloadCheck.TryReleaseApi(Url, out var api, out var file)
      && api == "https://api.github.com/repos/owner/repo/releases/tags/v1.0" && file == "tool.zip", "GitHub address");
Check(DownloadCheck.TryReleaseApi("https://git.example.st/a/b/releases/download/V4.7/x%20y.zip", out api, out file)
      && api == "https://git.example.st/api/v1/repos/a/b/releases/tags/V4.7" && file == "x y.zip", "Gitea address");
Check(!DownloadCheck.TryReleaseApi("https://raw.githubusercontent.com/o/r/main/save.zip", out _, out _), "not a release");

string Json(string? digest, string body, params string[] extra) =>
    "{\"body\":\"" + body + "\",\"assets\":[{\"name\":\"tool.zip\"" + (digest == null ? "" : ",\"digest\":\"sha256:" + digest + "\"")
    + "}" + string.Concat(extra.Select(n => ",{\"name\":\"" + n + "\"}")) + "]}";

string Hashes(string json, string name = "tool.zip") => string.Join(",", DownloadCheck.PublishedHashes(json, name));
Check(Hashes(Json(good, "")) == good, "asset digest");
Check(Hashes(Json(null, "Notes\\n\\nSHA256: " + good.ToUpperInvariant())) == good, "lone hash in notes");
Check(Hashes(Json(null, bad + "  other.zip\\n" + good + "  tool.zip", "other.zip")) == good, "sha256sum lines");
Check(Hashes(Json(null, "sha256 of tool.zip: " + good, "other.zip")) == good, "name then hash");
Check(Hashes(Json(null, "| 1 | tool.zip | `" + bad + "` |\\n| 2 | tool.zip | `" + good + "` |\\n| 1 | a.exe | `" + new string('b', 64) + "` |", "a.exe")) == bad + "," + good, "table with two uploads");
var sentence = "the zip must show\\n  `" + bad + "`, and of `tool.dll` inside it\\n  `" + good + "`, and of `winmm.dll` (larp builds only)\\n  `" + new string('b', 64) + "`.";
Check(Hashes(Json(null, sentence, "tool.dll"), "tool.dll") == good, "hash on the line after the name");
Check(Hashes(Json(null, sentence, "tool.dll")) == "", "a hash for something else is not used");
Check(Hashes(Json(null, "SHA256: " + good, "other.zip")) == "", "unclear hash is not used");
Check(Hashes(Json(null, "no hash")) == "", "no hash");

async Task<(bool Installed, bool Asked)> Run(HttpStatusCode status, string json, bool answer)
{
    var asked = false;
    DownloadCheck.Confirm = (_, _) => { asked = true; return answer; };
    using var http = new HttpClient(new Handler(status, json));
    try { await DownloadCheck.EnsureAsync(http, Url, new MemoryStream(bytes)); return (true, asked); }
    catch (InvalidDataException) { return (false, asked); }
}

Check(await Run(HttpStatusCode.OK, Json(good, ""), false) == (true, false), "match installs without asking");
Check(await Run(HttpStatusCode.OK, Json(bad, ""), true) == (false, false), "mismatch is refused and never asked");
Check(await Run(HttpStatusCode.OK, Json(null, ""), false) == (false, true), "unchecked and declined");
Check(await Run(HttpStatusCode.OK, Json(null, ""), true) == (true, true), "unchecked and accepted");
Check(await Run(HttpStatusCode.Forbidden, "rate limit", false) == (false, true), "no answer is not a pass");

var temp = Path.GetTempFileName();
File.WriteAllBytes(temp, bytes);
using (var http = new HttpClient(new Handler(HttpStatusCode.OK, Json(bad, ""))))
    try { await DownloadCheck.EnsureFileAsync(http, Url, temp); Check(false, "mismatched file"); }
    catch (InvalidDataException) { Check(!File.Exists(temp), "a refused file is deleted"); }

Console.WriteLine("Download checks passed.");

sealed class Handler(HttpStatusCode status, string body) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
        Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
}
