CREATE TABLE [dbo].[StockMovements](
	[MovementID] [int] IDENTITY(1,1) NOT NULL,
	[ProductID] [int] NOT NULL,
	[MovementType] [varchar](30) NOT NULL,
	[Quantity] [int] NOT NULL,
	[Reason] [varchar](255) NULL,
	[MovementDate] [datetime] NOT NULL,
	[UserID] [int] NULL,
 CONSTRAINT [PK_StockMovements] PRIMARY KEY CLUSTERED 
(
	[MovementID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[StockMovements] ADD  CONSTRAINT [DF_StockMovements_Date]  DEFAULT (getdate()) FOR [MovementDate]
GO

ALTER TABLE [dbo].[StockMovements]  ADD  CONSTRAINT [FK_StockMovements_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
GO

ALTER TABLE [dbo].[StockMovements] CHECK CONSTRAINT [FK_StockMovements_Products]
GO

ALTER TABLE [dbo].[StockMovements] ADD  CONSTRAINT [FK_StockMovements_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO

ALTER TABLE [dbo].[StockMovements] CHECK CONSTRAINT [FK_StockMovements_Users]
GO