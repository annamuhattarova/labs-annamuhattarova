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
        private readonly Service<Workout> _workoutService;
        private readonly Service<AltitudePoint> _altitudeService;
        private readonly BindingSource _workoutBindingSource = new BindingSource();
        private readonly BindingSource _altitudeBindingSource = new BindingSource();
        private Workout _currentWorkout;
        private List<AltitudePoint> _currentAltitudePoints = new List<AltitudePoint>();

        public Form1(Service<Workout> workoutService, Service<AltitudePoint> altitudeService)
        {
            InitializeComponent();
            _workoutService = workoutService;
            _altitudeService = altitudeService;

            SetupTable();
            LoadSavedWorkouts();
        }

        private void SetupTable()
        {
            dgvWorkouts.AutoGenerateColumns = false;
            dgvAltitude.AutoGenerateColumns = false;
            ConfigureGrid<Workout>(dgvWorkouts);
            ConfigureGrid<AltitudePoint>(dgvAltitude);
            dgvWorkouts.DataSource = _workoutBindingSource;
            dgvAltitude.DataSource = _altitudeBindingSource;
        }

        private void ConfigureGrid<T>(DataGridView grid)
        {
            grid.Columns.Clear();
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;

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

        private void LoadSavedWorkouts()
        {
            try
            {
                var workouts = _workoutService.GetAll();
                _workoutBindingSource.DataSource = workouts;
                cmbWorkouts.DataSource = workouts;
                cmbWorkouts.DisplayMember = "DateTime";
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
                openFileDialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";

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
                    string jsonString = File.ReadAllText(openFileDialog.FileName);
                    var data = JsonSerializer.Deserialize<TrainingData>(jsonString);

                    if (data == null || data.DeviceLog == null || data.DeviceLog.Header == null)
                    {
                        throw new InvalidDataException("В файле отсутствуют данные тренировки.");
                    }

                    var header = data.DeviceLog.Header;
                    string activityName = "Другое";
                    if (header.ActivityType == 12) activityName = "Ходьба";
                    else if (header.ActivityType == 3 || header.ActivityType == 1) activityName = "Бег";
                    else if (header.ActivityType == 34) activityName = "Бадминтон";

                    string dateText = header.DateTime;
                    if (DateTime.TryParse(header.DateTime, out DateTime dateTime))
                    {
                        dateText = dateTime.ToString("dd.MM.yyyy HH:mm");
                    }

                    _currentWorkout = new Workout
                    {
                        ActivityType = activityName,
                        DateTime = dateText,
                        Duration = header.Duration,
                        Distance = header.Distance
                    };

                    lblActivityText.Text = "Вид активности: " + activityName;
                    lblDateTimeText.Text = "Дата и время: " + dateText;
                    lblDistanceText.Text = $"Дистанция: {(header.Distance / 1000.0):F2} км";
                    TimeSpan duration = TimeSpan.FromSeconds(header.Duration);
                    lblDurationText.Text = $"Длительность: {duration.Hours} ч {duration.Minutes} мин {duration.Seconds} с";

                    if (data.DeviceLog.Samples != null)
                    {
                        foreach (var sample in data.DeviceLog.Samples)
                        {
                            if (sample.Altitude.HasValue && DateTime.TryParse(sample.TimeISO8601, out DateTime time))
                            {
                                _currentAltitudePoints.Add(new AltitudePoint
                                {
                                    Time = time.ToString("HH:mm:ss"),
                                    Altitude = sample.Altitude.Value
                                });
                            }
                        }
                    }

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
                MessageBox.Show("Сначала загрузите JSON-файл!");
                return;
            }

            try
            {
                _workoutService.Add(_currentWorkout);

                foreach (var point in _currentAltitudePoints)
                {
                    point.WorkoutId = _currentWorkout.Id;
                    _altitudeService.Add(point);
                }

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
            var filtered = _altitudeService.Get(p => p.Altitude > 275.0);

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
        [JsonPropertyName("ActivityType")]
        public int ActivityType { get; set; }
        [JsonPropertyName("DateTime")]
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