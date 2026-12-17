using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.data
{
    public class Sotrudnik
    {
        [Key]
        public int КодСотрудника { get; set; }
        public string Фамилия { get; set; }
        public string Имя { get; set; }
        public string Отчество { get; set; }
        public string ДатаРождения { get; set; }
        public string Адрес { get; set; }
        public string Телефон { get; set; }
        public string Должность { get; set; }
    }
}
