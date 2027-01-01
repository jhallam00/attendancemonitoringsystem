using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using attendancemonitoringsystem.Modules.Attendance;

namespace attendancemonitoringsystem.Data
{ // ApplicationDbContext class to manage the database context for the attendance monitoring system
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Session> Sessions { get; set; }
        public DbSet<StudentModel> Students { get; set; }


        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }

        public DbSet<AttendanceChange> AttendanceChanges { get; set; }
    }
}
