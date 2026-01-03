USE [TestEmployeeDB]
GO

/****** Object:  Table [dbo].[Employees]    Script Date: 1/28/2020 6:51:23 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[Employees](
	[EmployeeID] [bigint] IDENTITY(1,1) NOT NULL,
	[EmployeeName] [varchar](1000) NULL,
	[Department] [varchar](1000) NULL,
	[MailID] [varchar](1000) NULL,
	[DOJ] [date] NULL
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO


