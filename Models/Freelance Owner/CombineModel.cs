namespace Vision_2025__GigHire_.Models.Freelance_Owner
{
    public class CombineModel
    {
        public Gig gig { get; set; }
        public ICollection<GigPackage> Packages { get; set; }
        public GigImage image { get; set; }
        public ICollection<Faq> Faq { get; set; }
    }
}
