CREATE DATABASE Week4;
GO
USE Week4;
GO

CREATE TABLE Employees (
    EmployeeId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL,
    ReportingManager NVARCHAR(50),
    EmployeeType NVARCHAR(20) 
);

CREATE TABLE ContractEmployees (
    EmployeeId INT PRIMARY KEY,
    ContractDate DATE,
    DurationMonths INT,
    Charges DECIMAL(10,2),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);

CREATE TABLE PayrollEmployees (
    EmployeeId INT PRIMARY KEY,
    JoiningDate DATE,
    ExperienceYears INT,
    BasicSalary DECIMAL(10,2),
    DA DECIMAL(10,2),
    HRA DECIMAL(10,2),
    PF DECIMAL(10,2),
    NetSalary DECIMAL(10,2),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);
