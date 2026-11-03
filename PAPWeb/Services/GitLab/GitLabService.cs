﻿// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using PAP.Web.Models.ExtDataService;
using PAP.Web.Models.GitLab;
using PAP.Web.Services.ExternalDataService;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PAP.Web.Services.GitLab
{
    public partial class GitLabService : ExternalServiceBase<ProjectTemplate, UpdateIssueModel, GitLabIssue>, IExternalCommentService, IExternalMasterIssueLookup
    {
        public const string DefaultMasterIssueLabel = "Project Master";
        public const string DefaultMasterIssueTitlePrefix = "Project Master Issue:";

        internal static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);
        private const int PageSize = 100;
        private const int MaxSearchPages = 5;
        private const int MaxNotePages = 50;

        private readonly IMemoryCache _cache;
        private readonly string _masterIssueLabel;
        private readonly string _masterIssueTitlePrefix;

        public GitLabService(HttpClient httpClient, IOptionsSnapshot<Dictionary<string, ExternalDataServiceOptions>> options,
            ILoggerFactory loggerFactory, IMemoryCache cache)
            : base(httpClient, options.Value["GitLab"], loggerFactory)
        {
            _cache = cache;
            _masterIssueLabel = string.IsNullOrWhiteSpace(_options.MasterIssueLabel) ? DefaultMasterIssueLabel : _options.MasterIssueLabel.Trim();
            _masterIssueTitlePrefix = string.IsNullOrWhiteSpace(_options.MasterIssueTitlePrefix) ? DefaultMasterIssueTitlePrefix : _options.MasterIssueTitlePrefix.Trim();
        }

        private string IssuesApiUrl => $"{GetProjectApiUrl(_options.NameSpace?.ProjectId.ToString() ?? "")}/issues";

        /// <summary>
        /// Master issues are created outside PAP; PAP only looks them up and comments on approval
        /// (<see cref="FindMasterIssueAsync"/>, <see cref="AddCommentAsync"/>).
        /// </summary>
        public override Task<ExternalProjectResult<GitLabIssue>> CreateProjectAsync(ProjectTemplate model) =>
            throw new NotSupportedException("PAP does not create GitLab master issues.");

        public override async Task<GitLabIssue?> GetProjectAsync(string externalId)
        {
            using var response = await _httpClient.GetAsync($"{IssuesApiUrl}/{Uri.EscapeDataString(externalId)}");
            if (!response.IsSuccessStatusCode)
                return null;
            return JsonSerializer.Deserialize<GitLabIssue>(await response.Content.ReadAsStringAsync());
        }

        public override Task<ExternalProjectResult<GitLabIssue>> UpdateProjectAsync(string externalId, UpdateIssueModel model) =>
            Task.FromResult(new ExternalProjectResult<GitLabIssue> { Success = false });

        public override async Task<GitLabIssue?> FindProjectAsync(string search)
        {
            try
            {
                return await FindMasterIssueAsync(search);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "GitLab master issue lookup failed for record {RecordId}", search);
                return null;
            }
        }

        /// <summary>
        /// Finds the master issue whose project information table holds exactly this record ID.
        /// Open and closed issues count. Several matches are resolved by the master label and the
        /// title prefix; a remaining ambiguity throws, so PAP never links or comments on a wrong issue.
        /// </summary>
        public async Task<GitLabIssue?> FindMasterIssueAsync(string recordId)
        {
            if (string.IsNullOrWhiteSpace(recordId) || !RecordIdValue().IsMatch(recordId))
                throw new ArgumentException("Invalid record ID.", nameof(recordId));

            var cacheKey = $"gitlab-master-issue:{_options.NameSpace?.ProjectId}:{recordId}";
            if (_cache.TryGetValue(cacheKey, out int cachedIid))
            {
                // The cache only saves the search; the issue itself is read and checked again.
                var cached = await GetProjectAsync(cachedIid.ToString());
                if (cached is not null && IsRecord(cached, recordId))
                    return WithTrustedUrl(cached);
                _cache.Remove(cacheKey);
            }

            var candidates = new List<GitLabIssue>();
            for (var page = 1; ; page++)
            {
                if (page > MaxSearchPages)
                    throw new InvalidOperationException("GitLab master issue search returned too many results.");
                var url = $"{IssuesApiUrl}?search={Uri.EscapeDataString(recordId)}&in=description&state=all&per_page={PageSize}&page={page}";
                using var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var issues = JsonSerializer.Deserialize<GitLabIssue[]>(await response.Content.ReadAsStringAsync())
                    ?? throw new InvalidOperationException("Unexpected GitLab issue lookup response.");
                candidates.AddRange(issues.Where(issue => IsRecord(issue, recordId)));
                if (issues.Length < PageSize)
                    break;
            }

            var issue = SelectMasterIssue(candidates, recordId);
            if (issue is null)
                return null;
            _cache.Set(cacheKey, issue.Iid, CacheDuration);
            return WithTrustedUrl(issue);
        }

        private GitLabIssue? SelectMasterIssue(List<GitLabIssue> candidates, string recordId)
        {
            if (candidates.Count <= 1)
                return candidates.FirstOrDefault();

            var ranked = candidates
                .GroupBy(issue => (HasMasterLabel(issue) ? 2 : 0) + (HasMasterTitle(issue) ? 1 : 0))
                .OrderByDescending(group => group.Key)
                .First()
                .ToList();
            if (ranked.Count == 1)
                return ranked[0];

            _logger.LogWarning("Several GitLab master issues hold record {RecordId}: {Issues}",
                recordId, string.Join(", ", ranked.Select(issue => $"#{issue.Iid}")));
            throw new InvalidOperationException("Multiple GitLab master issues match the project.");
        }

        private bool HasMasterLabel(GitLabIssue issue) =>
            issue.Labels?.Any(label => string.Equals(label?.Trim(), _masterIssueLabel, StringComparison.OrdinalIgnoreCase)) == true;

        private bool HasMasterTitle(GitLabIssue issue) =>
            issue.Title?.TrimStart().StartsWith(_masterIssueTitlePrefix, StringComparison.OrdinalIgnoreCase) == true;

        private static bool IsRecord(GitLabIssue issue, string recordId) =>
            string.Equals(ReadRecordId(issue.Description), recordId, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Reads the record ID from the row <c>| Record ID | `hash` |</c> of the project information table.
        /// Missing or contradicting rows yield <c>null</c>.
        /// </summary>
        public static string? ReadRecordId(string? description)
        {
            if (string.IsNullOrEmpty(description))
                return null;
            var values = RecordIdRow().Matches(description)
                .Select(match => match.Groups["id"].Value.ToLowerInvariant())
                .Distinct()
                .ToList();
            return values.Count == 1 ? values[0] : null;
        }

        /// <summary>Keeps the link only if it points to the configured GitLab host.</summary>
        private GitLabIssue WithTrustedUrl(GitLabIssue issue)
        {
            var apiHost = _httpClient.BaseAddress?.Host;
            if (!Uri.TryCreate(issue.WebUrl, UriKind.Absolute, out var uri)
                || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
                || !string.Equals(uri.Host, apiHost, StringComparison.OrdinalIgnoreCase))
            {
                if (issue.WebUrl is not null)
                    _logger.LogWarning("GitLab master issue #{Iid} has an unexpected web URL", issue.Iid);
                issue.WebUrl = null;
            }
            return issue;
        }

        /// <summary>
        /// True if a note holds the marker as a line of its own. Values PAP writes always sit inside
        /// table rows, so a marker copied into a request text never counts.
        /// </summary>
        public async Task<bool> HasCommentAsync(string externalId, string marker)
        {
            var cacheKey = $"gitlab-note:{_options.NameSpace?.ProjectId}:{externalId}:{marker}";
            if (_cache.TryGetValue(cacheKey, out bool _))
                return true;

            for (var page = 1; page <= MaxNotePages; page++)
            {
                var url = $"{IssuesApiUrl}/{Uri.EscapeDataString(externalId)}/notes?sort=asc&per_page={PageSize}&page={page}";
                using var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                var notes = document.RootElement;
                foreach (var note in notes.EnumerateArray())
                {
                    if (note.TryGetProperty("body", out var body) && HasMarkerLine(body.GetString(), marker))
                    {
                        // A written note stays; only the positive result is cached.
                        _cache.Set(cacheKey, true, CacheDuration);
                        return true;
                    }
                }
                if (notes.GetArrayLength() < PageSize)
                    return false;
            }
            throw new InvalidOperationException("GitLab master issue has too many notes to check.");
        }

        public static bool HasMarkerLine(string? body, string marker) =>
            body?.Split('\n').Any(line => string.Equals(line.Trim(), marker, StringComparison.Ordinal)) == true;

        /// <summary>
        /// Not supported: the link of a master issue is its <see cref="GitLabIssue.WebUrl"/>
        /// from <see cref="FindMasterIssueAsync"/>.
        /// </summary>
        public override string GetProjectUrl(string externalId) => string.Empty;

        public async Task<bool> AddCommentAsync(string externalId, string comment)
        {
            var url = $"{IssuesApiUrl}/{Uri.EscapeDataString(externalId)}/notes";
            var json = JsonSerializer.Serialize(new { body = comment });
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
                return true;

            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("GitLab rejected the comment on master issue #{Iid}: {Status} {Error}",
                externalId, (int)response.StatusCode, error.Length > 500 ? error[..500] : error);
            return false;
        }

        [GeneratedRegex(@"^[0-9a-fA-F]{6,64}$")]
        private static partial Regex RecordIdValue();

        // "| Record ID | `f73460dae506` |" with or without the outer pipes, backticks or bold label.
        [GeneratedRegex(@"^[ \t]*\|?[ \t]*\**[ \t]*Record[ \t_-]?ID[ \t]*\**[ \t]*\|[ \t]*`?[ \t]*(?<id>[0-9a-fA-F]{6,64})[ \t]*`?[ \t]*(\||\r?$)",
            RegexOptions.IgnoreCase | RegexOptions.Multiline)]
        private static partial Regex RecordIdRow();
    }
}
