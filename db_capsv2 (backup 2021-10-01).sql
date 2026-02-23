-- phpMyAdmin SQL Dump
-- version 5.1.0
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Oct 01, 2021 at 10:02 AM
-- Server version: 10.4.18-MariaDB
-- PHP Version: 8.0.3

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `db_capsv2`
--

-- --------------------------------------------------------

--
-- Table structure for table `tbl_adminacc`
--

CREATE TABLE `tbl_adminacc` (
  `unqCode` int(11) NOT NULL,
  `username` varbinary(100) NOT NULL,
  `password` varchar(100) NOT NULL,
  `name` varchar(100) NOT NULL,
  `id` varchar(10) NOT NULL,
  `Active` tinyint(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `tbl_adminacc`
--

INSERT INTO `tbl_adminacc` (`unqCode`, `username`, `password`, `name`, `id`, `Active`) VALUES
(2, 0x6d617269612e73696e6461793031, 'fGoYCzaJagqMAnh+6vsOTA==', 'Maria Sinday', '398443', 0),
(3, 0x61646d696e, 'ISMvKXpXpadDiUoOSoAfww==', 'admin', '0002', 0);

-- --------------------------------------------------------

--
-- Table structure for table `tbl_classschedule`
--

CREATE TABLE `tbl_classschedule` (
  `unqCode` int(10) NOT NULL,
  `facultyidnum` varchar(100) NOT NULL,
  `subjectTitle` varchar(50) NOT NULL,
  `courseCode` varchar(50) NOT NULL,
  `computerLab` varchar(100) NOT NULL,
  `sem` varchar(20) NOT NULL,
  `term` varchar(20) NOT NULL,
  `daySched` varchar(50) NOT NULL,
  `timeIn` time NOT NULL,
  `timeOut` time NOT NULL,
  `dateFrom` date NOT NULL,
  `dateTo` date NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `tbl_classschedule`
--

INSERT INTO `tbl_classschedule` (`unqCode`, `facultyidnum`, `subjectTitle`, `courseCode`, `computerLab`, `sem`, `term`, `daySched`, `timeIn`, `timeOut`, `dateFrom`, `dateTo`) VALUES
(4, '0002', 'IT101', '8920', 'CL-1', '1st', '1st', 'mon wed fri ', '10:00:00', '12:00:00', '2021-06-09', '2021-07-08');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_department`
--

CREATE TABLE `tbl_department` (
  `unqCode` int(10) NOT NULL,
  `name` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `tbl_department`
--

INSERT INTO `tbl_department` (`unqCode`, `name`) VALUES
(1, 'CCE');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_facultyacc`
--

CREATE TABLE `tbl_facultyacc` (
  `unqCode` int(10) NOT NULL,
  `name` varchar(100) NOT NULL,
  `idNumber` varchar(10) NOT NULL,
  `position` varchar(100) NOT NULL,
  `department` varchar(100) NOT NULL,
  `rfidCode` varchar(50) NOT NULL,
  `Active` tinyint(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `tbl_facultyacc`
--

INSERT INTO `tbl_facultyacc` (`unqCode`, `name`, `idNumber`, `position`, `department`, `rfidCode`, `Active`) VALUES
(3, 'Jimmy Jackson', '0002', 'Professor', 'CCE', '59 8F 04 BE', 0),
(4, 'Maria Sinday', '0001', 'Admin', 'CCE', '67 82 70 60', 0);

-- --------------------------------------------------------

--
-- Table structure for table `tbl_lab`
--

CREATE TABLE `tbl_lab` (
  `number` int(5) NOT NULL,
  `name` varchar(50) NOT NULL,
  `ScreenActive` varchar(5) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `tbl_lab`
--

INSERT INTO `tbl_lab` (`number`, `name`, `ScreenActive`) VALUES
(1, 'CL-1', 'true');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_meetingschedule`
--

CREATE TABLE `tbl_meetingschedule` (
  `unqCode` int(100) NOT NULL,
  `name` varchar(100) NOT NULL,
  `dateFrom` date NOT NULL,
  `dateTo` date NOT NULL,
  `timeIn` time NOT NULL,
  `timeOut` time NOT NULL,
  `courseCode` varchar(100) NOT NULL,
  `colDept` varchar(100) NOT NULL,
  `computerLab` varchar(100) NOT NULL,
  `purpose` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `tbl_meetingschedule`
--

INSERT INTO `tbl_meetingschedule` (`unqCode`, `name`, `dateFrom`, `dateTo`, `timeIn`, `timeOut`, `courseCode`, `colDept`, `computerLab`, `purpose`) VALUES
(1, 'Maria Sinday', '2021-06-17', '2021-06-18', '10:30:00', '12:30:00', 'IT201', 'CCE', 'CL-1', 'Meeting');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_override`
--

CREATE TABLE `tbl_override` (
  `Code` varbinary(4) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `tbl_override`
--

INSERT INTO `tbl_override` (`Code`) VALUES
(0x444d564d);

-- --------------------------------------------------------

--
-- Table structure for table `tbl_studentschedule`
--

CREATE TABLE `tbl_studentschedule` (
  `unqCode` int(50) NOT NULL,
  `id` varchar(50) NOT NULL,
  `name` varchar(100) NOT NULL,
  `facultyId` varchar(50) NOT NULL,
  `courseCode` varchar(50) NOT NULL,
  `laboratory` varchar(100) NOT NULL,
  `timeIn` time NOT NULL,
  `timeOut` time NOT NULL,
  `dateFrom` date NOT NULL,
  `dateTo` date NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `tbl_studentschedule`
--

INSERT INTO `tbl_studentschedule` (`unqCode`, `id`, `name`, `facultyId`, `courseCode`, `laboratory`, `timeIn`, `timeOut`, `dateFrom`, `dateTo`) VALUES
(1, '398443', 'Ortiz, James Michael Juriza', '0002', '8920', 'CL-1', '10:00:00', '12:00:00', '2021-06-09', '2021-07-08'),
(2, '45678', 'Fernandez, Mark B', '0002', '8920', 'CL-1', '10:00:00', '12:00:00', '2021-06-09', '2021-07-08'),
(3, '09872', 'Allegre, Allan Patrick B', '0002', '8920', 'CL-1', '10:00:00', '12:00:00', '2021-06-09', '2021-07-08');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_totalhours`
--

CREATE TABLE `tbl_totalhours` (
  `unqCode` int(100) NOT NULL,
  `courseCode` varchar(10) NOT NULL,
  `date` date NOT NULL,
  `totalHours` double NOT NULL,
  `type` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `tbl_totalhours`
--

INSERT INTO `tbl_totalhours` (`unqCode`, `courseCode`, `date`, `totalHours`, `type`) VALUES
(2, '8920', '2021-06-09', 2, 'class'),
(4, '8920', '2021-06-09', 2, 'class'),
(5, '8920', '2021-06-11', 2, 'class'),
(6, '8920', '2021-06-11', 2, 'class'),
(7, '8920', '2021-06-11', 2, 'class'),
(8, '8920', '2021-06-11', 2, 'class');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_unitregister`
--

CREATE TABLE `tbl_unitregister` (
  `macAddress` varchar(100) NOT NULL,
  `labNumber` varchar(50) NOT NULL,
  `pcName` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `tbl_unitregister`
--

INSERT INTO `tbl_unitregister` (`macAddress`, `labNumber`, `pcName`) VALUES
('00:50:56:C0:00:01', 'CL-1', 'Faculty PC');

-- --------------------------------------------------------

--
-- Table structure for table `tbl_workstationlog`
--

CREATE TABLE `tbl_workstationlog` (
  `unqCode` int(100) NOT NULL,
  `stationName` varchar(100) NOT NULL,
  `computerLabName` varchar(50) NOT NULL,
  `dateLog` date NOT NULL,
  `timeLog` time NOT NULL,
  `courseCode` varchar(100) NOT NULL,
  `idnumber` varchar(100) NOT NULL,
  `name` varchar(100) NOT NULL,
  `action` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Dumping data for table `tbl_workstationlog`
--

INSERT INTO `tbl_workstationlog` (`unqCode`, `stationName`, `computerLabName`, `dateLog`, `timeLog`, `courseCode`, `idnumber`, `name`, `action`) VALUES
(6, 'Faculty PC', 'CL-1', '2021-06-17', '10:30:00', '1', '00001', 'Maria Sinday', 'Login'),
(7, '1', 'CL-1', '2021-06-18', '10:37:34', '1', '', 'James Michael Ortiz', 'login'),
(8, '1', 'CL-1', '2021-06-18', '10:38:18', '1', '', 'James Michael Ortiz', 'logout'),
(11, 'Faculty PC', 'CL-1', '2021-06-09', '10:00:00', '8920', '0002', 'Jimmy Jackson', 'login'),
(12, 'Faculty PC', 'CL-1', '2021-06-09', '12:00:00', '8920', '0002', 'Jimmy Jackson', 'logout'),
(15, '1', 'CL-1', '2021-06-09', '10:46:10', '8920', '398443', 'Ortiz, James Michael Juriza', 'login'),
(16, '1', 'CL-1', '2021-06-09', '10:46:18', '8920', '398443', 'Ortiz, James Michael Juriza', 'logout'),
(24, 'Faculty PC', 'CL-1', '2021-06-11', '10:00:00', '8920', '0002', 'Jimmy Jackson', 'login'),
(26, 'Faculty PC', 'CL-1', '2021-06-11', '11:57:49', '8920', '398443', 'Ortiz, James Michael Juriza', 'login');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `tbl_adminacc`
--
ALTER TABLE `tbl_adminacc`
  ADD PRIMARY KEY (`unqCode`),
  ADD UNIQUE KEY `username` (`username`),
  ADD UNIQUE KEY `id` (`id`);

--
-- Indexes for table `tbl_classschedule`
--
ALTER TABLE `tbl_classschedule`
  ADD PRIMARY KEY (`unqCode`),
  ADD UNIQUE KEY `courseCode` (`courseCode`),
  ADD KEY `facultyidnum` (`facultyidnum`),
  ADD KEY `computerLab` (`computerLab`);

--
-- Indexes for table `tbl_department`
--
ALTER TABLE `tbl_department`
  ADD PRIMARY KEY (`unqCode`),
  ADD UNIQUE KEY `name` (`name`);

--
-- Indexes for table `tbl_facultyacc`
--
ALTER TABLE `tbl_facultyacc`
  ADD PRIMARY KEY (`unqCode`),
  ADD UNIQUE KEY `idNumber` (`idNumber`),
  ADD UNIQUE KEY `rfidCode` (`rfidCode`),
  ADD KEY `department` (`department`);

--
-- Indexes for table `tbl_lab`
--
ALTER TABLE `tbl_lab`
  ADD PRIMARY KEY (`number`),
  ADD UNIQUE KEY `name` (`name`);

--
-- Indexes for table `tbl_meetingschedule`
--
ALTER TABLE `tbl_meetingschedule`
  ADD PRIMARY KEY (`unqCode`),
  ADD KEY `laboratory` (`computerLab`);

--
-- Indexes for table `tbl_override`
--
ALTER TABLE `tbl_override`
  ADD UNIQUE KEY `Code` (`Code`);

--
-- Indexes for table `tbl_studentschedule`
--
ALTER TABLE `tbl_studentschedule`
  ADD PRIMARY KEY (`unqCode`),
  ADD KEY `laboratory` (`laboratory`);

--
-- Indexes for table `tbl_totalhours`
--
ALTER TABLE `tbl_totalhours`
  ADD PRIMARY KEY (`unqCode`),
  ADD KEY `courseCode` (`courseCode`);

--
-- Indexes for table `tbl_unitregister`
--
ALTER TABLE `tbl_unitregister`
  ADD PRIMARY KEY (`macAddress`),
  ADD KEY `labNumber` (`labNumber`);

--
-- Indexes for table `tbl_workstationlog`
--
ALTER TABLE `tbl_workstationlog`
  ADD PRIMARY KEY (`unqCode`),
  ADD KEY `computerLabName` (`computerLabName`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `tbl_adminacc`
--
ALTER TABLE `tbl_adminacc`
  MODIFY `unqCode` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `tbl_classschedule`
--
ALTER TABLE `tbl_classschedule`
  MODIFY `unqCode` int(10) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `tbl_department`
--
ALTER TABLE `tbl_department`
  MODIFY `unqCode` int(10) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `tbl_facultyacc`
--
ALTER TABLE `tbl_facultyacc`
  MODIFY `unqCode` int(10) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `tbl_meetingschedule`
--
ALTER TABLE `tbl_meetingschedule`
  MODIFY `unqCode` int(100) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `tbl_studentschedule`
--
ALTER TABLE `tbl_studentschedule`
  MODIFY `unqCode` int(50) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `tbl_totalhours`
--
ALTER TABLE `tbl_totalhours`
  MODIFY `unqCode` int(100) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `tbl_workstationlog`
--
ALTER TABLE `tbl_workstationlog`
  MODIFY `unqCode` int(100) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=27;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `tbl_classschedule`
--
ALTER TABLE `tbl_classschedule`
  ADD CONSTRAINT `tbl_classschedule_ibfk_1` FOREIGN KEY (`facultyidnum`) REFERENCES `tbl_facultyacc` (`idNumber`),
  ADD CONSTRAINT `tbl_classschedule_ibfk_2` FOREIGN KEY (`computerLab`) REFERENCES `tbl_lab` (`name`);

--
-- Constraints for table `tbl_facultyacc`
--
ALTER TABLE `tbl_facultyacc`
  ADD CONSTRAINT `tbl_facultyacc_ibfk_1` FOREIGN KEY (`department`) REFERENCES `tbl_department` (`name`);

--
-- Constraints for table `tbl_meetingschedule`
--
ALTER TABLE `tbl_meetingschedule`
  ADD CONSTRAINT `tbl_meetingschedule_ibfk_1` FOREIGN KEY (`computerLab`) REFERENCES `tbl_lab` (`name`);

--
-- Constraints for table `tbl_studentschedule`
--
ALTER TABLE `tbl_studentschedule`
  ADD CONSTRAINT `tbl_studentschedule_ibfk_1` FOREIGN KEY (`laboratory`) REFERENCES `tbl_lab` (`name`);

--
-- Constraints for table `tbl_unitregister`
--
ALTER TABLE `tbl_unitregister`
  ADD CONSTRAINT `tbl_unitregister_ibfk_1` FOREIGN KEY (`labNumber`) REFERENCES `tbl_lab` (`name`);

--
-- Constraints for table `tbl_workstationlog`
--
ALTER TABLE `tbl_workstationlog`
  ADD CONSTRAINT `tbl_workstationlog_ibfk_1` FOREIGN KEY (`computerLabName`) REFERENCES `tbl_lab` (`name`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
