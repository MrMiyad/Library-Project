using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment
{
    public class clsLogEvent
    {
        private static string AppName = "LibraryManagmentSystem";

        public static void Log(string Message, EventLogEntryType logType)
        {
            //if (!EventLog.SourceExists(AppName))
            //{
            //    EventLog.CreateEventSource(AppName, "Application");
            //}
            EventLog.WriteEntry(AppName, Message, logType);
        }

    }
}
