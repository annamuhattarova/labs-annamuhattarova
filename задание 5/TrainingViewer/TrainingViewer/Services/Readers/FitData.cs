using System.Collections.Generic;
using Dynastream.Fit;

namespace TrainingViewer.Services.Readers
{
    internal sealed class FitData
    {
        public List<SessionMesg> Sessions { get; } = new List<SessionMesg>();
        public List<RecordMesg> Records { get; } = new List<RecordMesg>();

        public void OnSessionMesg(object sender, MesgEventArgs e)
        {
            Sessions.Add((SessionMesg)e.mesg);
        }

        public void OnRecordMesg(object sender, MesgEventArgs e)
        {
            Records.Add((RecordMesg)e.mesg);
        }
    }
}
