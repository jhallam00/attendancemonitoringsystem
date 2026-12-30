namespace attendancemonitoringsystem.Models
{
    public enum AttendanceStatus
    {
        Absent,
        Present,
        Late,
        Excused
    }
    public class Session
    {
        public int Id { get; set; }
        public DateTime Time { get; set; }

        public string AttendanceCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
    }

    public class StudentModel
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string CourseName { get; set; }

        public string StudentNumber { get; set; } = string.Empty;
    }

    public class AttendanceRecord
    {
        public int Id { get; set; }
        public int StudentId { get; set; }

        public int SessionId { get; set; }

        public StudentModel? Student { get; set; }

        public Session? Session { get; set; }

        public AttendanceStatus Status { get; set; }
    }

    public class AttendanceChange
        {
        public int Id { get; set; }
        public int AttendanceRecordId { get; set; }

        public AttendanceRecord? AttendanceRecord { get; set; }
        public AttendanceStatus NewStatus { get; set; }
        public AttendanceStatus OldStatus { get; set; }


        public string ReasonForChange { get; set; } = string.Empty; 
        public DateTime TimeChanged { get; set; }

        public string ChangedBy { get; set; } = string.Empty;   

    }

}
