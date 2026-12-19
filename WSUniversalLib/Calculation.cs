using System;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            decimal categoryFactor;
            switch (categoryId)
            {
                case 1:
                    categoryFactor = 1.15m;
                    break;
                case 2:
                    categoryFactor = 1.4m;
                    break;
                case 3:
                    categoryFactor = 2.05m;
                    break;
                default:
                    return -1;
            }

            decimal loss;
            switch (supplierId)
            {
                case 1:
                    loss = 0.003m;
                    break;
                case 2:
                    loss = 0.0012m;
                    break;
                default:
                    return -1;
            }

            if (count <= 0 || float.IsNaN(price) || float.IsInfinity(price) || price <= 0 ||
                float.IsNaN(discount) || discount < 0 || discount > 100)
                return -1;

            if (discount == 100)
                return 0;

            if (price >= (float)decimal.MaxValue)
                return -1;

            decimal discountedPrice = (decimal)price * (1 - (decimal)discount / 100);
            if (discountedPrice > int.MaxValue)
                return -1;

            // Делим на долю товара, которая доходит до склада.
            decimal baseAmount = count * discountedPrice * categoryFactor;
            decimal result = Math.Ceiling(baseAmount / (1 - loss));
            return result > int.MaxValue ? -1 : Math.Max(1, (int)result);
        }
    }
}
