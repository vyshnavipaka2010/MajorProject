-- Create Database
CREATE DATABASE XRayDiagnosticDB;
GO

USE XRayDiagnosticDB;
GO

-- Users Table (Patients)
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Age INT NOT NULL,
    ContactNumber NVARCHAR(15),
    Role NVARCHAR(20) DEFAULT 'Patient',
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- XRays Table
CREATE TABLE XRays (
    XRayID INT PRIMARY KEY IDENTITY(1,1),
    PatientID INT FOREIGN KEY REFERENCES Users(UserID),
    ImagePath NVARCHAR(255) NOT NULL,
    UploadDate DATETIME DEFAULT GETDATE(),
    TechnicianNotes NVARCHAR(MAX),
    Status NVARCHAR(20) DEFAULT 'Pending',
    BodyPart NVARCHAR(50)
);

-- Observations Table
CREATE TABLE Observations (
    ObservationID INT PRIMARY KEY IDENTITY(1,1),
    XRayID INT FOREIGN KEY REFERENCES XRays(XRayID),
    Tag NVARCHAR(50) NOT NULL,
    XCoordinate INT,
    YCoordinate INT
);

-- Diagnosis Rules Table
CREATE TABLE DiagnosisRules (
    RuleID INT PRIMARY KEY IDENTITY(1,1),
    ConditionName NVARCHAR(100) NOT NULL,
    RequiredTags NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX)
);

-- Reports Table
CREATE TABLE Reports (
    ReportID INT PRIMARY KEY IDENTITY(1,1),
    XRayID INT FOREIGN KEY REFERENCES XRays(XRayID),
    DiagnosisResult NVARCHAR(MAX),
    DoctorComments NVARCHAR(MAX),
    Confidence INT,
    Severity NVARCHAR(20),
    Recommendations NVARCHAR(MAX),
    GeneratedDate DATETIME DEFAULT GETDATE()
);

-- Seed Data
INSERT INTO Users (Username, Email, PasswordHash, FullName, Age, ContactNumber, Role) VALUES 
('admin', 'admin@gmail.com', 'admin123', 'System Administrator', 35, '1234567890', 'Admin');

INSERT INTO DiagnosisRules (ConditionName, RequiredTags, Description) VALUES
('Potential Pneumonia', 'Cloudy,Fluid', 'Findings suggest fluid or opacity in lungs often associated with pneumonia.'),
('Bone Fracture', 'Displacement', 'Visible break or displacement in the bone structure.'),
('Normal Chest', 'Clear', 'No significant abnormalities detected in the chest cavity.');
