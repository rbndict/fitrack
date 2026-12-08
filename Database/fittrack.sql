-- FitTrack database for XAMPP (phpMyAdmin: Import this file, or run in SQL tab)
CREATE DATABASE IF NOT EXISTS fittrack CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE fittrack;

CREATE TABLE IF NOT EXISTS plans (
  PlanId INT NOT NULL PRIMARY KEY,
  PlanName VARCHAR(120) NOT NULL,
  Price VARCHAR(32) NOT NULL,
  Period VARCHAR(32) NOT NULL,
  Features TEXT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS members (
  MemberId INT NOT NULL PRIMARY KEY,
  FullName VARCHAR(120) NOT NULL,
  PlanName VARCHAR(120) NOT NULL,
  StartDate VARCHAR(20) NOT NULL,
  ExpiryDate VARCHAR(20) NOT NULL,
  Status VARCHAR(20) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS payments (
  PaymentId INT NOT NULL PRIMARY KEY,
  MemberName VARCHAR(120) NOT NULL,
  PlanName VARCHAR(120) NOT NULL,
  Amount VARCHAR(32) NOT NULL,
  Method VARCHAR(40) NOT NULL,
  PayDate VARCHAR(20) NOT NULL,
  Status VARCHAR(20) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS sessions (
  SessionId INT NOT NULL PRIMARY KEY,
  MemberName VARCHAR(120) NOT NULL,
  Trainer VARCHAR(120) NOT NULL,
  SessionWhen VARCHAR(32) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS checkins (
  CheckInId INT NOT NULL PRIMARY KEY,
  MemberName VARCHAR(120) NOT NULL,
  CheckInTime VARCHAR(32) NOT NULL,
  AccessType VARCHAR(80) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS users (
  UserId INT NOT NULL PRIMARY KEY,
  Username VARCHAR(80) NOT NULL UNIQUE,
  Password VARCHAR(120) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS meals (
  MealId INT NOT NULL PRIMARY KEY,
  MemberName VARCHAR(120) NOT NULL,
  MealName VARCHAR(120) NOT NULL,
  Calories VARCHAR(20) NOT NULL,
  Protein VARCHAR(20) NOT NULL,
  Carbs VARCHAR(20) NOT NULL,
  Fat VARCHAR(20) NOT NULL
) ENGINE=InnoDB;

-- Optional starter rows (app can also seed on first run)
INSERT IGNORE INTO users (UserId, Username, Password) VALUES (1, 'admin', 'YWRtaW4=');
INSERT IGNORE INTO members (MemberId, FullName, PlanName, StartDate, ExpiryDate, Status) VALUES
(1, 'Ana Cruz', 'Basic Plan', '2026-10-08', '2027-01-08', 'Active'),
(2, 'Mark Santos', 'Premium Plan', '2026-12-06', '2027-02-08', 'Active'),
(3, 'Lea Gomez', 'Elite Plan', '2026-08-08', '2026-12-05', 'Expired'),
(4, 'Jomari Reyes', 'Basic Plan', '2026-11-01', '2026-12-31', 'Active'),
(5, 'Sofia Mendoza', 'Premium Plan', '2026-09-15', '2026-11-30', 'Expired');
INSERT IGNORE INTO plans (PlanId, PlanName, Price, Period, Features) VALUES
(1, 'Basic Plan', '499', 'month', 'Gym Access\nBasic Equipment\nLocker Access'),
(2, 'Premium Plan', '799', 'month', 'Gym Access\nAll Equipment\nPersonal Trainer\nNutrition Guide'),
(3, 'Elite Plan', '1399', 'month', 'Gym Access\nAll Equipment\nPersonal Trainer\nNutrition Guide + Classes');