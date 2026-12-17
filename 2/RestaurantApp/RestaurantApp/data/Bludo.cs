using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.data
{
    public class Bludo
    {
        [Key]
        public int КодБлюда { get; set; }
        public string НазваниеБлюда { get; set; }
        public string ПереченьПродуктов { get; set; }
        public string НормаРасхода { get; set; }
        public decimal Стоимость { get; set; }
    }
}
