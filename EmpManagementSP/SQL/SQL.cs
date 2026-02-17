
//------------------------------------------1️⃣ Create Database
//CREATE DATABASE EmployeeManagementDB;

//GO
//USE EmployeeManagementDB;

//------------------------------------------2️⃣ Create Employee Table
//CREATE TABLE Employees (
//    EmployeeId INT PRIMARY KEY IDENTITY(1,1),
//    Name NVARCHAR(100) NOT NULL,
//    JobRole NVARCHAR(100) NOT NULL,
//    CreatedDate DATETIME DEFAULT GETDATE()
//);

//-----------------------------------------3️⃣ Create Stored Procedure (Single Flag-Based CRUD)
//CREATE PROCEDURE sp_Employee_CRUD
//    @Flag INT,
//    @Id INT = NULL,
//    @Name NVARCHAR(100) = NULL,
//    @JobRole NVARCHAR(100) = NULL
//AS
//BEGIN
//    IF @Flag = 1
//        INSERT INTO Employees(Name, JobRole) VALUES(@Name, @JobRole)
//    ELSE IF @Flag = 2
//        UPDATE Employees SET Name = @Name, JobRole = @JobRole WHERE EmployeeId = @Id
//    ELSE IF @Flag = 3
//        DELETE FROM Employees WHERE EmployeeId = @Id
//    ELSE IF @Flag = 4
//        SELECT * FROM Employees WHERE EmployeeId = @Id
//    ELSE IF @Flag = 5
//        SELECT * FROM Employees
//END
