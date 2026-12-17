using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;
using TrainingViewer.Attributes;
using TrainingViewer.Data;
using TrainingViewer.Services;

namespace TrainingViewer
{
    public partial class Form1 : Form
    {
        //Сервисы для работы с таблицами
        private readonly Service<Workout> _workoutService;
        private readonly Service<AltitudePoint> _altitudeService;
        private readonly WorkoutReaderFactory _readerFactory = new WorkoutReaderFactory();
        //Связывает списки данных с таблицами 
        private readonly BindingSource _workoutBindingSource = new BindingSource();
        private readonly BindingSource _altitudeBindingSource = new BindingSource();
        //екущая загруженная из файла тренировка (до сохранения в БД)
        private Workout _currentWorkout;
        //Список точек высоты текущей тренировки (вариант № 3)
        private List<AltitudePoint> _currentAltitudePoints = new List<AltitudePoint>();

        public Form1(Service<Workout> workoutService, Service<AltitudePoint> altitudeService)
        {
            InitializeComponent();
            _workoutService = workoutService;
            _altitudeService = altitudeService;

            SetupTable(); //Настройка столбоцов через атрибуты 
            LoadSavedWorkouts(); //Загрузка уже сохраненной тренеровки из бд 
        }
        //Настройка обеих таблиц 
        private void SetupTable()
        {
            dgvWorkouts.AutoGenerateColumns = false;
            dgvAltitude.AutoGenerateColumns = false;
            //вызов метода настройки для обеих моделей 
            ConfigureGrid<Workout>(dgvWorkouts);
            ConfigureGrid<AltitudePoint>(dgvAltitude);
            //Привязка таблиц 
            dgvWorkouts.DataSource = _workoutBindingSource;
            dgvAltitude.DataSource = _altitudeBindingSource;
        }

        private void ConfigureGrid<T>(DataGridView grid)
        {
            grid.Columns.Clear();
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.ReadOnly = true; //Запрещаем редактировать ячейки вручную
            grid.AllowUserToAddRows = false; //Убираем пустую строку добавления снизу

            foreach (PropertyInfo property in typeof(T).GetProperties())
            {
                ColumnTitleAttribute title = property.GetCustomAttribute<ColumnTitleAttribute>();
                ColumnWidthAttribute width = property.GetCustomAttribute<ColumnWidthAttribute>();
                ColumnVisibleAttribute visible = property.GetCustomAttribute<ColumnVisibleAttribute>();
                var column = new DataGridViewTextBoxColumn
                {
                    DataPropertyName = property.Name,
                    Name = property.Name,
                    HeaderText = title == null ? property.Name : title.Value,
                    Visible = visible == null || visible.Value
                };

                if (width != null)
                {
                    column.Width = width.Value;
                }

                grid.Columns.Add(column);
            }
        }
        //Загрузка списка всех сохраненных тренировок из бд
        private void LoadSavedWorkouts()
        {
            try
            {
                //Получаем все тренировки 
                var workouts = _workoutService.GetAll();
                _workoutBindingSource.DataSource = workouts;
         
                cmbWorkouts.DataSource = workouts;
                cmbWorkouts.DisplayMember = "DateTime"; //В списке отображаем дату и время
            }
            catch (Exception ex)
            {
                lblError.Text = "Ошибка загрузки БД: " + ex.Message;
            }
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Workout files (*.json;*.fit)|*.json;*.fit|JSON files (*.json)|*.json|FIT files (*.fit)|*.fit|All files (*.*)|*.*";

                if (openFileDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                txtFileName.Text = openFileDialog.SafeFileName;
                lblError.Text = "";
                _currentWorkout = null;
                _currentAltitudePoints = new List<AltitudePoint>();
                _altitudeBindingSource.DataSource = _currentAltitudePoints;
                _altitudeBindingSource.ResetBindings(false);

                try
                {
                    WorkoutData workoutData = _readerFactory.Create(openFileDialog.FileName).Read(openFileDialog.FileName);  //десерилизация
                    _currentWorkout = workoutData.Workout;
                    _currentAltitudePoints = workoutData.AltitudePoints;

                    lblActivityText.Text = "Вид активности: " + _currentWorkout.ActivityType;
                    lblDateTimeText.Text = "Дата и время: " + _currentWorkout.DateTime;
                    lblDistanceText.Text = $"Дистанция: {(_currentWorkout.Distance / 1000.0):F2} км";
                    TimeSpan duration = TimeSpan.FromSeconds(_currentWorkout.Duration);
                    lblDurationText.Text = $"Длительность: {duration.Hours} ч {duration.Minutes} мин {duration.Seconds} с";

                    _altitudeBindingSource.DataSource = _currentAltitudePoints;
                    _altitudeBindingSource.ResetBindings(false);
                }
                catch (Exception ex)
                {
                    _currentWorkout = null;
                    _currentAltitudePoints.Clear();
                    _altitudeBindingSource.ResetBindings(false);
                    lblError.Text = "Ошибка при чтении: " + ex.Message;
                }
            }
        }

        private void btnSaveToDb_Click(object sender, EventArgs e)
        {
            if (_currentWorkout == null)
            {
                MessageBox.Show("Сначала загрузите файл тренировки!");
                return;
            }

            try
            {
                _currentWorkout.AltitudePoints = _currentAltitudePoints;
                _workoutService.Add(_currentWorkout);

                MessageBox.Show("Успешно сохранено в БД!");
                _currentWorkout = null;
                LoadSavedWorkouts();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при сохранении: " + ex.Message); }
        }

        private void btnLoadFromDb_Click(object sender, EventArgs e)
        {
            Workout selectedWorkout = null;

            if (dgvWorkouts.CurrentRow != null && dgvWorkouts.CurrentRow.DataBoundItem is Workout w1)
                selectedWorkout = w1;
            else if (cmbWorkouts.SelectedItem is Workout w2)
                selectedWorkout = w2;

            if (selectedWorkout != null)
            {
                _currentWorkout = null;
                lblActivityText.Text = "Вид активности: " + selectedWorkout.ActivityType;
                lblDateTimeText.Text = "Дата и время: " + selectedWorkout.DateTime;
                lblDistanceText.Text = $"Дистанция: {(selectedWorkout.Distance / 1000.0):F2} км";
                TimeSpan duration = TimeSpan.FromSeconds(selectedWorkout.Duration);
                lblDurationText.Text = $"Длительность: {duration.Hours} ч {duration.Minutes} мин {duration.Seconds} с";

                var points = _altitudeService.Get(p => p.WorkoutId == selectedWorkout.Id);
                _altitudeBindingSource.DataSource = points;
                _altitudeBindingSource.ResetBindings(false);
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            var displayedPoints = _altitudeBindingSource.DataSource as IEnumerable<AltitudePoint>;
            if (displayedPoints == null)
            {
                displayedPoints = _altitudeService.GetAll();
            }

            var filtered = displayedPoints.Where(p => p.Altitude > 275.0).ToList();

            _altitudeBindingSource.DataSource = filtered;
            _altitudeBindingSource.ResetBindings(false);
            MessageBox.Show($"Найдено точек с высотой > 275: {filtered.Count}");
        }

        private void lblError_Click(object sender, EventArgs e) { }
        private void lblActivityText_Click(object sender, EventArgs e) { }
        private void lblDateTimeText_Click(object sender, EventArgs e) { }
        private void lblDistanceText_Click(object sender, EventArgs e) { }
        private void lblDurationText_Click(object sender, EventArgs e) { }
    }

    public class TrainingData
    {
        [JsonPropertyName("DeviceLog")]
        public DeviceLog DeviceLog { get; set; }
    }
    public class DeviceLog
    {
        [JsonPropertyName("Header")]
        public Header Header { get; set; }
        [JsonPropertyName("Samples")]
        public List<Sample> Samples { get; set; }
    }
    public class Header
    {
        [JsonPropertyName("ActivityType")]  //атрибут 
        public int ActivityType { get; set; }
        [JsonPropertyName("DateTime")] // атрибу 
        public string DateTime { get; set; }
        [JsonPropertyName("Duration")]
        public double Duration { get; set; }
        [JsonPropertyName("Distance")]
        public double Distance { get; set; }
    }
    public class Sample
    {
        [JsonPropertyName("TimeISO8601")]
        public string TimeISO8601 { get; set; }
        [JsonPropertyName("Altitude")]
        public double? Altitude { get; set; }
    }
}