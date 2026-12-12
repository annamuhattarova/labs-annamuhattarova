using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using TrainingViewer.Data;

namespace TrainingViewer.Services.Readers
{
    public sealed class JsonReader : IWorkoutReader
    {
        public WorkoutData Read(string fileName)
        {
            var json = File.ReadAllText(fileName);
            var data = JsonSerializer.Deserialize<TrainingData>(json);

            if (data == null || data.DeviceLog == null || data.DeviceLog.Header == null)
            {
                throw new InvalidDataException("В файле отсутствуют данные тренировки.");
            }

            var header = data.DeviceLog.Header;
            var activityName = GetActivityName(header.ActivityType);
            var dateText = header.DateTime;

            if (DateTime.TryParse(header.DateTime, out var dateTime))
            {
                dateText = dateTime.ToString("dd.MM.yyyy HH:mm", CultureInfo.CurrentCulture);
            }

            var points = new List<AltitudePoint>();
            if (data.DeviceLog.Samples != null)
            {
                foreach (var sample in data.DeviceLog.Samples)
                {
                    if (sample.Altitude.HasValue && DateTime.TryParse(sample.TimeISO8601, out var time))
                    {
                        points.Add(new AltitudePoint
                        {
                            Time = time.ToString("HH:mm:ss", CultureInfo.CurrentCulture),
                            Altitude = sample.Altitude.Value
                        });
                    }
                }
            }

            return new WorkoutData
            {
                Workout = new Workout
                {
                    ActivityType = activityName,
                    DateTime = dateText,
                    Duration = header.Duration,
                    Distance = header.Distance
                },
                AltitudePoints = points
            };
        }

        private static string GetActivityName(int activityType)
        {
            return activityType == 12 ? "Ходьба"
                : activityType == 3 || activityType == 1 ? "Бег"
                : activityType == 34 ? "Бадминтон"
                : "Другое";
        }
    }
}
