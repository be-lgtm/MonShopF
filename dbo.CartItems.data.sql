SET IDENTITY_INSERT [dbo].[CartItems] ON
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (1, N'5b476abe-e3e5-eb5c-fcff-9bbb717c00aa', 1, 1, N'2025-12-21 10:23:01')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (2, N'fc853a93-c335-0c63-96a2-f0f33362bccb', 1, 1, N'2025-12-21 10:23:08')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (3, N'7cea3f41-0025-3623-7fe8-92fa095cb5f3', 2, 1, N'2025-12-21 10:23:55')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (5, N'5e702341-8dd3-8d49-5907-ac1157c82cc0', 1, 1, N'2025-12-21 10:27:52')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (6, N'5e702341-8dd3-8d49-5907-ac1157c82cc0', 2, 1, N'2025-12-21 10:28:53')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (8, N'c8236267-fbba-9025-4c5f-09c27227e49c', 2, 2, N'2025-12-21 10:30:16')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (10, N'6b98be5f-4e68-3ac7-757b-3166cc4aa5db', 10, 5, N'2025-12-21 10:54:42')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (11, N'6b98be5f-4e68-3ac7-757b-3166cc4aa5db', 11, 15, N'2025-12-21 10:54:56')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (12, N'd44a6ec1-4bf9-a611-523f-39da80a5447c', 1, 4, N'2025-12-21 11:26:08')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (14, N'dcf624ea-2316-1b46-2bba-bc1c9b98ff85', 14, 2, N'2025-12-21 11:45:30')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (15, N'98317071-aa8f-4be9-a187-a5eeb7e0baf3', 15, 1, N'2025-12-21 11:53:41')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (16, N'98317071-aa8f-4be9-a187-a5eeb7e0baf3', 14, 1, N'2025-12-21 11:53:46')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (17, N'ade313c7-d594-a9c4-3b28-16b5b8510606', 15, 4, N'2025-12-21 11:54:10')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (18, N'e182c005-9b5a-1f72-9c1d-e74a0a3d9694', 3, 3, N'2025-12-22 14:12:31')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (19, N'6f8f1441-811c-c271-1e8d-4c36d13c8dd1', 2, 1, N'2025-12-22 14:39:26')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (40, N'55fe5a26-0b38-42b3-8f17-89ae7e9a26db', 1, 3, N'2025-12-29 16:00:17')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (41, N'55fe5a26-0b38-42b3-8f17-89ae7e9a26db', 2, 2, N'2025-12-29 16:00:21')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (42, N'a64030e8-dbe3-41be-9d27-1ece6dec62a5', 2, 1, N'2025-12-29 16:25:12')
INSERT INTO [dbo].[CartItems] ([Id], [SessionId], [ProductId], [Quantity], [AddedAt]) VALUES (43, N'a64030e8-dbe3-41be-9d27-1ece6dec62a5', 1, 1, N'2025-12-29 16:26:04')
SET IDENTITY_INSERT [dbo].[CartItems] OFF

SELECT * 
FROM dbo.CartItems 
WHERE CAST(AddedAt AS DATE) = '2025-01-04'
ORDER BY AddedAt DESC