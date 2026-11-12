namespace HSZF_11_Practice.Shared.Models.Listing
{
    public class MovieListingConfigurator : ListingConfigurator
    {
        public int? YearFilter { get; set; } = null;

        public MovieListingConfigurator() : base()
        {
        }

        public MovieListingConfigurator(int page, int pageSize) : base(page, pageSize)
        {
        }

        public MovieListingConfigurator(int page, int pageSize, int yearFilter) : this(page, pageSize)
        {
            YearFilter = yearFilter;
        }
    }
}
