namespace attendancemonitoringsystem.Modules.Attendance
{
    public enum AttendanceStatus 
    {
        Absent,
        Present,
        Late,
        Excused
    }
    public class Session //class session to hold the details
    {
        public int Id { get; set; }
        public DateTime Time { get; set; }

        public string AttendanceCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
    }

    public class StudentModel //class to hold the student details
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string CourseName { get; set; }

        public string StudentNumber { get; set; } = string.Empty;
    }

    public class AttendanceRecord //class to hold the attendance records
    {
        public int Id { get; set; }
        public int StudentId { get; set; }

        public int SessionId { get; set; }

        public StudentModel? Student { get; set; }

        public Session? Session { get; set; }

        public AttendanceStatus Status { get; set; }
    }

    public class AttendanceChange //class to hold the attendance change records - tutor override, FR05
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
