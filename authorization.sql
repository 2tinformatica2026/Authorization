CREATE TABLE [dbo].[Policies](
	[PolicyId] [int] NOT NULL,
	[PolicyName] [varchar](40) NOT NULL,
 CONSTRAINT [PK_Policy] PRIMARY KEY CLUSTERED (	[PolicyId] ASC ) 
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Policies]   
ADD CONSTRAINT IX_Policies UNIQUE (PolicyName);  
GO

CREATE TABLE [dbo].[Claims](
	[ClaimId] [int] NOT NULL,
	[ClaimType] [varchar](40) NOT NULL,
	[ClaimValue] [varchar](40) NULL,
 CONSTRAINT [PK_Claims] PRIMARY KEY CLUSTERED ( [ClaimId] ASC )
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Claims]   
ADD CONSTRAINT IX_Claims UNIQUE (ClaimType,ClaimType);  
GO

CREATE TABLE [dbo].[Crs_Policies_Claims](
	[PolicyId] [int] NOT NULL,
	[ClaimId] [int] NOT NULL,
 CONSTRAINT [PK_Crs_Policies_Claims] PRIMARY KEY CLUSTERED ( [PolicyId] ASC, [ClaimId] ASC )
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Crs_Policies_Claims]  WITH CHECK ADD  CONSTRAINT [FK_Crs_Policies_Claims_Claims] FOREIGN KEY([ClaimId])
REFERENCES [dbo].[Claims] ([ClaimId])
GO

ALTER TABLE [dbo].[Crs_Policies_Claims] CHECK CONSTRAINT [FK_Crs_Policies_Claims_Claims]
GO

ALTER TABLE [dbo].[Crs_Policies_Claims]  WITH CHECK ADD  CONSTRAINT [FK_Crs_Policies_Claims_Policies] FOREIGN KEY([PolicyId])
REFERENCES [dbo].[Policies] ([PolicyId])
GO

ALTER TABLE [dbo].[Crs_Policies_Claims] CHECK CONSTRAINT [FK_Crs_Policies_Claims_Policies]
GO

insert into [dbo].[Policies] ([PolicyId],[PolicyName]) values (1,'Administration Office')
GO
insert into [dbo].[Policies] ([PolicyId],[PolicyName]) values (2,'Customers Administration')
GO
insert into [dbo].[Policies] ([PolicyId],[PolicyName]) values (3,'Suppliers Administration')
GO

insert into [dbo].[Claims] ([ClaimId],[ClaimType],[ClaimValue]) values (1,'Administration Office',null)
GO
insert into [dbo].[Claims] ([ClaimId],[ClaimType],[ClaimValue]) values (2,'Administrator','Customers')
GO
insert into [dbo].[Claims] ([ClaimId],[ClaimType],[ClaimValue]) values (3,'Administrator','Suppliers')
GO

insert into [dbo].[Crs_Policies_Claims] ([PolicyId],[ClaimId]) values (1,1)
GO
insert into [dbo].[Crs_Policies_Claims] ([PolicyId],[ClaimId]) values (2,1)
GO
insert into [dbo].[Crs_Policies_Claims] ([PolicyId],[ClaimId]) values (2,2)
GO
insert into [dbo].[Crs_Policies_Claims] ([PolicyId],[ClaimId]) values (3,1)
GO
insert into [dbo].[Crs_Policies_Claims] ([PolicyId],[ClaimId]) values (3,3)
GO


