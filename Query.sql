CREATE DATABASE StudentDB;

USE StudentDB;

CREATE TABLE Students(
	StudentId INT PRIMARY KEY,
	StudentName VARCHAR(50) NOT NULL,
	Age INT,
	Course VARCHAR(25) NOT NULL
);

INSERT INTO Students VALUES (101,'Arun',20,'CSE'),(102,'Priya',21,'ECE');

SELECT * FROM Students;