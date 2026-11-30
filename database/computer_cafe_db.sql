-- ============================================================
-- ComputerCafeSystem - XAMPP MySQL Database Script
-- Import this file via phpMyAdmin (http://localhost/phpmyadmin)
-- ============================================================

CREATE DATABASE IF NOT EXISTS computer_cafe_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE computer_cafe_db;

-- 1. Login Accounts Table
CREATE TABLE IF NOT EXISTS users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(50) NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'Staff'
);

-- 2. Computer Stations Table (CRUD + Customer Time, Open Time & Billing)
DROP TABLE IF EXISTS computers;
CREATE TABLE computers (
    pc_id INT AUTO_INCREMENT PRIMARY KEY,
    pc_name VARCHAR(50) NOT NULL UNIQUE,
    pc_type VARCHAR(20) NOT NULL,                      -- 'Regular' (20/hr) or 'VIP' (35/hr)
    hourly_rate DECIMAL(10, 2) NOT NULL,               -- Base price per hour
    hours VARCHAR(10) NOT NULL DEFAULT '0:00',         -- Customer time in H:MM format (e.g. '1:30')
    is_open_time TINYINT(1) NOT NULL DEFAULT 0,        -- 1 = Open Time active, 0 = Fixed Time
    start_time DATETIME NULL DEFAULT NULL,             -- Timestamp when Open Time started
    total_amount DECIMAL(10, 2) NOT NULL DEFAULT 0.00, -- (total minutes / 60) * hourly_rate
    status VARCHAR(20) NOT NULL DEFAULT 'Available',   -- 'Available', 'In Use', 'Maintenance'
    customer_name VARCHAR(100) NOT NULL DEFAULT 'None',
    has_headset TINYINT(1) NOT NULL DEFAULT 1          -- 1 = Yes, 0 = No
);

-- Seed Starter Users (ignore duplicates if re-imported)
INSERT IGNORE INTO users (username, password, role) VALUES
('admin', 'admin123', 'Admin'),
('staff', 'staff123', 'Staff');

-- Seed Starter Computer Stations
INSERT INTO computers (pc_name, pc_type, hourly_rate, hours, is_open_time, start_time, total_amount, status, customer_name, has_headset) VALUES
('PC-01', 'Regular', 20.00, '0:00', 0, NULL, 0.00, 'Available', 'None', 1),
('PC-02', 'Regular', 20.00, '1:30', 0, NULL, 30.00, 'In Use', 'Juan Dela Cruz', 0),
('PC-03', 'VIP', 35.00, '2:00', 0, NULL, 70.00, 'In Use', 'Maria Santos', 1),
('PC-04', 'VIP', 35.00, '0:00', 0, NULL, 0.00, 'Maintenance', 'None', 1);
