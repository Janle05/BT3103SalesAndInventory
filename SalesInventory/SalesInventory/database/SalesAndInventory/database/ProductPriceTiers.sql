CREATE TABLE [dbo].[ProductPriceTiers](
	[TierID] [int] IDENTITY(1,1) NOT NULL,
	[ProductID] [int] NOT NULL,
	[MinQuantity] [int] NOT NULL,
	[UnitPrice] [decimal](10, 2) NOT NULL,
 CONSTRAINT [PK_ProductPriceTiers] PRIMARY KEY CLUSTERED 
(
	[TierID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_ProductPriceTiers] UNIQUE NONCLUSTERED 
(
	[ProductID] ASC,
	[MinQuantity] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[ProductPriceTiers]  ADD  CONSTRAINT [FK_ProductPriceTiers_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID])
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[ProductPriceTiers] CHECK CONSTRAINT [FK_ProductPriceTiers_Products]
GO

ALTER TABLE [dbo].[ProductPriceTiers]  ADD  CONSTRAINT [CK_ProductPriceTiers_Min] CHECK  (([MinQuantity]>=(2)))
GO

ALTER TABLE [dbo].[ProductPriceTiers] CHECK CONSTRAINT [CK_ProductPriceTiers_Min]
GO

ALTER TABLE [dbo].[ProductPriceTiers] ADD  CONSTRAINT [CK_ProductPriceTiers_Price] CHECK  (([UnitPrice]>(0)))
GO

ALTER TABLE [dbo].[ProductPriceTiers] CHECK CONSTRAINT [CK_ProductPriceTiers_Price]
GO