using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.data
{
    public class SostavZakaza
    {
        [Key]
        public int КодСоставаЗаказа { get; set; }
        public int КодБлюда { get; set; }
        public int Количество { get; set; }
        public int КодЗаказа { get; set; }
        public decimal Цена { get; set; }
        public decimal Сумма { get; set; }
    }
}
