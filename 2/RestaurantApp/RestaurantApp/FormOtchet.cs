using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using FastReport;
using FastReport.Export.PdfSimple;
using RestaurantApp.data;

namespace RestaurantApp
{
    public partial class FormOtchet : Form
    {
        private readonly RestaurantContext _context;

        public FormOtchet()
        {
            InitializeComponent();
            _context = new RestaurantContext();
        }

        // 1. Отчёт по доходам ресторана за произвольный период
        private void btnDohody_Click(object sender, EventArgs e)
        {
            DateTime dateFrom = dtpFrom.Value.Date;
            DateTime dateTo = dtpTo.Value.Date;

            if (dateFrom > dateTo)
            {
                MessageBox.Show("Дата начала не может быть больше даты окончания.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Загружаем таблицы из SQLite
            var zakazy = _context.Zakazy.ToList();
            var sostav = _context.SostavZakaza.ToList();
            var sotrudniki = _context.Sotrudniki.ToList();

            // Фильтруем заказы по выбранному периоду и считаем сумму по каждому заказу
            var reportData = zakazy
                .Where(z => DateTime.TryParseExact(z.ДатаЗаказа, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d)
                            && d >= dateFrom && d <= dateTo)
                .Select(z =>
                {
                    var ofic = sotrudniki.FirstOrDefault(s => s.КодСотрудника == z.КодОфицианта);
                    decimal orderSum = sostav.Where(sz => sz.КодЗаказа == z.КодЗаказа).Sum(sz => sz.Сумма);

                    return new
                    {
                        КодЗаказа = z.КодЗаказа,
                        ДатаЗаказа = z.ДатаЗаказа,
                        Официант = ofic != null ? $"{ofic.Фамилия} {ofic.Имя}" : $"ID: {z.КодОфицианта}",
                        СуммаЗаказа = orderSum
                    };
                })
                .ToList();

            decimal totalSum = reportData.Sum(x => x.СуммаЗаказа);

            using (var report = new Report())
            {
                report.Load("OTCHETdohody.frx");
                report.RegisterData(reportData, "dohody");
                report.SetParameterValue("dateFrom", dateFrom.ToString("dd.MM.yyyy"));
                report.SetParameterValue("dateTo", dateTo.ToString("dd.MM.yyyy"));
                report.SetParameterValue("totalSum", totalSum);
                report.Prepare();

                SavePdf(report, $"Отчёт_доходы_{dateFrom:dd.MM.yyyy}-{dateTo:dd.MM.yyyy}");
            }
        }

        // 2. Отчёт по заказанным блюдам с сортировкой по популярности
        private void btnPopular_Click(object sender, EventArgs e)
        {
            var bluda = _context.Bluda.ToList();
            var sostav = _context.SostavZakaza.ToList();

            // Группируем по блюдам, суммируем количество и сортируем по убыванию
            var popularData = sostav
                .GroupBy(sz => sz.КодБлюда)
                .Select(g =>
                {
                    var bludo = bluda.FirstOrDefault(b => b.КодБлюда == g.Key);
                    return new
                    {
                        НазваниеБлюда = bludo != null ? bludo.НазваниеБлюда : $"Блюдо №{g.Key}",
                        КоличествоПорций = g.Sum(x => x.Количество),
                        ОбщаяСумма = g.Sum(x => x.Сумма)
                    };
                })
                .OrderByDescending(x => x.КоличествоПорций)
                .ToList();

            using (var report = new Report())
            {
                report.Load("OTCHETpopular.frx");
                report.RegisterData(popularData, "popular");
                report.Prepare();

                SavePdf(report, "Отчёт_популярность_блюд");
            }
        }

        // Общий метод сохранения в PDF через SaveFileDialog
        private void SavePdf(Report report, string defaultFileName)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Сохранить отчёт как PDF";
                sfd.Filter = "PDF файлы (*.pdf)|*.pdf";
                sfd.DefaultExt = "pdf";
                sfd.FileName = defaultFileName;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var pdfExport = new PDFSimpleExport())
                    {
                        report.Export(pdfExport, sfd.FileName);
                    }
                    MessageBox.Show("Отчёт успешно сохранён!", "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
