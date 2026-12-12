using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Dynastream.Fit;
using TrainingViewer.Data;

namespace TrainingViewer.Services.Readers
{
    public sealed class FitReader : IWorkoutReader
    {
        public WorkoutData Read(string fileName)
        {
            var fitData = ReadFitData(fileName);
            var session = fitData.Sessions[0];
            var sport = session.GetSport().ToString();
            var startTime = session.GetStartTime().GetDateTime();
            var points = new List<AltitudePoint>();

            foreach (var record in fitData.Records)
            {
                if (record.GetTimestamp() == null || record.GetAltitude() == null)
                {
                    continue;
                }

                points.Add(new AltitudePoint
                {
                    Time = record.GetTimestamp().GetDateTime().ToString("HH:mm:ss", CultureInfo.CurrentCulture),
                    Altitude = Convert.ToDouble(record.GetAltitude())
                });
            }

            return new WorkoutData
            {
                Workout = new Workout
                {
                    ActivityType = GetActivityName(sport),
                    DateTime = startTime.ToString("dd.MM.yyyy HH:mm", CultureInfo.CurrentCulture),
                    Duration = Convert.ToDouble(session.GetTotalElapsedTime()),
                    Distance = Convert.ToDouble(session.GetTotalDistance())
                },
                AltitudePoints = points
            };
        }

        private static string GetActivityName(string sport)
        {
            return sport == "Running" ? "Бег"
                : sport == "Walking" ? "Ходьба"
                : sport == "Badminton" || sport == "Racquet" ? "Бадминтон"
                : "Другое";
        }

        private static FitData ReadFitData(string fileName)
        {
            var fitData = new FitData();
            var decode = new Decode();
            var broadcaster = new MesgBroadcaster();
            decode.MesgEvent += broadcaster.OnMesg;
            decode.MesgDefinitionEvent += broadcaster.OnMesgDefinition;
            broadcaster.RecordMesgEvent += fitData.OnRecordMesg;
            broadcaster.SessionMesgEvent += fitData.OnSessionMesg;

            using (var stream = System.IO.File.OpenRead(fileName))
            {
                decode.Read(stream);
            }

            if (fitData.Sessions.Count == 0)
            {
                throw new InvalidDataException("В FIT-файле отсутствует информация о тренировке.");
            }

            return fitData;
        }
    }
}
