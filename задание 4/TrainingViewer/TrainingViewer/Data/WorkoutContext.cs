using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TrainingViewer.Attributes;

namespace TrainingViewer.Data
{
    public class Workout
    {
        [ColumnVisible(false)]
        public int Id { get; set; }

        [ColumnTitle("Вид активности"), ColumnWidth(110)]
        public string ActivityType { get; set; }

        [ColumnTitle("Дата и время"), ColumnWidth(120)]
        public string DateTime { get; set; }

        [ColumnTitle("Длительность, с"), ColumnWidth(100)]
        public double Duration { get; set; }

        [ColumnTitle("Дистанция, м"), ColumnWidth(100)]
        public double Distance { get; set; }

        [ColumnVisible(false)]
        public List<AltitudePoint> AltitudePoints { get; set; } = new List<AltitudePoint>();
    }

    public class AltitudePoint
    {
        [ColumnVisible(false)]
        public int Id { get; set; }

        [ColumnTitle("Время"), ColumnWidth(120)]
        public string Time { get; set; }

        [ColumnTitle("Высота, м"), ColumnWidth(120)]
        public double Altitude { get; set; }

        [ColumnTitle("ID тренировки"), ColumnWidth(110)]
        public int WorkoutId { get; set; }

        [ColumnVisible(false)]
        public Workout Workout { get; set; }
    }

    public class WorkoutContext : DbContext
    {
        // ВАЖНО: Только такой конструктор! Без пустого () { }
        public WorkoutContext(DbContextOptions<WorkoutContext> options) : base(options)
        {
        }

        public DbSet<Workout> Workouts { get; set; }
        public DbSet<AltitudePoint> AltitudePoints { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Workout>()
                .HasMany(workout => workout.AltitudePoints)
                .WithOne(point => point.Workout)
                .HasForeignKey(point => point.WorkoutId);
        }
    }
}