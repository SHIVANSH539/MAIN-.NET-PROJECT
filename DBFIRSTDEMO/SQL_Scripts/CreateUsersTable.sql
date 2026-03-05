-- Create Users table
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(50) NOT NULL DEFAULT 'User'
);

-- Seed initial admin user
-- Password is 'shiv123' (In a real app, you should hash this!)
INSERT INTO Users (Email, Password, Role)
VALUES ('jainshivansh827@gmail.com', 'shiv123', 'Admin');

SELECT * FROM Users;
