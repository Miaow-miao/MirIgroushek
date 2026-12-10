/* МирИгрушек — SQL Server. Скрипт создаёт схему и импортирует исходные данные.
   ВАЖНО: повторный запуск удалит таблицы этой БД и создаст их заново.
   Поле фото во всех товарах намеренно заполнено значением 'путь к фото'.
   Невозможная дата заказа 30.02.2025 из источника заменена на 28.02.2025. */
IF DB_ID(N'MirIgroushekDB') IS NULL CREATE DATABASE MirIgroushekDB;
GO
USE MirIgroushekDB;
GO
SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NOT NULL DROP TABLE dbo.OrderItems;
IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL DROP TABLE dbo.Products;
IF OBJECT_ID(N'dbo.PickupPoints', N'U') IS NOT NULL DROP TABLE dbo.PickupPoints;
IF OBJECT_ID(N'dbo.OrderStatuses', N'U') IS NOT NULL DROP TABLE dbo.OrderStatuses;
IF OBJECT_ID(N'dbo.Units', N'U') IS NOT NULL DROP TABLE dbo.Units;
IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NOT NULL DROP TABLE dbo.Manufacturers;
IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NOT NULL DROP TABLE dbo.Suppliers;
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL DROP TABLE dbo.Categories;
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
IF OBJECT_ID(N'dbo.Roles', N'U') IS NOT NULL DROP TABLE dbo.Roles;
GO

CREATE TABLE dbo.Roles (RoleId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY, Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_Roles_Name UNIQUE);
CREATE TABLE dbo.Users (UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY, FullName NVARCHAR(150) NOT NULL, Login NVARCHAR(150) NOT NULL CONSTRAINT UQ_Users_Login UNIQUE, Password NVARCHAR(100) NOT NULL, RoleId INT NOT NULL, CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId));
CREATE TABLE dbo.Categories (CategoryId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY, Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE);
CREATE TABLE dbo.Suppliers (SupplierId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Suppliers PRIMARY KEY, Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Suppliers_Name UNIQUE);
CREATE TABLE dbo.Manufacturers (ManufacturerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Manufacturers PRIMARY KEY, Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Manufacturers_Name UNIQUE);
CREATE TABLE dbo.Units (UnitId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Units PRIMARY KEY, Name NVARCHAR(30) NOT NULL CONSTRAINT UQ_Units_Name UNIQUE);
CREATE TABLE dbo.OrderStatuses (StatusId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderStatuses PRIMARY KEY, Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_OrderStatuses_Name UNIQUE);
CREATE TABLE dbo.PickupPoints (PickupPointId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PickupPoints PRIMARY KEY, Address NVARCHAR(250) NOT NULL);
CREATE TABLE dbo.Products (ProductId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY, Article NVARCHAR(20) NOT NULL CONSTRAINT UQ_Products_Article UNIQUE, Name NVARCHAR(250) NOT NULL, CategoryId INT NOT NULL, Description NVARCHAR(MAX) NULL, ManufacturerId INT NOT NULL, SupplierId INT NOT NULL, Price DECIMAL(10,2) NOT NULL, UnitId INT NOT NULL, StockQuantity INT NOT NULL, DiscountPercent INT NOT NULL CONSTRAINT DF_Products_Discount DEFAULT(0), ImagePath NVARCHAR(500) NOT NULL CONSTRAINT DF_Products_ImagePath DEFAULT(N'путь к фото'), CONSTRAINT CK_Products_Price CHECK(Price >= 0), CONSTRAINT CK_Products_Stock CHECK(StockQuantity >= 0), CONSTRAINT CK_Products_Discount CHECK(DiscountPercent BETWEEN 0 AND 100), CONSTRAINT FK_Products_Categories FOREIGN KEY(CategoryId) REFERENCES dbo.Categories(CategoryId), CONSTRAINT FK_Products_Manufacturers FOREIGN KEY(ManufacturerId) REFERENCES dbo.Manufacturers(ManufacturerId), CONSTRAINT FK_Products_Suppliers FOREIGN KEY(SupplierId) REFERENCES dbo.Suppliers(SupplierId), CONSTRAINT FK_Products_Units FOREIGN KEY(UnitId) REFERENCES dbo.Units(UnitId));
CREATE TABLE dbo.Orders (OrderId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY, UserId INT NOT NULL, StatusId INT NOT NULL, PickupPointId INT NOT NULL, OrderDate DATE NOT NULL, DeliveryDate DATE NULL, PickupCode NVARCHAR(30) NOT NULL, CONSTRAINT CK_Orders_DeliveryDate CHECK(DeliveryDate IS NULL OR DeliveryDate >= OrderDate), CONSTRAINT FK_Orders_Users FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId), CONSTRAINT FK_Orders_OrderStatuses FOREIGN KEY(StatusId) REFERENCES dbo.OrderStatuses(StatusId), CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY(PickupPointId) REFERENCES dbo.PickupPoints(PickupPointId));
CREATE TABLE dbo.OrderItems (OrderId INT NOT NULL, ProductId INT NOT NULL, Quantity INT NOT NULL, CONSTRAINT PK_OrderItems PRIMARY KEY(OrderId, ProductId), CONSTRAINT CK_OrderItems_Quantity CHECK(Quantity > 0), CONSTRAINT FK_OrderItems_Orders FOREIGN KEY(OrderId) REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE, CONSTRAINT FK_OrderItems_Products FOREIGN KEY(ProductId) REFERENCES dbo.Products(ProductId));
CREATE INDEX IX_Products_Name ON dbo.Products(Name);
CREATE INDEX IX_Orders_OrderDate ON dbo.Orders(OrderDate);
GO

SET IDENTITY_INSERT dbo.Roles ON;
INSERT INTO dbo.Roles (RoleId, Name) VALUES
    (1, N'Администратор'),
    (2, N'Менеджер'),
    (3, N'Авторизированный клиент');
SET IDENTITY_INSERT dbo.Roles OFF;

SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (UserId, FullName, Login, Password, RoleId) VALUES
    (1, N'Ворсин Петр Евгеньевич', N'94d5ous@gmail.com', N'uzWC67', 1),
    (2, N'Старикова Елена Павловна', N'uth4iz@mail.com', N'2L6KZG', 1),
    (3, N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ', 1),
    (4, N'Михайлюк Анна Вячеславовна', N'1diph5e@tutanota.com', N'8ntwUp', 2),
    (5, N'Ситдикова Елена Анатольевна', N'tjde7c@yahoo.com', N'YOyhfR', 2),
    (6, N'Никифорова Весения Николаевна', N'wpmrc3do@tutanota.com', N'RSbvHv', 2),
    (7, N'Степанов Михаил Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9', 3),
    (8, N'Ворсин Петр Евгеньевич', N'ptec8ym@yahoo.com', N'LdNyos', 3),
    (9, N'Старикова Елена Павловна', N'1qz4kw@mail.com', N'gynQMT', 3),
    (10, N'Сазонов Руслан Германович', N'4np6se@mail.com', N'AtnDjr', 3);
SET IDENTITY_INSERT dbo.Users OFF;

SET IDENTITY_INSERT dbo.Categories ON;
INSERT INTO dbo.Categories (CategoryId, Name) VALUES
    (1, N'Игровой набор'),
    (2, N'Конструктор'),
    (3, N'Детский музыкальный инструмент'),
    (4, N'Машинка');
SET IDENTITY_INSERT dbo.Categories OFF;

SET IDENTITY_INSERT dbo.Suppliers ON;
INSERT INTO dbo.Suppliers (SupplierId, Name) VALUES
    (1, N'Pikeshop'),
    (2, N'Playbig'),
    (3, N'Knauf'),
    (4, N'CHILITOY'),
    (5, N'Vinylon');
SET IDENTITY_INSERT dbo.Suppliers OFF;

SET IDENTITY_INSERT dbo.Manufacturers ON;
INSERT INTO dbo.Manufacturers (ManufacturerId, Name) VALUES
    (1, N'ABSпластик'),
    (2, N'BambiniFelici'),
    (3, N'Junion');
SET IDENTITY_INSERT dbo.Manufacturers OFF;

SET IDENTITY_INSERT dbo.Units ON;
INSERT INTO dbo.Units (UnitId, Name) VALUES
    (1, N'шт.');
SET IDENTITY_INSERT dbo.Units OFF;

SET IDENTITY_INSERT dbo.OrderStatuses ON;
INSERT INTO dbo.OrderStatuses (StatusId, Name) VALUES
    (1, N'Завершен'),
    (2, N'Новый');
SET IDENTITY_INSERT dbo.OrderStatuses OFF;

SET IDENTITY_INSERT dbo.PickupPoints ON;
INSERT INTO dbo.PickupPoints (PickupPointId, Address) VALUES
    (1, N'420151, г. Лесной, ул. Вишневая, 32'),
    (2, N'125061, г. Лесной, ул. Подгорная, 8'),
    (3, N'630370, г. Лесной, ул. Шоссейная, 24'),
    (4, N'400562, г. Лесной, ул. Зеленая, 32'),
    (5, N'614510, г. Лесной, ул. Маяковского, 47'),
    (6, N'410542, г. Лесной, ул. Светлая, 46'),
    (7, N'620839, г. Лесной, ул. Цветочная, 8'),
    (8, N'443890, г. Лесной, ул. Коммунистическая, 1'),
    (9, N'603379, г. Лесной, ул. Спортивная, 46'),
    (10, N'603721, г. Лесной, ул. Гоголя, 41'),
    (11, N'410172, г. Лесной, ул. Северная, 13'),
    (12, N'614611, г. Лесной, ул. Молодежная, 50'),
    (13, N'454311, г.Лесной, ул. Новая, 19'),
    (14, N'660007, г.Лесной, ул. Октябрьская, 19'),
    (15, N'603036, г. Лесной, ул. Садовая, 4'),
    (16, N'394060, г.Лесной, ул. Фрунзе, 43'),
    (17, N'410661, г. Лесной, ул. Школьная, 50'),
    (18, N'625590, г. Лесной, ул. Коммунистическая, 20'),
    (19, N'625683, г. Лесной, ул. 8 Марта'),
    (20, N'450983, г.Лесной, ул. Комсомольская, 26'),
    (21, N'394782, г. Лесной, ул. Чехова, 3'),
    (22, N'603002, г. Лесной, ул. Дзержинского, 28'),
    (23, N'450558, г. Лесной, ул. Набережная, 30'),
    (24, N'344288, г. Лесной, ул. Чехова, 1'),
    (25, N'614164, г.Лесной, ул. Степная, 30'),
    (26, N'394242, г. Лесной, ул. Коммунистическая, 43'),
    (27, N'660540, г. Лесной, ул. Солнечная, 25'),
    (28, N'125837, г. Лесной, ул. Шоссейная, 40'),
    (29, N'125703, г. Лесной, ул. Партизанская, 49'),
    (30, N'625283, г. Лесной, ул. Победы, 46'),
    (31, N'614753, г. Лесной, ул. Полевая, 35'),
    (32, N'426030, г. Лесной, ул. Маяковского, 44'),
    (33, N'450375, г. Лесной ул. Клубная, 44'),
    (34, N'625560, г. Лесной, ул. Некрасова, 12'),
    (35, N'630201, г. Лесной, ул. Комсомольская, 17'),
    (36, N'190949, г. Лесной, ул. Мичурина, 26');
SET IDENTITY_INSERT dbo.PickupPoints OFF;

SET IDENTITY_INSERT dbo.Products ON;
INSERT INTO dbo.Products (ProductId, Article, Name, CategoryId, Description, ManufacturerId, SupplierId, Price, UnitId, StockQuantity, DiscountPercent, ImagePath) VALUES
    (1, N'PMEZMH', N'Детский игровой набор машинок Щенячий патруль / Dogs mini . 9 героев + 9 инерфионных машинок', 1, N'Детский набор машинок с героями мультсериала «Щенячий патруль» подойдет как для мальчиков, так и для девочек. В детский набор входит 9 фигурок щенков спасателей.', 1, 1, 1414, 1, 50, 22, N'путь к фото'),
    (2, N'BPV4MM', N'Конструктор Гарри Поттер Сова Букля 630 деталей совместим с lego harry potter, лего совместимый)', 2, N'Коллекционная модель Букля состоит из множества потрясающих элементов, а также специального механизма внутри. С его помощью можно плавно поднимать-опускать крылья птицы.', 1, 2, 771, 1, 26, 15, N'путь к фото'),
    (3, N'JVL42J', N'Музыкальные инструменты для детей, ксилофон, барабаны, развивающие игрушки, игрушки для детей', 3, N'Откройте мир музыки для вашего ребенка с этой уникальной игрушкой! Это многофункциональное музыкальное чудо объединяет в себе всё, что нужно для творческого развития.', 2, 2, 2750, 1, 0, 15, N'путь к фото'),
    (4, N'F895RB', N'Машинка игрушка диско шар светящаяся музыкальная', 4, N'Светящаяся музыкальная машина с диско шаром переливается разными цветами, играет ритмичные мелодии, объезжает препятствия и крутится, поэтому с ней точно не будет скучно.', 1, 3, 368, 1, 7, 6, N'путь к фото'),
    (5, N'3XBOTN', N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track, с машинкой и удобным хранением, HTK16', 1, N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track - это уникальная игра, которая позволит вам испытать себя и своих друзей в скорости и ловкости. Этот набор состоит из металлической дорожки с циклоном, которая создает потрясающий эффект и добавляет дополнительную сложность в игру.', 2, 3, 3426, 1, 21, 10, N'путь к фото'),
    (6, N'3L7RCZ', N'Игровой набор с деревянными машинками Стройплощадка Кран-Паркс, Junion', 1, N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', 3, 3, 7400, 1, 0, 15, N'путь к фото'),
    (7, N'S72AM3', N'Синтезатор детский с микрофоном 61 клавиша', 3, N'Откройте для ребенка дверь в мир музыки с детским синтезатором! Этот компактный инструмент с микрофоном станет верным другом для юных музыкантов, помогая им развивать творческий потенциал и получать удовольствие от игры.', 3, 4, 1749, 1, 35, 10, N'путь к фото'),
    (8, N'2G3280', N'Деревянный игровой набор JUNION Стройплощадка "Кран-Паркс" с подъёмным, строительным краном и машинками, 18 предметов, подвижные элементы', 1, N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', 3, 5, 1624, 1, 20, 9, N'путь к фото'),
    (9, N'MIO8YV', N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', 3, N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', 2, 5, 305, 1, 31, 9, N'путь к фото'),
    (10, N'UER2QD', N'Большой набор опытов и экспериментов для детей 14 в 1', 1, N'Большой набор опытов и экспериментов для детей 14 в 1', 2, 5, 2506, 1, 27, 8, N'путь к фото');
SET IDENTITY_INSERT dbo.Products OFF;

SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders (OrderId, UserId, StatusId, PickupPointId, OrderDate, DeliveryDate, PickupCode) VALUES
    (1, 7, 1, 1, N'2025-02-27', N'2025-04-20', N'901'),
    (2, 8, 1, 11, N'2024-09-28', N'2025-04-21', N'902'),
    (3, 9, 1, 2, N'2025-03-21', N'2025-04-22', N'903'),
    (4, 10, 1, 11, N'2025-02-20', N'2025-04-23', N'904'),
    (5, 7, 1, 2, N'2025-03-17', N'2025-04-24', N'905'),
    (6, 8, 1, 15, N'2025-03-01', N'2025-04-25', N'906'),
    (7, 9, 1, 3, N'2025-02-28', N'2025-04-26', N'907'),
    (8, 10, 2, 19, N'2025-03-31', N'2025-04-27', N'908'),
    (9, 9, 2, 5, N'2025-04-02', N'2025-04-28', N'909'),
    (10, 10, 2, 19, N'2025-04-03', N'2025-04-29', N'910');
SET IDENTITY_INSERT dbo.Orders OFF;

INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity) VALUES
    (1, 1, 2),
    (1, 2, 2),
    (2, 3, 1),
    (2, 4, 1),
    (3, 5, 10),
    (3, 6, 10),
    (4, 7, 5),
    (4, 8, 4),
    (5, 9, 2),
    (5, 10, 2),
    (6, 1, 2),
    (6, 2, 2),
    (7, 3, 1),
    (7, 4, 1),
    (8, 5, 10),
    (8, 6, 10),
    (9, 7, 5),
    (9, 8, 4),
    (10, 9, 2),
    (10, 10, 2);

GO
PRINT N'База данных MirIgroushekDB создана и заполнена.';
GO