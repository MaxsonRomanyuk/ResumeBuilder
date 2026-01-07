namespace ResumeBuilder.Client.Models
{
    public class ResumeData
    {
        public string PhotoUrl { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string About { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public List<string> HardSkills { get; set; } = new();
        public List<string> SoftSkills { get; set; } = new();
        public List<string> Languages { get; set; } = new();
        public string Education { get; set; } = string.Empty;
    }
}
