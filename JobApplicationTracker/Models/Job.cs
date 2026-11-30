namespace JobApplicationTracker.Models
{
    public class Job
    {
        public int Id { get; set; }
        public string JobTitle { get; set; }
        public string? CompanyName { get; set; }
        public string? JobDescription { get; set; }
        public string? JobType { get; set; }
        public string JobStatus { get; set; }
        public DateOnly? DateApplied { get; set; }
        public string? JobUrl { get; set; }
        public string Location { get; set; }
        public string? AdditionalNotes { get; set; }

        public string? UserId { get; set; }

        public Job()
        {
            
        }
    }
}
