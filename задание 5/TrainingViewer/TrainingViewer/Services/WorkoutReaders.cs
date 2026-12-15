using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TrainingViewer.Data;

namespace TrainingViewer.Services
{
    public class WorkoutData
    {
        public Workout Workout { get; set; }
        public List<AltitudePoint> AltitudePoints { get; set; } = new List<AltitudePoint>();
    }

    public interface IWorkoutReader
    {
        WorkoutData Read(string fileName);
    }

    public class FitData
    {
        public List<FitMessage> Records { get; } = new List<FitMessage>();
        public List<FitMessage> Sessions { get; } = new List<FitMessage>();
        public List<FitMessage> Laps { get; } = new List<FitMessage>();

        public static FitData Read(string fileName)
        {
            byte[] bytes = File.ReadAllBytes(fileName);
            if (bytes.Length < 12 || bytes[0] < 12 || bytes[0] > bytes.Length)
            {
                throw new InvalidDataException("Некорректный FIT-файл.");
            }

            int headerSize = bytes[0];
            uint dataSize = ReadUInt32(bytes, 4, false);
            long dataEnd = (long)headerSize + dataSize;
            if (dataEnd > bytes.Length)
            {
                throw new InvalidDataException("FIT-файл повреждён или обрезан.");
            }

            var result = new FitData();
            var definitions = new Dictionary<int, FitDefinition>();
            int position = headerSize;
            long? lastTimestamp = null;

            while (position < dataEnd)
            {
                byte messageHeader = bytes[position++];
                bool compressedTimestamp = (messageHeader & 0x80) != 0;
                bool isDefinition = !compressedTimestamp && (messageHeader & 0x40) != 0;
                bool hasDeveloperFields = !compressedTimestamp && (messageHeader & 0x20) != 0;
                int localType = compressedTimestamp ? (messageHeader >> 5) & 0x03 : messageHeader & 0x0F;

                if (isDefinition)
                {
                    if (position + 5 > dataEnd) throw new InvalidDataException("Определение FIT-сообщения повреждено.");
                    position++;
                    bool bigEndian = bytes[position++] != 0;
                    ushort globalType = ReadUInt16(bytes, position, bigEndian);
                    position += 2;
                    int fieldCount = bytes[position++];
                    var fields = new List<FitField>();
                    int developerFieldBytes = 0;
                    for (int i = 0; i < fieldCount; i++)
                    {
                        if (position + 3 > dataEnd) throw new InvalidDataException("Определение FIT-полей повреждено.");
                        fields.Add(new FitField(bytes[position], bytes[position + 1], bytes[position + 2]));
                        position += 3;
                    }

                    if (hasDeveloperFields)
                    {
                        if (position >= dataEnd) throw new InvalidDataException("Определение FIT-полей повреждено.");
                        int developerCount = bytes[position++];
                        for (int i = 0; i < developerCount; i++)
                        {
                            if (position + 3 > dataEnd) throw new InvalidDataException("Определение FIT-полей повреждено.");
                            developerFieldBytes += bytes[position + 1];
                            position += 3;
                        }
                    }

                    definitions[localType] = new FitDefinition(globalType, bigEndian, fields, developerFieldBytes);
                    continue;
                }

                FitDefinition definition;
                if (!definitions.TryGetValue(localType, out definition))
                {
                    throw new InvalidDataException("В FIT-файле отсутствует определение сообщения.");
                }

                var message = new FitMessage();
                foreach (var field in definition.Fields)
                {
                    if (position + field.Size > dataEnd) throw new InvalidDataException("Данные FIT-сообщения повреждены.");
                    message.Fields[field.Number] = ReadField(bytes, position, field, definition.BigEndian);
                    position += field.Size;
                }

                if (definition.DeveloperFieldBytes > 0)
                {
                    if (position + definition.DeveloperFieldBytes > dataEnd) throw new InvalidDataException("Данные FIT-сообщения повреждены.");
                    position += definition.DeveloperFieldBytes;
                }

                if (compressedTimestamp)
                {
                    if (lastTimestamp.HasValue)
                    {
                        long timestamp = (lastTimestamp.Value & ~31L) | (messageHeader & 31);
                        if (timestamp < lastTimestamp.Value) timestamp += 32;
                        message.Fields[253] = timestamp;
                    }
                }

                if (message.GetValue(253).HasValue) lastTimestamp = (long)message.GetValue(253).Value;

                switch (definition.GlobalType)
                {
                    case 20: result.Records.Add(message); break;
                    case 18: result.Sessions.Add(message); break;
                    case 19: result.Laps.Add(message); break;
                }
            }

            return result;
        }

        private static double? ReadField(byte[] bytes, int offset, FitField field, bool bigEndian)
        {
            int baseType = field.BaseType & 0x1F;
            int size = baseType == 1 || baseType == 2 || baseType == 0 || baseType == 7 || baseType == 10 || baseType == 13 ? 1
                : baseType == 3 || baseType == 4 || baseType == 11 ? 2
                : baseType == 5 || baseType == 6 || baseType == 12 ? 4
                : baseType == 14 || baseType == 15 || baseType == 16 ? 8
                : field.Size;

            if (field.Size < size || baseType == 7) return null;
            byte[] value = new byte[size];
            Buffer.BlockCopy(bytes, offset, value, 0, size);
            if (bigEndian == BitConverter.IsLittleEndian) Array.Reverse(value);

            switch (field.BaseType)
            {
                case 0x00: case 0x02: case 0x0A: case 0x0D:
                    if ((field.BaseType == 0x00 || field.BaseType == 0x02) && value[0] == 0xFF) return null;
                    return value[0];
                case 0x01:
                    return unchecked((sbyte)value[0]) == sbyte.MaxValue ? (double?)null : unchecked((sbyte)value[0]);
                case 0x83:
                    short signed16 = BitConverter.ToInt16(value, 0);
                    return signed16 == short.MaxValue ? (double?)null : signed16;
                case 0x84: case 0x8B:
                    ushort unsigned16 = BitConverter.ToUInt16(value, 0);
                    return unsigned16 == ushort.MaxValue && field.BaseType == 0x84 ? (double?)null : unsigned16;
                case 0x85:
                    int signed32 = BitConverter.ToInt32(value, 0);
                    return signed32 == int.MaxValue ? (double?)null : signed32;
                case 0x86: case 0x8C:
                    uint unsigned32 = BitConverter.ToUInt32(value, 0);
                    return unsigned32 == uint.MaxValue && field.BaseType == 0x86 ? (double?)null : unsigned32;
                case 0x88:
                    float single = BitConverter.ToSingle(value, 0);
                    return float.IsNaN(single) || float.IsInfinity(single) ? (double?)null : single;
                case 0x89:
                    double number = BitConverter.ToDouble(value, 0);
                    return double.IsNaN(number) || double.IsInfinity(number) ? (double?)null : number;
                case 0x8E:
                    long signed64 = BitConverter.ToInt64(value, 0);
                    return signed64 == long.MaxValue ? (double?)null : signed64;
                case 0x8F: case 0x90:
                    ulong unsigned64 = BitConverter.ToUInt64(value, 0);
                    return unsigned64 == ulong.MaxValue && field.BaseType == 0x8F ? (double?)null : unsigned64;
                default:
                    return null;
            }
        }

        private static ushort ReadUInt16(byte[] bytes, int offset, bool bigEndian)
        {
            return bigEndian
                ? (ushort)((bytes[offset] << 8) | bytes[offset + 1])
                : (ushort)(bytes[offset] | (bytes[offset + 1] << 8));
        }

        private static uint ReadUInt32(byte[] bytes, int offset, bool bigEndian)
        {
            if (bigEndian)
            {
                return ((uint)bytes[offset] << 24) | ((uint)bytes[offset + 1] << 16)
                    | ((uint)bytes[offset + 2] << 8) | bytes[offset + 3];
            }

            return bytes[offset] | ((uint)bytes[offset + 1] << 8)
                | ((uint)bytes[offset + 2] << 16) | ((uint)bytes[offset + 3] << 24);
        }
    }

    public class FitMessage
    {
        public Dictionary<int, double?> Fields { get; } = new Dictionary<int, double?>();
        public double? GetValue(int fieldNumber)
        {
            double? value;
            return Fields.TryGetValue(fieldNumber, out value) ? value : null;
        }
    }

    internal class FitField
    {
        public FitField(byte number, byte size, byte baseType)
        {
            Number = number;
            Size = size;
            BaseType = baseType;
        }

        public byte Number { get; private set; }
        public byte Size { get; private set; }
        public byte BaseType { get; private set; }
    }

    internal class FitDefinition
    {
        public FitDefinition(ushort globalType, bool bigEndian, List<FitField> fields, int developerFieldBytes)
        {
            GlobalType = globalType;
            BigEndian = bigEndian;
            Fields = fields;
            DeveloperFieldBytes = developerFieldBytes;
        }

        public ushort GlobalType { get; private set; }
        public bool BigEndian { get; private set; }
        public List<FitField> Fields { get; private set; }
        public int DeveloperFieldBytes { get; private set; }
    }

    public class JsonReader : IWorkoutReader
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
            DateTime dateTime;
            var dateText = DateTime.TryParse(header.DateTime, out dateTime)
                ? dateTime.ToString("dd.MM.yyyy HH:mm")
                : header.DateTime;

            var result = new WorkoutData
            {
                Workout = new Workout
                {
                    ActivityType = GetActivityName(header.ActivityType),
                    DateTime = dateText,
                    Duration = header.Duration,
                    Distance = header.Distance
                }
            };

            if (data.DeviceLog.Samples != null)
            {
                foreach (var sample in data.DeviceLog.Samples)
                {
                    DateTime sampleTime;
                    if (sample.Altitude.HasValue && DateTime.TryParse(sample.TimeISO8601, out sampleTime))
                    {
                        result.AltitudePoints.Add(new AltitudePoint
                        {
                            Time = sampleTime.ToString("HH:mm:ss"),
                            Altitude = sample.Altitude.Value
                        });
                    }
                }
            }

            return result;
        }

        private static string GetActivityName(int activityType)
        {
            switch (activityType)
            {
                case 12: return "Ходьба";
                case 3:
                case 1: return "Бег";
                case 34: return "Бадминтон";
                default: return "Другое";
            }
        }
    }

    public class FitReader : IWorkoutReader
    {
        public WorkoutData Read(string fileName)
        {
            var fitData = FitData.Read(fileName);
            var session = fitData.Sessions.FirstOrDefault();
            if (session == null)
            {
                throw new InvalidDataException("В FIT-файле отсутствует информация о тренировке.");
            }

            var startTime = GetFitDateTime(session.GetValue(2)) ?? DateTime.MinValue;
            var sport = GetSportName(session.GetValue(5));
            var result = new WorkoutData
            {
                Workout = new Workout
                {
                    ActivityType = GetActivityName(sport),
                    DateTime = startTime == DateTime.MinValue ? "" : startTime.ToString("dd.MM.yyyy HH:mm"),
                    Duration = (session.GetValue(7) ?? 0) / 1000.0,
                    Distance = (session.GetValue(9) ?? 0) / 100.0
                }
            };

            foreach (var record in fitData.Records)
            {
                var rawAltitude = record.GetValue(78) ?? record.GetValue(2);
                var timestamp = GetFitDateTime(record.GetValue(253));
                if (rawAltitude.HasValue && timestamp.HasValue)
                {
                    result.AltitudePoints.Add(new AltitudePoint
                    {
                        Time = timestamp.Value.ToString("HH:mm:ss"),
                        Altitude = rawAltitude.Value / 5.0 - 500.0
                    });
                }
            }

            return result;
        }

        private static DateTime? GetFitDateTime(double? timestamp)
        {
            if (!timestamp.HasValue) return null;
            return new DateTime(1989, 12, 31, 0, 0, 0, DateTimeKind.Utc)
                .AddSeconds(timestamp.Value).ToLocalTime();
        }

        private static string GetSportName(double? sport)
        {
            if (!sport.HasValue) return "Другое";
            switch ((int)sport.Value)
            {
                case 1: return "Бег";
                case 11: return "Ходьба";
                default: return "Другое";
            }
        }

        private static string GetActivityName(string sport)
        {
            switch (sport.ToLowerInvariant())
            {
                case "running": return "Бег";
                case "walking": return "Ходьба";
                case "badminton": return "Бадминтон";
                default: return string.IsNullOrEmpty(sport) ? "Другое" : sport;
            }
        }
    }

    public class WorkoutReaderFactory
    {
        public IWorkoutReader Create(string fileName)
        {
            switch (Path.GetExtension(fileName).ToLowerInvariant())
            {
                case ".json": return new JsonReader();
                case ".fit": return new FitReader();
                default: throw new NotSupportedException("Формат файла не поддерживается.");
            }
        }
    }
}
