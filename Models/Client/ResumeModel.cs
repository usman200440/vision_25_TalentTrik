namespace Vision_2025__GigHire_.Models.Client
{
    public class ResumeModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string LinkedIn_Link { get; set; }
        public string Objective { get; set; }
        public string About { get; set; }

        public List<string> Skills { get; set; }
        public List<string> TechnicalSkills { get; set; }
        public List<string> Education { get; set; }
        public List<string> Experience { get; set; }
        public List<ProjectModel> Projects { get; set; }

        public string SelectedTemplate { get; set; }
    }

    public class ProjectModel
    {
        public string ProjectName { get; set; }
        public string GitHubLink { get; set; }
        public string Description { get; set; }
    }
}
