CREATE TABLE Roles (
    Id INT PRIMARY KEY IDENTITY,
    Name VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Phone VARCHAR(20),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);

CREATE TABLE UserRoles (
    UserId INT,
    RoleId INT,
    PRIMARY KEY (UserId, RoleId),
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (RoleId) REFERENCES Roles(Id)
);

CREATE TABLE Barbers (
    Id INT PRIMARY KEY IDENTITY,
    UserId INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

CREATE TABLE Clients (
    Id INT PRIMARY KEY IDENTITY,
    UserId INT NULL, -- opcional si quieres cuentas
    Name VARCHAR(100) NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    Email VARCHAR(100),
    NoShowCount INT NOT NULL DEFAULT 0,
    IsBlocked BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

CREATE TABLE Services (
    Id INT PRIMARY KEY IDENTITY,
    Name VARCHAR(100) NOT NULL
);

CREATE TABLE BarberServices (
    Id INT PRIMARY KEY IDENTITY,
    BarberId INT NOT NULL,
    ServiceId INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    DurationMinutes INT NOT NULL, -- 30, 45, etc.
    FOREIGN KEY (BarberId) REFERENCES Barbers(Id),
    FOREIGN KEY (ServiceId) REFERENCES Services(Id),
    UNIQUE (BarberId, ServiceId)
);

CREATE TABLE Schedules (
    Id INT PRIMARY KEY IDENTITY,
    BarberId INT NOT NULL,
    Date DATE NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    FOREIGN KEY (BarberId) REFERENCES Barbers(Id),
    UNIQUE (BarberId, Date)
);

CREATE TABLE TimeBlocks (
    Id INT PRIMARY KEY IDENTITY,
    BarberId INT NOT NULL,
    Date DATE NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    Reason VARCHAR(255),
    FOREIGN KEY (BarberId) REFERENCES Barbers(Id)
);

CREATE TABLE Appointments (
    Id INT PRIMARY KEY IDENTITY,
    BarberId INT NOT NULL,
    ClientId INT NOT NULL,
    ServiceId INT NOT NULL,
    StartDateTime DATETIME2 NOT NULL,
    EndDateTime DATETIME2 NOT NULL,
    Status VARCHAR(20) NOT NULL, -- Scheduled, Completed, Cancelled, NoShow
    RescheduleCount INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    FOREIGN KEY (BarberId) REFERENCES Barbers(Id),
    FOREIGN KEY (ClientId) REFERENCES Clients(Id),
    FOREIGN KEY (ServiceId) REFERENCES Services(Id)
);

CREATE TABLE Slots (
    Id INT PRIMARY KEY IDENTITY,
    BarberId INT NOT NULL,
    Date DATE NOT NULL,
    StartTime TIME NOT NULL,
    IsBlocked BIT NOT NULL DEFAULT 0,
    IsOccupied BIT NOT NULL DEFAULT 0,
    FOREIGN KEY (BarberId) REFERENCES Barbers(Id),
    UNIQUE (BarberId, Date, StartTime)
);

CREATE TABLE AppointmentSlots (
    AppointmentId INT,
    SlotId INT,
    PRIMARY KEY (AppointmentId, SlotId),
    FOREIGN KEY (AppointmentId) REFERENCES Appointments(Id),
    FOREIGN KEY (SlotId) REFERENCES Slots(Id)
);

CREATE TABLE WalkInQueue (
    Id INT PRIMARY KEY IDENTITY,
    BarberId INT NOT NULL,
    ClientName VARCHAR(100) NOT NULL,
    ClientPhone VARCHAR(20),
    ArrivalTime DATETIME2 NOT NULL DEFAULT GETDATE(),
    Status VARCHAR(20) NOT NULL DEFAULT 'Waiting',
    FOREIGN KEY (BarberId) REFERENCES Barbers(Id)
);

CREATE TABLE Invoices (
    Id INT PRIMARY KEY IDENTITY,
    AppointmentId INT NULL,
    BarberId INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (AppointmentId) REFERENCES Appointments(Id),
    FOREIGN KEY (BarberId) REFERENCES Barbers(Id)
);

CREATE INDEX IX_Slots_Barber_Date ON Slots(BarberId, Date);
CREATE INDEX IX_Appointments_Barber_Date ON Appointments(BarberId, StartDateTime);
CREATE INDEX IX_Clients_NoShow ON Clients(NoShowCount, IsBlocked);

ALTER TABLE Users ADD IsActive BIT NOT NULL DEFAULT 1;
ALTER TABLE Barbers ADD IsActive BIT NOT NULL DEFAULT 1;
ALTER TABLE Clients ADD IsActive BIT NOT NULL DEFAULT 1;
ALTER TABLE Services ADD IsActive BIT NOT NULL DEFAULT 1;
ALTER TABLE BarberServices ADD IsActive BIT NOT NULL DEFAULT 1;
ALTER TABLE Schedules ADD IsActive BIT NOT NULL DEFAULT 1;
ALTER TABLE TimeBlocks ADD IsActive BIT NOT NULL DEFAULT 1;