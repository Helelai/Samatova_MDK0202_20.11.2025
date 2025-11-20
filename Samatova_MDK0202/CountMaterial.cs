using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samatova_MDK0202
{
    public class CountMaterial
    {
        MDK0202_SamatovaEntities db = new MDK0202_SamatovaEntities();
        public int Count(int productTypeId, int materialTypeId, int neededQuantity, int havedQuantity, double param1, double param2)
        {
            try
            {
                // Берем данные из базы
                Material_type_ materialType = db.Material_type_.FirstOrDefault(mt => mt.Код == materialTypeId);
                Product_type_ productType = db.Product_type_.FirstOrDefault(pt => pt.Код == productTypeId);

                // выполняем расчет
                double quantityForOne = Convert.ToDouble(param1 * param2 * productType.Коэффициент_типа_продукции);
                double additionalNeed = Convert.ToDouble(quantityForOne * materialType.Процент_брака_материала_);


                double productQuantity = Convert.ToDouble(additionalNeed * neededQuantity);

                int totalQuantity;

                if (havedQuantity > neededQuantity)
                {
                    totalQuantity = Convert.ToInt32(Math.Round(productQuantity, 2));
                }
                else
                {
                    neededQuantity = neededQuantity - havedQuantity;
                    productQuantity = productQuantity - Convert.ToDouble(havedQuantity * additionalNeed);
                    totalQuantity = Convert.ToInt32(Math.Round(productQuantity, 2));
                }

                return totalQuantity;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


    }
}
