IF NOT EXISTS(SELECT * FROM sys.databases WHERE Name = 'MyRandomDB') 
BEGIN
	CREATE DATABASE MyRandomDB;
END

GO
    USE [MyRandomDB];
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='MyTableTest' and xtype='U')
BEGIN
	CREATE TABLE MyTableTest (
		Id INT PRIMARY KEY IDENTITY (1, 1),
		Name VARCHAR(100)
	)
END