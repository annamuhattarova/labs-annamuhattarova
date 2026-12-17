using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.data
{
    public class Zakaz
    {
        [Key]
        public int КодЗаказа { get; set; }
        public string ДатаЗаказа { get; set; }
        public int КодОфицианта { get; set; }
        public int КодСотрудника { get; set; }
    }
}
