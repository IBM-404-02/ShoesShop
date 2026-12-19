using System.Linq;

namespace ShoesShop
{
    public partial class CustomerOrder
    {
        public string Articles => string.Join(", ", OrderItem.OrderBy(item => item.Article)
            .Select(item => item.Article + " × " + item.Quantity));
    }
}
