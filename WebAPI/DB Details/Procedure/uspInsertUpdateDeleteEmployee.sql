USE [EmployeeDB]
GO

/****** Object:  StoredProcedure [dbo].[uspInsertUpdateDeleteEmployee]    Script Date: 1/28/2020 6:53:12 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

Create procedure [dbo].[uspInsertUpdateDeleteEmployee]
(
 @EmployeeName  varchar(1000),
 @Department  varchar(1000),
 @MailID  varchar(1000),
 @DOJ date,
 @type varchar(10),
 @EmployeeID int
 )
 AS
 Begin

 if @type='Insert'
 Begin

 Insert into dbo.Employees ( EmployeeName,Department,MailID,DOJ)
 
 values (@EmployeeName,@Department,@MailID,@DOJ)

 End
 Else if @type='Update'
 Begin

 Update dbo.Employees set EmployeeName=@EmployeeName,Department=@Department,MailID=@MailID,DOJ=@DOJ where EmployeeID=@EmployeeID

 End

 Else if @type='Delete'
 Begin

 Delete from dbo.Employees  where EmployeeID=@EmployeeID

 End
 End



 
GO


