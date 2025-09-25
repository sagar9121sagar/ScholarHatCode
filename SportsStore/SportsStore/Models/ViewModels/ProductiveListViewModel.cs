namespace SportsStore.Models.ViewModels
{
    public class ProductiveListViewModel
    {
        public IEnumerable<Product> Products { get; set; }= Enumerable.Empty<Product>();
        public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    }
}
