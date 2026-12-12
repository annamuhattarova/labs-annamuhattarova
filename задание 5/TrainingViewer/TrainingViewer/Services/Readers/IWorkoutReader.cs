using System.Collections.Generic;
using TrainingViewer.Data;

namespace TrainingViewer.Services.Readers
{
    public interface IWorkoutReader
    {
        WorkoutData Read(string fileName);
    }

    public sealed class WorkoutData
    {
        public Workout Workout { get; set; }
        public List<AltitudePoint> AltitudePoints { get; set; }
    }
}
