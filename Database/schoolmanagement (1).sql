-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Apr 05, 2025 at 05:00 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `schoolmanagement`
--

-- --------------------------------------------------------

--
-- Table structure for table `classrecord`
--

CREATE TABLE `classrecord` (
  `Name` varchar(50) NOT NULL,
  `No_Of_Students` varchar(50) DEFAULT NULL,
  `No_Of_Chairs` varchar(50) DEFAULT NULL,
  `No_Of_Tables` varchar(150) DEFAULT NULL,
  `Room_Number` varchar(150) DEFAULT NULL,
  `Stream` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `departmentrecord`
--

CREATE TABLE `departmentrecord` (
  `DepartmentName` varchar(50) NOT NULL,
  `DepHead` varchar(50) NOT NULL,
  `Facilities` varchar(50) NOT NULL,
  `Curriculum` varchar(400) NOT NULL,
  `Technology` varchar(400) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `employeerecord`
--

CREATE TABLE `employeerecord` (
  `EmployeeID` int(20) NOT NULL,
  `Name` varchar(20) NOT NULL,
  `BOD` date NOT NULL,
  `Gender` varchar(10) NOT NULL,
  `contact` varchar(20) NOT NULL,
  `Address` varchar(20) NOT NULL,
  `BOP` varchar(50) NOT NULL,
  `BBranch` varchar(50) NOT NULL,
  `AccountNumber` varchar(50) NOT NULL,
  `SSNIT` varchar(50) NOT NULL,
  `HPQ` varchar(50) NOT NULL,
  `MEQ` varchar(50) NOT NULL,
  `HAQ` varchar(50) NOT NULL,
  `WPS` varchar(50) NOT NULL,
  `Rank` varchar(50) NOT NULL,
  `marital` varchar(59) NOT NULL,
  `BOA` date NOT NULL,
  `GhanaCard` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `facultyrecords`
--

CREATE TABLE `facultyrecords` (
  `FacultyName` varchar(50) NOT NULL,
  `FacultyDean` varchar(50) NOT NULL,
  `FacultyID` varchar(50) NOT NULL,
  `Contact` varchar(50) NOT NULL,
  `NumDepartment` varchar(200) NOT NULL,
  `FacultyDescription` varchar(400) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `forget_password`
--

CREATE TABLE `forget_password` (
  `username` varchar(100) NOT NULL,
  `password` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `forget_password`
--

INSERT INTO `forget_password` (`username`, `password`) VALUES
('kellyAshley212@gmail.com', 'newpassword');

-- --------------------------------------------------------

--
-- Table structure for table `school_db`
--

CREATE TABLE `school_db` (
  `Id` int(50) NOT NULL,
  `Username` char(50) DEFAULT NULL,
  `Password` char(50) DEFAULT NULL,
  `Role` varchar(50) DEFAULT NULL,
  `date_register` date DEFAULT NULL,
  `Status` varchar(50) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `school_db`
--

INSERT INTO `school_db` (`Id`, `Username`, `Password`, `Role`, `date_register`, `Status`) VALUES
(0, 'Admin', 'password', 'Admin', '2025-03-24', 'Active'),
(6, 'kelly Ashley', '1234567890', 'Staff', '0000-00-00', 'Active');

-- --------------------------------------------------------

--
-- Table structure for table `student_logbase`
--

CREATE TABLE `student_logbase` (
  `StudentID` int(50) NOT NULL,
  `Student_Name` varchar(50) DEFAULT NULL,
  `DOB` date DEFAULT NULL,
  `Gender` varchar(50) DEFAULT NULL,
  `phone` varchar(50) DEFAULT NULL,
  `Email` varchar(50) DEFAULT NULL,
  `Grade` varchar(30) DEFAULT NULL,
  `Father_Name` varchar(50) DEFAULT NULL,
  `Father_Occupation` varchar(10) DEFAULT NULL,
  `Father_Email` varchar(50) DEFAULT NULL,
  `Father_Phone` varchar(40) DEFAULT NULL,
  `Mother_Name` varchar(20) DEFAULT NULL,
  `Mothe_Occupation` varchar(40) DEFAULT NULL,
  `Mother_Email` varchar(40) DEFAULT NULL,
  `Mother_Number` varchar(20) DEFAULT NULL,
  `Guardian` varchar(50) DEFAULT NULL,
  `Guardian_Number` varchar(40) DEFAULT NULL,
  `Guardian_Address` varchar(40) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `subtab`
--

CREATE TABLE `subtab` (
  `Subject_ID` int(50) NOT NULL,
  `SubjectName` varchar(50) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `teacherrecord`
--

CREATE TABLE `teacherrecord` (
  `StaffID` int(20) NOT NULL,
  `Name` varchar(30) DEFAULT NULL,
  `BOD` date DEFAULT NULL,
  `Gender` varchar(20) DEFAULT NULL,
  `contact` varchar(20) DEFAULT NULL,
  `Address` varchar(40) DEFAULT NULL,
  `BOP` varchar(50) DEFAULT NULL,
  `BBranch` varchar(50) DEFAULT NULL,
  `AccountNumber` varchar(50) DEFAULT NULL,
  `HPQ` varchar(50) DEFAULT NULL,
  `SSNIT` varchar(50) DEFAULT NULL,
  `HAQ` varchar(50) DEFAULT NULL,
  `TeachStatus` varchar(50) DEFAULT NULL,
  `TeacherFunction` varchar(50) DEFAULT NULL,
  `Basiclevel` varchar(50) DEFAULT NULL,
  `marital` varchar(50) DEFAULT NULL,
  `DOA` date DEFAULT NULL,
  `TeacherType` varchar(50) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `id` int(100) NOT NULL,
  `username` varchar(100) NOT NULL,
  `password` varchar(100) NOT NULL,
  `role` varchar(100) NOT NULL,
  `status` varchar(100) NOT NULL,
  `date_register` date NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `employeerecord`
--
ALTER TABLE `employeerecord`
  ADD PRIMARY KEY (`EmployeeID`),
  ADD UNIQUE KEY `SSNIT` (`SSNIT`),
  ADD UNIQUE KEY `GhanaCard` (`GhanaCard`),
  ADD UNIQUE KEY `GhanaCard_2` (`GhanaCard`),
  ADD UNIQUE KEY `GhanaCard_3` (`GhanaCard`),
  ADD UNIQUE KEY `SSNIT_2` (`SSNIT`);

--
-- Indexes for table `facultyrecords`
--
ALTER TABLE `facultyrecords`
  ADD UNIQUE KEY `FacultyID` (`FacultyID`);

--
-- Indexes for table `school_db`
--
ALTER TABLE `school_db`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `student_logbase`
--
ALTER TABLE `student_logbase`
  ADD PRIMARY KEY (`StudentID`);

--
-- Indexes for table `subtab`
--
ALTER TABLE `subtab`
  ADD PRIMARY KEY (`Subject_ID`);

--
-- Indexes for table `teacherrecord`
--
ALTER TABLE `teacherrecord`
  ADD PRIMARY KEY (`StaffID`),
  ADD UNIQUE KEY `SSNIT` (`SSNIT`),
  ADD UNIQUE KEY `AccountNumber` (`AccountNumber`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `employeerecord`
--
ALTER TABLE `employeerecord`
  MODIFY `EmployeeID` int(20) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `school_db`
--
ALTER TABLE `school_db`
  MODIFY `Id` int(50) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `student_logbase`
--
ALTER TABLE `student_logbase`
  MODIFY `StudentID` int(50) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=123516;

--
-- AUTO_INCREMENT for table `subtab`
--
ALTER TABLE `subtab`
  MODIFY `Subject_ID` int(50) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=1237;

--
-- AUTO_INCREMENT for table `teacherrecord`
--
ALTER TABLE `teacherrecord`
  MODIFY `StaffID` int(20) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `id` int(100) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
