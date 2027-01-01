using Microsoft.EntityFrameworkCore;
using attendancemonitoringsystem.Data;

namespace attendancemonitoringsystem.Modules.Attendance
{
    public static class AttendanceSeedData
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var data = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            //add student for proof of concept, 
            const string email = "student001@ABC.com";
            if (!await data.Students.AnyAsync(s => s.StudentId == email))
            {
                var student = new StudentModel
                {
                    StudentId = email, //matching the seeded user in Identity module
                    StudentName = "John Doe",
                    CourseName = "Computer Science",
                    StudentNumber = "123456"
                };
                data.Students.Add(student);
            }
               
            // seeding new session 
                var today = DateTime.Today;
                if(!await data.Sessions.AnyAsync(s => s.Time.Date == today && s.AttendanceCode == "ABC123"))
                {
                    var session = new Session
                    {
                        Time = today,
                        AttendanceCode = "ABC123",
                        ModuleName = "Computer Science"
                    };
                    data.Sessions.Add(session);
                   
                }
            await data.SaveChangesAsync(); //save all
        }



        }
    }

