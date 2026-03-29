CREATE DATABASE SmartHomeDB;
GO

USE SmartHomeDB;
GO

-- Create Users table
CREATE TABLE Users (
    user_id INT IDENTITY(1,1) PRIMARY KEY,
    username NVARCHAR(50) NOT NULL UNIQUE,
    password NVARCHAR(255) NOT NULL,
    email NVARCHAR(100) UNIQUE,
    role NVARCHAR(10) CHECK (role IN ('ADMIN', 'USER')) DEFAULT 'USER',
    created_at DATETIME DEFAULT GETDATE()
);

-- Create Devices table
CREATE TABLE Devices (
    device_id INT IDENTITY(1,1) PRIMARY KEY,
    device_name NVARCHAR(100) NOT NULL,
    user_id INT NOT NULL,
    status BIT DEFAULT 1,
    created_at DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Devices_Users FOREIGN KEY (user_id)
    REFERENCES Users(user_id)
    ON DELETE CASCADE
);

-- Create SensorData table
CREATE TABLE SensorData (
    data_id INT IDENTITY(1,1) PRIMARY KEY,
    device_id INT NOT NULL,
    temperature FLOAT,
    humidity FLOAT,
    light FLOAT,
    timestamp DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_SensorData_Devices FOREIGN KEY (device_id)
    REFERENCES Devices(device_id)
    ON DELETE CASCADE
);

-- Create Actuators table
CREATE TABLE Actuators (
    actuator_id INT IDENTITY(1,1) PRIMARY KEY,
    device_id INT NOT NULL,
    name NVARCHAR(100),
    status BIT DEFAULT 0,

    CONSTRAINT FK_Actuators_Devices FOREIGN KEY (device_id)
    REFERENCES Devices(device_id)
    ON DELETE CASCADE
);

-- Create Commands table
CREATE TABLE Commands (
    command_id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL,
    device_id INT NOT NULL,
    actuator_id INT NULL,
    action NVARCHAR(50),
    timestamp DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Commands_Users FOREIGN KEY (user_id)
    REFERENCES Users(user_id)
    ON DELETE NO ACTION,

   
    CONSTRAINT FK_Commands_Devices FOREIGN KEY (device_id)
    REFERENCES Devices(device_id)
    ON DELETE NO ACTION,

    CONSTRAINT FK_Commands_Actuators FOREIGN KEY (actuator_id)
    REFERENCES Actuators(actuator_id)
    ON DELETE SET NULL
);

-- Create Alerts table
CREATE TABLE Alerts (
    alert_id INT IDENTITY(1,1) PRIMARY KEY,
    device_id INT NOT NULL,
    condition NVARCHAR(100),
    value FLOAT,
    created_at DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Alerts_Devices FOREIGN KEY (device_id)
    REFERENCES Devices(device_id)
    ON DELETE CASCADE
);

-- Create Logs table
CREATE TABLE Logs (
    log_id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NULL,
    action NVARCHAR(255),
    timestamp DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Logs_Users FOREIGN KEY (user_id)
    REFERENCES Users(user_id)
    ON DELETE SET NULL
);

-- Create indexes for performance optimization
CREATE INDEX idx_sensor_device ON SensorData(device_id);
CREATE INDEX idx_sensor_time ON SensorData(timestamp);
CREATE INDEX idx_device_user ON Devices(user_id);
-- Add constraints for data integrity
ALTER TABLE SensorData
ADD CONSTRAINT chk_temp CHECK (temperature BETWEEN -50 AND 100);

ALTER TABLE SensorData
ADD CONSTRAINT chk_humi CHECK (humidity BETWEEN 0 AND 100);

-- Insert sample data
INSERT INTO Users (username, password, email, role)
VALUES (N'admin', N'123456', N'admin@gmail.com', N'ADMIN');

INSERT INTO Devices (device_name, user_id)
VALUES (N'ESP32 Living Room', 1);

INSERT INTO SensorData (device_id, temperature, humidity, light)
VALUES (1, 30.5, 65, 300);

INSERT INTO Actuators (device_id, name)
VALUES (1, N'Light'), (1, N'Fan');