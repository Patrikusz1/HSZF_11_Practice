namespace HSZF_11_Practice.Shared.Models.Listing
{
    public class ListingConfigurator
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public ListingConfigurator()
        {
        }

        public ListingConfigurator(int page, int pageSize)
        {
            Page = page;
            PageSize = pageSize;
        }
    }
}
