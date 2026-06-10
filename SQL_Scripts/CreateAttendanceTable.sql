CREATE TABLE Attendance (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentRoll INT NOT NULL,
    AttendanceDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL, -- e.g., 'Present', 'Absent', 'Late'
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_Attendance_Student FOREIGN KEY (StudentRoll) 
    REFERENCES Student(Roll) ON DELETE CASCADE
);
GO

-- Optional: Index on AttendanceDate and StudentRoll for faster lookups
CREATE INDEX IX_Attendance_StudentRoll ON Attendance(StudentRoll);
CREATE INDEX IX_Attendance_Date ON Attendance(AttendanceDate);
GO
