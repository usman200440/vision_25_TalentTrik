using Microsoft.EntityFrameworkCore;
using Vision_2025__GigHire_.Models.auth;
using Vision_2025__GigHire_.Models.Client;
using Vision_2025__GigHire_.Models.Freelance_Owner;
using Vision_2025__GigHire_.Models.Job_Owner;
using Vision_2025__GigHire_.Models.messageBox;

namespace Vision_2025__GigHire_.Models
{
    public class GigHireContext:DbContext
    {
        public readonly IConfiguration Configuration;
        public GigHireContext(IConfiguration configuration) { 
            Configuration = configuration;
        }

        //DB Sets

        public DbSet<Register> registers { get; set; }
        public DbSet<Roles> roles { get; set; }
        public DbSet<ResumeTemplate> resumeTemplates { get; set; }
        public DbSet<Job_Profile> job_Profiles {  get; set; }
        public DbSet<Job_Posting> job_Posts { get; set; }
        public DbSet<Job_Applicant> job_Applicants { get; set; }
        public DbSet<Job_Keyword> job_Keywords { get; set; }
        public DbSet<Job_Responsibilities> job_Responsibilities { get; set; }
        public DbSet<Save_Jobs> save_Jobs { get; set; }
        public DbSet<ChatMessage> chatMessages { get; set; }
        public DbSet<Reports> reports { get; set; }
        public DbSet<Prefields> prefields { get; set; }
        public DbSet<Gig> gigs { get; set; }
        public DbSet<GigPackage> gigPackages { get; set; }
        public DbSet<GigImage> gigImages { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<Faq> faqs { get; set; }
        public DbSet<Orderitem> ordersitem { get; set; }    
        public DbSet<Payment> payment { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connection_string = Configuration.GetConnectionString("connection_string");
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(connection_string);
        }
    }
}
