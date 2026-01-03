USE [EmployeeDB]
GO

/****** Object:  StoredProcedure [dbo].[uspInsertUpdateDeleteDepartment]    Script Date: 1/28/2020 6:52:58 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

Create procedure [dbo].[uspInsertUpdateDeleteDepartment]
(
 @DepartmentID int,
 @type varchar(10),
 @departmentName  varchar(1000)
 )
 AS
 Begin
 If @type='Insert'
 Begin
 Insert into Departments values (@departmentName)
 end
 Else If @type='Update'
 Begin
 Update Departments  set DepartmentName=@departmentName where DepartmentID=@DepartmentID
 end
 Else If @type='Delete'
 Begin
 Delete from Departments  where DepartmentID=@DepartmentID
 end
 End




GO


