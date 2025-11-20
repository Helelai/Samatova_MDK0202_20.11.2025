using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samatova_MDK0202
{
    public class PartnerApplicationView
    {
        // Объединенные тип и имя
        public int id { get; set; }
        public string typeName { get; set; }
        public string address { get; set; }
        public string phoneNumber { get; set; }
        public string rating { get; set; }
        public string totalPrice { get; set; }

        // Конструктор
        public PartnerApplicationView(int id, string typeName, string address, string phoneNumber, string rating, string totalPrice)
        {
            this.id = id;
            this.typeName = typeName;
            this.address = address;
            this.phoneNumber = phoneNumber;
            this.rating = rating;
            this.totalPrice = totalPrice;
        }

        // Переопределение вывода
        public override string ToString()
        {
            return $"{typeName} {address} {phoneNumber} {rating} {totalPrice}";
        }
    }
}
