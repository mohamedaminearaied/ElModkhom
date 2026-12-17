-- Run this script in MySQL Workbench on the recipient's own computer.
-- It creates an empty, separate demo database. EF Core migrations and DemoDataSeeder
-- create the tables and insert the sample catalogue when the app first starts.
CREATE DATABASE IF NOT EXISTS el_modkhom_demo
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
