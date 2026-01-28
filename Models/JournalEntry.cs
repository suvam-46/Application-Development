using System;

namespace JournalApp.Models
{
    public class JournalEntry
    {
        public int Id { get; set; }
        
        // Use '?? ""' in your service to ensure these aren't null
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string PrimaryMood { get; set; } = string.Empty;
        
        // If you are using Tags as a comma-separated string
        public string Tags { get; set; } = string.Empty;
        
        public string Category { get; set; } = "General";

        // CRITICAL: Must be DateTime for Dashboard sorting and filtering
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Helper property to display nice dates in the UI
        public string DisplayDate => CreatedAt.ToString("MMM dd, yyyy");
    }
}