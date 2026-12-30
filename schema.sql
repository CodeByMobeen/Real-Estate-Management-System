CREATE DATABASE [RealEstateDB]
GO
USE [RealEstateDB]
GO
/****** Object:  Table [dbo].[Agents]    Script Date: 12/30/2026 12:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Agents](
	[agentId] [int] IDENTITY(1,1) NOT NULL,
	[name] [varchar](80) NOT NULL,
	[cnic] [varchar](20) NULL,
	[phone] [varchar](20) NULL,
	[email] [varchar](100) NULL,
	[commissionRate] [decimal](5, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[agentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Bookings]    Script Date: 12/30/2026 12:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Bookings](
	[bookingId] [int] IDENTITY(1,1) NOT NULL,
	[propertyId] [int] NOT NULL,
	[clientId] [int] NOT NULL,
	[agentId] [int] NOT NULL,
	[bookingDate] [date] NOT NULL,
	[totalAmount] [decimal](15, 2) NOT NULL,
	[downPayment] [decimal](15, 2) NOT NULL,
	[numberOfInstallments] [int] NOT NULL,
	[status] [varchar](15) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[bookingId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Clients]    Script Date: 12/30/2026 12:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Clients](
	[clientId] [int] IDENTITY(1,1) NOT NULL,
	[name] [varchar](80) NOT NULL,
	[cnic] [varchar](20) NULL,
	[phone] [varchar](20) NULL,
	[email] [varchar](100) NULL,
	[clientType] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[clientId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Commissions]    Script Date: 12/30/2026 12:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Commissions](
	[commissionId] [int] IDENTITY(1,1) NOT NULL,
	[bookingId] [int] NOT NULL,
	[agentId] [int] NOT NULL,
	[amount] [decimal](15, 2) NOT NULL,
	[commissionDate] [date] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[commissionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Installments]    Script Date: 12/30/2026 12:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Installments](
	[installmentId] [int] IDENTITY(1,1) NOT NULL,
	[bookingId] [int] NOT NULL,
	[installmentNo] [int] NOT NULL,
	[dueDate] [date] NOT NULL,
	[amount] [decimal](15, 2) NOT NULL,
	[paidAmount] [decimal](15, 2) NOT NULL,
	[status] [varchar](15) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[installmentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Payments]    Script Date: 12/30/2026 12:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Payments](
	[paymentId] [int] IDENTITY(1,1) NOT NULL,
	[bookingId] [int] NOT NULL,
	[installmentId] [int] NULL,
	[amount] [decimal](15, 2) NOT NULL,
	[paymentDate] [date] NOT NULL,
	[method] [varchar](15) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[paymentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Projects]    Script Date: 12/30/2026 12:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Projects](
	[projectId] [int] IDENTITY(1,1) NOT NULL,
	[name] [varchar](80) NOT NULL,
	[city] [varchar](50) NULL,
	[description] [varchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[projectId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Properties]    Script Date: 12/30/2026 12:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Properties](
	[propertyId] [int] IDENTITY(1,1) NOT NULL,
	[projectId] [int] NOT NULL,
	[propertyType] [varchar](15) NOT NULL,
	[address] [varchar](150) NOT NULL,
	[city] [varchar](50) NULL,
	[areaSize] [decimal](10, 2) NULL,
	[price] [decimal](15, 2) NOT NULL,
	[status] [varchar](15) NOT NULL,
	[bedrooms] [int] NULL,
	[floors] [int] NULL,
	[plotNumber] [varchar](20) NULL,
	[plotCategory] [varchar](20) NULL,
	[unitType] [varchar](20) NULL,
	[floorNumber] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[propertyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SiteVisits]    Script Date: 12/30/2026 12:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SiteVisits](
	[visitId] [int] IDENTITY(1,1) NOT NULL,
	[propertyId] [int] NOT NULL,
	[clientId] [int] NOT NULL,
	[agentId] [int] NOT NULL,
	[visitDate] [datetime] NOT NULL,
	[status] [varchar](15) NOT NULL,
	[notes] [varchar](250) NULL,
PRIMARY KEY CLUSTERED 
(
	[visitId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 12/30/2026 12:44:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[userId] [int] IDENTITY(1,1) NOT NULL,
	[userName] [varchar](50) NOT NULL,
	[passwordHash] [varchar](64) NOT NULL,
	[role] [varchar](20) NOT NULL,
	[email] [varchar](100) NULL,
	[agentId] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[userId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Agents] ON 

INSERT [dbo].[Agents] ([agentId], [name], [cnic], [phone], [email], [commissionRate]) VALUES (1, N'Demo Agent', N'00000-0000000-0', N'0300-0000000', N'agent1@example.com', CAST(2.50 AS Decimal(5, 2)))
SET IDENTITY_INSERT [dbo].[Agents] OFF
GO
SET IDENTITY_INSERT [dbo].[Bookings] ON 

INSERT [dbo].[Bookings] ([bookingId], [propertyId], [clientId], [agentId], [bookingDate], [totalAmount], [downPayment], [numberOfInstallments], [status]) VALUES (1, 1, 1, 1, CAST(N'2026-12-27' AS Date), CAST(1000000.00 AS Decimal(15, 2)), CAST(0.00 AS Decimal(15, 2)), 4, N'Active')
SET IDENTITY_INSERT [dbo].[Bookings] OFF
GO
SET IDENTITY_INSERT [dbo].[Clients] ON 

INSERT [dbo].[Clients] ([clientId], [name], [cnic], [phone], [email], [clientType]) VALUES (1, N'Demo Buyer', N'00000-0000000-0', N'0300-0000000', N'phase2.test@example.com', N'Buyer')
INSERT [dbo].[Clients] ([clientId], [name], [cnic], [phone], [email], [clientType]) VALUES (2, N'Sample Client', N'00000-0000000-0', N'0300-0000000', N'buyer@example.com', N'Buyer')
SET IDENTITY_INSERT [dbo].[Clients] OFF
GO
SET IDENTITY_INSERT [dbo].[Commissions] ON 

INSERT [dbo].[Commissions] ([commissionId], [bookingId], [agentId], [amount], [commissionDate]) VALUES (1, 1, 1, CAST(25000.00 AS Decimal(15, 2)), CAST(N'2026-12-27' AS Date))
SET IDENTITY_INSERT [dbo].[Commissions] OFF
GO
SET IDENTITY_INSERT [dbo].[Installments] ON 

INSERT [dbo].[Installments] ([installmentId], [bookingId], [installmentNo], [dueDate], [amount], [paidAmount], [status]) VALUES (1, 1, 1, CAST(N'2027-01-27' AS Date), CAST(250000.00 AS Decimal(15, 2)), CAST(1000.00 AS Decimal(15, 2)), N'Pending')
INSERT [dbo].[Installments] ([installmentId], [bookingId], [installmentNo], [dueDate], [amount], [paidAmount], [status]) VALUES (2, 1, 2, CAST(N'2027-02-27' AS Date), CAST(250000.00 AS Decimal(15, 2)), CAST(0.00 AS Decimal(15, 2)), N'Pending')
INSERT [dbo].[Installments] ([installmentId], [bookingId], [installmentNo], [dueDate], [amount], [paidAmount], [status]) VALUES (3, 1, 3, CAST(N'2027-03-27' AS Date), CAST(250000.00 AS Decimal(15, 2)), CAST(0.00 AS Decimal(15, 2)), N'Pending')
INSERT [dbo].[Installments] ([installmentId], [bookingId], [installmentNo], [dueDate], [amount], [paidAmount], [status]) VALUES (4, 1, 4, CAST(N'2027-04-27' AS Date), CAST(250000.00 AS Decimal(15, 2)), CAST(0.00 AS Decimal(15, 2)), N'Pending')
SET IDENTITY_INSERT [dbo].[Installments] OFF
GO
SET IDENTITY_INSERT [dbo].[Payments] ON 

INSERT [dbo].[Payments] ([paymentId], [bookingId], [installmentId], [amount], [paymentDate], [method]) VALUES (1, 1, NULL, CAST(1000.00 AS Decimal(15, 2)), CAST(N'2026-12-27' AS Date), N'Cash')
SET IDENTITY_INSERT [dbo].[Payments] OFF
GO
SET IDENTITY_INSERT [dbo].[Projects] ON 

INSERT [dbo].[Projects] ([projectId], [name], [city], [description]) VALUES (1, N'Green Valley', N'Lahore', N'Residential and commercial society')
SET IDENTITY_INSERT [dbo].[Projects] OFF
GO
SET IDENTITY_INSERT [dbo].[Properties] ON 

INSERT [dbo].[Properties] ([propertyId], [projectId], [propertyType], [address], [city], [areaSize], [price], [status], [bedrooms], [floors], [plotNumber], [plotCategory], [unitType], [floorNumber]) VALUES (1, 1, N'House', N'Phase 2 Verification House', N'Lahore', CAST(1200.00 AS Decimal(10, 2)), CAST(1000000.00 AS Decimal(15, 2)), N'Booked', 2, 1, NULL, NULL, NULL, NULL)
SET IDENTITY_INSERT [dbo].[Properties] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 

INSERT [dbo].[Users] ([userId], [userName], [passwordHash], [role], [email], [agentId]) VALUES (1, N'admin', N'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3', N'Admin', N'admin@example.com', NULL)
INSERT [dbo].[Users] ([userId], [userName], [passwordHash], [role], [email], [agentId]) VALUES (2, N'agent1', N'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3', N'Agent', N'agent1@example.com', 1)
INSERT [dbo].[Users] ([userId], [userName], [passwordHash], [role], [email], [agentId]) VALUES (3, N'accountant1', N'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3', N'Accountant', N'accountant@example.com', NULL)
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
/****** Object:  Index [UQ__Commissi__C6D03BCCAA0845A9]    Script Date: 12/30/2026 12:44:35 AM ******/
ALTER TABLE [dbo].[Commissions] ADD UNIQUE NONCLUSTERED 
(
	[bookingId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Users__66DCF95C3A77DB58]    Script Date: 12/30/2026 12:44:35 AM ******/
ALTER TABLE [dbo].[Users] ADD UNIQUE NONCLUSTERED 
(
	[userName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Agents] ADD  DEFAULT ((2)) FOR [commissionRate]
GO
ALTER TABLE [dbo].[Bookings] ADD  DEFAULT ((0)) FOR [downPayment]
GO
ALTER TABLE [dbo].[Bookings] ADD  DEFAULT ('Active') FOR [status]
GO
ALTER TABLE [dbo].[Installments] ADD  DEFAULT ((0)) FOR [paidAmount]
GO
ALTER TABLE [dbo].[Installments] ADD  DEFAULT ('Pending') FOR [status]
GO
ALTER TABLE [dbo].[Properties] ADD  DEFAULT ('Available') FOR [status]
GO
ALTER TABLE [dbo].[SiteVisits] ADD  DEFAULT ('Scheduled') FOR [status]
GO
ALTER TABLE [dbo].[Bookings]  WITH CHECK ADD FOREIGN KEY([agentId])
REFERENCES [dbo].[Agents] ([agentId])
GO
ALTER TABLE [dbo].[Bookings]  WITH CHECK ADD FOREIGN KEY([clientId])
REFERENCES [dbo].[Clients] ([clientId])
GO
ALTER TABLE [dbo].[Bookings]  WITH CHECK ADD FOREIGN KEY([propertyId])
REFERENCES [dbo].[Properties] ([propertyId])
GO
ALTER TABLE [dbo].[Commissions]  WITH CHECK ADD FOREIGN KEY([agentId])
REFERENCES [dbo].[Agents] ([agentId])
GO
ALTER TABLE [dbo].[Commissions]  WITH CHECK ADD FOREIGN KEY([bookingId])
REFERENCES [dbo].[Bookings] ([bookingId])
GO
ALTER TABLE [dbo].[Installments]  WITH CHECK ADD FOREIGN KEY([bookingId])
REFERENCES [dbo].[Bookings] ([bookingId])
GO
ALTER TABLE [dbo].[Payments]  WITH CHECK ADD FOREIGN KEY([bookingId])
REFERENCES [dbo].[Bookings] ([bookingId])
GO
ALTER TABLE [dbo].[Payments]  WITH CHECK ADD FOREIGN KEY([installmentId])
REFERENCES [dbo].[Installments] ([installmentId])
GO
ALTER TABLE [dbo].[Properties]  WITH CHECK ADD FOREIGN KEY([projectId])
REFERENCES [dbo].[Projects] ([projectId])
GO
ALTER TABLE [dbo].[SiteVisits]  WITH CHECK ADD FOREIGN KEY([agentId])
REFERENCES [dbo].[Agents] ([agentId])
GO
ALTER TABLE [dbo].[SiteVisits]  WITH CHECK ADD FOREIGN KEY([clientId])
REFERENCES [dbo].[Clients] ([clientId])
GO
ALTER TABLE [dbo].[SiteVisits]  WITH CHECK ADD FOREIGN KEY([propertyId])
REFERENCES [dbo].[Properties] ([propertyId])
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD FOREIGN KEY([agentId])
REFERENCES [dbo].[Agents] ([agentId])
GO
ALTER TABLE [dbo].[Bookings]  WITH CHECK ADD CHECK  (([status]='Cancelled' OR [status]='Active'))
GO
ALTER TABLE [dbo].[Clients]  WITH CHECK ADD CHECK  (([clientType]='Tenant' OR [clientType]='Seller' OR [clientType]='Buyer'))
GO
ALTER TABLE [dbo].[Installments]  WITH CHECK ADD CHECK  (([status]='Overdue' OR [status]='Paid' OR [status]='Pending'))
GO
ALTER TABLE [dbo].[Payments]  WITH CHECK ADD CHECK  (([method]='Cheque' OR [method]='Bank' OR [method]='Cash'))
GO
ALTER TABLE [dbo].[Properties]  WITH CHECK ADD CHECK  (([propertyType]='Commercial' OR [propertyType]='Plot' OR [propertyType]='House'))
GO
ALTER TABLE [dbo].[Properties]  WITH CHECK ADD CHECK  (([status]='Sold' OR [status]='Booked' OR [status]='Available'))
GO
ALTER TABLE [dbo].[SiteVisits]  WITH CHECK ADD CHECK  (([status]='Cancelled' OR [status]='Completed' OR [status]='Scheduled'))
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD CHECK  (([role]='Accountant' OR [role]='Agent' OR [role]='Admin'))
GO
USE [master]
GO
ALTER DATABASE [RealEstateDB] SET  READ_WRITE 
GO
