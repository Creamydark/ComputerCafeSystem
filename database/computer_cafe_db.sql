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

-- 2. Computer Stations Table (CRUD Target)
CREATE TABLE IF NOT EXISTS computers (
    pc_id INT AUTO_INCREMENT PRIMARY KEY,
    pc_name VARCHAR(50) NOT NULL UNIQUE,
    pc_type VARCHAR(20) NOT NULL,                      -- 'Regular' or 'VIP'
    hourly_rate DECIMAL(10, 2) NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Available',   -- 'Available', 'In Use', 'Maintenance'
    customer_name VARCHAR(100) NOT NULL DEFAULT 'None',
    has_headset TINYINT(1) NOT NULL DEFAULT 1          -- 1 = Yes, 0 = No
);

-- Seed Starter Users (ignore duplicates if re-imported)
INSERT IGNORE INTO users (username, password, role) VALUES
('admin', 'admin123', 'Admin'),
('staff', 'staff123', 'Staff');

-- Seed Starter Computer Stations
INSERT IGNORE INTO computers (pc_name, pc_type, hourly_rate, status, customer_name, has_headset) VALUES
('PC-01', 'Regular', 20.00, 'Available', 'None', 1),
('PC-02', 'Regular', 20.00, 'In Use', 'Juan Dela Cruz', 0),
('PC-03', 'VIP', 35.00, 'Available', 'None', 1),
('PC-04', 'VIP', 35.00, 'Maintenance', 'None', 1);
