using System;
using System.IO;

namespace TrainingViewer.Services.Readers
{
    public sealed class WorkoutReaderFactory
    {
        public IWorkoutReader Create(string fileName)
        {
            switch (Path.GetExtension(fileName).ToLowerInvariant())
            {
                case ".json":
                    return new JsonReader();
                case ".fit":
                    return new FitReader();
                default:
                    throw new NotSupportedException("Формат файла не поддерживается.");
            }
        }
    }
}
