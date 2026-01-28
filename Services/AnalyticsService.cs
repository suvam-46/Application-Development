using JournalApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace JournalApp.Services
{
    public class AnalyticsService
    {
        public Dictionary<string, int> MoodDistribution(List<JournalEntry> entries)
        {
            if (entries == null || !entries.Any()) return new Dictionary<string, int>();

            return entries
                .Where(e => !string.IsNullOrWhiteSpace(e.PrimaryMood))
                .GroupBy(e => e.PrimaryMood)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public string MostFrequentMood(List<JournalEntry> entries)
        {
            if (entries == null || !entries.Any()) return "None";

            return entries
                .Where(e => !string.IsNullOrWhiteSpace(e.PrimaryMood))
                .GroupBy(e => e.PrimaryMood)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key ?? "None";
        }

        public int CurrentStreak(List<JournalEntry> entries)
        {
            if (entries == null || !entries.Any()) return 0;

            var dates = entries.Select(e => e.CreatedAt.Date)
                               .Distinct()
                               .OrderByDescending(d => d)
                               .ToList();

            int streak = 0;
            DateTime today = DateTime.Today;

            // If the newest entry isn't today or yesterday, the streak is zero
            if (dates[0] < today.AddDays(-1)) return 0;

            DateTime checkDate = dates[0];
            foreach (var date in dates)
            {
                if (date == checkDate.AddDays(-streak))
                    streak++;
                else break;
            }
            return streak;
        }

        public int LongestStreak(List<JournalEntry> entries)
        {
            if (entries == null || !entries.Any()) return 0;

            var dates = entries.Select(e => e.CreatedAt.Date)
                               .Distinct()
                               .OrderBy(d => d)
                               .ToList();

            int longest = 0;
            int current = 1;

            for (int i = 1; i < dates.Count; i++)
            {
                if (dates[i] == dates[i - 1].AddDays(1))
                    current++;
                else
                {
                    longest = Math.Max(longest, current);
                    current = 1;
                }
            }
            return Math.Max(longest, current);
        }
    }
}