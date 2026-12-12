-- 1. Создание новой учебной базы. Скрипт рассчитан на первый запуск.

USE master;

GO

IF DB_ID(N'ShoesShopExam') IS NULL EXEC(N'CREATE DATABASE ShoesShopExam');

GO

USE ShoesShopExam;

GO

SET XACT_ABORT ON;

BEGIN TRY

BEGIN TRANSACTION;

-- 2. Справочники и основные таблицы.

CREATE TABLE dbo.UserRole (
    UserRoleId int PRIMARY KEY,
    Name nvarchar(100) NOT NULL UNIQUE
);

INSERT INTO dbo.UserRole (UserRoleId, Name) VALUES
    (1, N'Администратор'),
    (2, N'Менеджер'),
    (3, N'Авторизированный клиент');

CREATE TABLE dbo.Category (
    CategoryId int PRIMARY KEY,
    Name nvarchar(100) NOT NULL UNIQUE
);

INSERT INTO dbo.Category (CategoryId, Name) VALUES
    (1, N'Женская обувь'),
    (2, N'Мужская обувь');

CREATE TABLE dbo.Supplier (
    SupplierId int PRIMARY KEY,
    Name nvarchar(100) NOT NULL UNIQUE
);

INSERT INTO dbo.Supplier (SupplierId, Name) VALUES
    (1, N'Kari'),
    (2, N'Обувь для вас');

CREATE TABLE dbo.Manufacturer (
    ManufacturerId int PRIMARY KEY,
    Name nvarchar(100) NOT NULL UNIQUE
);

INSERT INTO dbo.Manufacturer (ManufacturerId, Name) VALUES
    (1, N'Kari'),
    (2, N'Marco Tozzi'),
    (3, N'Рос'),
    (4, N'Rieker'),
    (5, N'Alessio Nesca'),
    (6, N'CROSBY');

CREATE TABLE dbo.Unit (
    UnitId int PRIMARY KEY,
    Name nvarchar(100) NOT NULL UNIQUE
);

INSERT INTO dbo.Unit (UnitId, Name) VALUES
    (1, N'шт.');

CREATE TABLE dbo.OrderStatus (
    OrderStatusId int PRIMARY KEY,
    Name nvarchar(100) NOT NULL UNIQUE
);

INSERT INTO dbo.OrderStatus (OrderStatusId, Name) VALUES
    (1, N'Завершен'),
    (2, N'Новый');

CREATE TABLE dbo.AppUser (
    UserId int PRIMARY KEY,
    UserRoleId int NOT NULL REFERENCES dbo.UserRole(UserRoleId),
    FullName nvarchar(200) NOT NULL,
    Login nvarchar(200) NOT NULL UNIQUE,
    DemoPassword nvarchar(200) NOT NULL
);

INSERT INTO dbo.AppUser (UserId, UserRoleId, FullName, Login, DemoPassword) VALUES
    (1, 1, N'Никифорова Весения Николаевна', N'94d5ous@gmail.com', N'uzWC67'),
    (2, 1, N'Сазонов Руслан Германович', N'uth4iz@mail.com', N'2L6KZG'),
    (3, 1, N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ'),
    (4, 2, N'Степанов Михаил Артёмович', N'1diph5e@tutanota.com', N'8ntwUp'),
    (5, 2, N'Ворсин Петр Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR'),
    (6, 2, N'Старикова Елена Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv'),
    (7, 3, N'Михайлюк Анна Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9'),
    (8, 3, N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos'),
    (9, 3, N'Ворсин Петр Евгеньевич', N'1qz4kw@mail.com', N'gynQMT'),
    (10, 3, N'Старикова Елена Павловна', N'4np6se@mail.com', N'AtnDjr');

CREATE TABLE dbo.PickupPoint (
    PickupPointId int PRIMARY KEY,
    Address nvarchar(300) NOT NULL
);

INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES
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
    (25, N'614164, г.Лесной,  ул. Степная, 30'),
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

CREATE TABLE dbo.Product (
    Article nvarchar(30) PRIMARY KEY,
    Name nvarchar(150) NOT NULL,
    UnitId int NOT NULL REFERENCES dbo.Unit(UnitId),
    Price decimal(12,2) NOT NULL CHECK (Price >= 0),
    SupplierId int NOT NULL REFERENCES dbo.Supplier(SupplierId),
    ManufacturerId int NOT NULL REFERENCES dbo.Manufacturer(ManufacturerId),
    CategoryId int NOT NULL REFERENCES dbo.Category(CategoryId),
    Discount int NOT NULL CHECK (Discount BETWEEN 0 AND 100),
    SizeRange nvarchar(30) NOT NULL,
    Description nvarchar(max) NULL,
    Photo nvarchar(255) NULL
);

INSERT INTO dbo.Product (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, SizeRange, Description, Photo) VALUES
    (N'А112Т4', N'Ботинки', 1, 4990, 1, 1, 1, 3, N'36-41', N'Женские Ботинки демисезонные kari', N'1.png'),
    (N'F635R4', N'Ботинки', 1, 3244, 2, 2, 1, 2, N'36-41', N'Ботинки Marco Tozzi женские демисезонные, размер 39, цвет бежевый', N'2.png'),
    (N'H782T5', N'Туфли', 1, 4499, 1, 1, 2, 4, N'40-45', N'Туфли kari мужские классика MYZ21AW-450A, размер 43, цвет: черный', N'3.png'),
    (N'G783F5', N'Ботинки', 1, 5900, 1, 3, 2, 2, N'40-45', N'Мужские ботинки Рос-Обувь кожаные с натуральным мехом', N'4.png'),
    (N'J384T6', N'Ботинки', 1, 3800, 2, 4, 2, 2, N'40-45', N'B3430/14 Полуботинки мужские Rieker', N'5.png'),
    (N'D572U8', N'Кроссовки', 1, 4100, 2, 3, 2, 3, N'40-45', N'129615-4 Кроссовки мужские', N'6.png'),
    (N'F572H7', N'Туфли', 1, 2700, 1, 2, 1, 2, N'36-41', N'Туфли Marco Tozzi женские летние, размер 39, цвет черный', N'7.png'),
    (N'D329H3', N'Полуботинки', 1, 1890, 2, 5, 1, 4, N'36-41', N'Полуботинки Alessio Nesca женские 3-30797-47, размер 37, цвет: бордовый', N'8.png'),
    (N'B320R5', N'Туфли', 1, 4300, 1, 4, 1, 2, N'36-41', N'Туфли Rieker женские демисезонные, размер 41, цвет коричневый', N'9.jpg'),
    (N'G432E4', N'Туфли', 1, 2800, 1, 1, 1, 3, N'36-41', N'Туфли kari женские TR-YR-413017, размер 37, цвет: черный', N'10.jpg'),
    (N'S213E3', N'Полуботинки', 1, 2156, 2, 6, 2, 3, N'40-45', N'407700/01-01 Полуботинки мужские CROSBY', NULL),
    (N'E482R4', N'Полуботинки', 1, 1800, 1, 1, 1, 2, N'36-41', N'Полуботинки kari женские MYZ20S-149, размер 41, цвет: черный', NULL),
    (N'S634B5', N'Кеды', 1, 5500, 2, 6, 2, 3, N'40-45', N'Кеды Caprice мужские демисезонные, размер 42, цвет черный', NULL),
    (N'K345R4', N'Полуботинки', 1, 2100, 2, 6, 2, 2, N'40-45', N'407700/01-02 Полуботинки мужские CROSBY', NULL),
    (N'O754F4', N'Туфли', 1, 5400, 2, 4, 1, 4, N'36-41', N'Туфли женские демисезонные Rieker артикул 55073-68/37', NULL),
    (N'G531F4', N'Ботинки', 1, 6600, 1, 1, 1, 12, N'36-41', N'Ботинки женские зимние ROMER арт. 893167-01 Черный', NULL),
    (N'J542F5', N'Тапочки', 1, 500, 1, 1, 2, 13, N'40-45', N'Тапочки мужские Арт.70701-55-67син р.41', NULL),
    (N'B431R5', N'Ботинки', 1, 2700, 2, 4, 2, 2, N'40-45', N'Мужские кожаные ботинки/мужские ботинки', NULL),
    (N'P764G4', N'Туфли', 1, 6800, 1, 6, 1, 15, N'36-41', N'Туфли женские, ARGO, размер 38', N'11.png'),
    (N'C436G5', N'Ботинки', 1, 10200, 1, 5, 1, 15, N'36-41', N'Ботинки женские, ARGO, размер 40', NULL),
    (N'F427R5', N'Ботинки', 1, 11800, 2, 4, 1, 15, N'36-41', N'Ботинки на молнии с декоративной пряжкой FRAU', NULL),
    (N'N457T5', N'Полуботинки', 1, 4600, 1, 6, 1, 3, N'36-41', N'Полуботинки Ботинки черные зимние, мех', NULL),
    (N'D364R4', N'Туфли', 1, 12400, 1, 1, 1, 16, N'36-41', N'Туфли Luiza Belly женские Kate-lazo черные из натуральной замши', NULL),
    (N'S326R5', N'Тапочки', 1, 9900, 2, 6, 2, 17, N'40-45', N'Мужские кожаные тапочки "Профиль С.Дали"', NULL),
    (N'L754R4', N'Полуботинки', 1, 1700, 1, 1, 1, 2, N'36-41', N'Полуботинки kari женские WB2020SS-26, размер 38, цвет: черный', NULL),
    (N'M542T5', N'Кроссовки', 1, 2800, 2, 4, 2, 18, N'40-45', N'Кроссовки мужские TOFA', NULL),
    (N'D268G5', N'Туфли', 1, 4399, 2, 4, 1, 3, N'36-41', N'Туфли Rieker женские демисезонные, размер 36, цвет коричневый', NULL),
    (N'T324F5', N'Сапоги', 1, 4699, 1, 6, 1, 2, N'36-41', N'Сапоги замша Цвет: синий', N'12.png'),
    (N'K358H6', N'Тапочки', 1, 599, 1, 4, 2, 20, N'40-45', N'Тапочки мужские син р.41', NULL),
    (N'H535R5', N'Ботинки', 1, 2300, 2, 4, 1, 2, N'36-41', N'Женские Ботинки демисезонные', NULL);

CREATE TABLE dbo.ProductStock (
    Article nvarchar(30) NOT NULL REFERENCES dbo.Product(Article),
    ShoeSize int NOT NULL,
    Quantity int NOT NULL CHECK (Quantity >= 0),
    PRIMARY KEY (Article, ShoeSize)
);

INSERT INTO dbo.ProductStock (Article, ShoeSize, Quantity) VALUES
    (N'А112Т4', 37, 2),
    (N'А112Т4', 38, 4),
    (N'F635R4', 38, 5),
    (N'F635R4', 39, 8),
    (N'H782T5', 42, 2),
    (N'H782T5', 43, 3),
    (N'G783F5', 41, 3),
    (N'G783F5', 42, 5),
    (N'J384T6', 42, 6),
    (N'J384T6', 43, 10),
    (N'D572U8', 41, 2),
    (N'D572U8', 44, 4),
    (N'F572H7', 38, 6),
    (N'F572H7', 39, 8),
    (N'D329H3', 37, 4),
    (N'B320R5', 40, 2),
    (N'B320R5', 41, 4),
    (N'G432E4', 37, 10),
    (N'G432E4', 38, 5),
    (N'S213E3', 41, 3),
    (N'S213E3', 42, 3),
    (N'E482R4', 40, 6),
    (N'E482R4', 41, 8),
    (N'S634B5', 42, 0),
    (N'K345R4', 43, 3),
    (N'O754F4', 37, 9),
    (N'O754F4', 38, 9),
    (N'G531F4', 38, 4),
    (N'G531F4', 39, 5),
    (N'J542F5', 41, 0),
    (N'B431R5', 42, 5),
    (N'P764G4', 38, 10),
    (N'P764G4', 39, 5),
    (N'C436G5', 39, 4),
    (N'C436G5', 40, 5),
    (N'F427R5', 37, 5),
    (N'F427R5', 38, 6),
    (N'N457T5', 38, 6),
    (N'N457T5', 39, 7),
    (N'D364R4', 37, 5),
    (N'S326R5', 42, 7),
    (N'S326R5', 43, 8),
    (N'L754R4', 38, 7),
    (N'M542T5', 42, 3),
    (N'D268G5', 36, 6),
    (N'D268G5', 37, 6),
    (N'T324F5', 38, 5),
    (N'K358H6', 41, 2),
    (N'H535R5', 37, 3),
    (N'H535R5', 38, 4);

CREATE TABLE dbo.CustomerOrder (
    OrderId int PRIMARY KEY,
    OrderDate date NULL,
    DeliveryDate date NOT NULL,
    PickupPointId int NOT NULL REFERENCES dbo.PickupPoint(PickupPointId),
    UserId int NOT NULL REFERENCES dbo.AppUser(UserId),
    PickupCode nvarchar(20) NOT NULL,
    OrderStatusId int NOT NULL REFERENCES dbo.OrderStatus(OrderStatusId)
);

-- 3. У заказа 7 в Excel дата 30.02.2025. Оставляем NULL до уточнения.

INSERT INTO dbo.CustomerOrder (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, PickupCode, OrderStatusId) VALUES
    (1, '20250227', '20250420', 1, 4, N'901', 1),
    (2, '20220928', '20250421', 11, 1, N'902', 1),
    (3, '20250321', '20250422', 2, 2, N'903', 1),
    (4, '20250220', '20250423', 11, 3, N'904', 1),
    (5, '20250317', '20250424', 2, 4, N'905', 1),
    (6, '20250301', '20250425', 15, 1, N'906', 1),
    (7, NULL, '20250426', 3, 2, N'907', 1),
    (8, '20250331', '20250427', 19, 3, N'908', 2),
    (9, '20250402', '20250428', 5, 4, N'909', 2),
    (10, '20250403', '20250429', 19, 4, N'910', 2);

CREATE TABLE dbo.OrderItem (
    OrderId int NOT NULL REFERENCES dbo.CustomerOrder(OrderId),
    Article nvarchar(30) NOT NULL REFERENCES dbo.Product(Article),
    Quantity int NOT NULL CHECK (Quantity > 0),
    PRIMARY KEY (OrderId, Article)
);

INSERT INTO dbo.OrderItem (OrderId, Article, Quantity) VALUES
    (1, N'А112Т4', 2),
    (1, N'F635R4', 2),
    (2, N'H782T5', 1),
    (2, N'G783F5', 1),
    (3, N'J384T6', 10),
    (3, N'D572U8', 10),
    (4, N'F572H7', 5),
    (4, N'D329H3', 4),
    (5, N'А112Т4', 2),
    (5, N'F635R4', 2),
    (6, N'H782T5', 1),
    (6, N'G783F5', 1),
    (7, N'J384T6', 10),
    (7, N'D572U8', 10),
    (8, N'F572H7', 5),
    (8, N'D329H3', 4),
    (9, N'B320R5', 5),
    (9, N'G432E4', 1),
    (10, N'S213E3', 5),
    (10, N'E482R4', 5);

IF (SELECT COUNT(*) FROM dbo.Product) <> 30
 OR (SELECT COUNT(*) FROM dbo.ProductStock) <> 50
 OR (SELECT SUM(Quantity) FROM dbo.ProductStock) <> 252
 OR (SELECT COUNT(*) FROM dbo.AppUser) <> 10
 OR (SELECT COUNT(*) FROM dbo.PickupPoint) <> 36
 OR (SELECT COUNT(*) FROM dbo.CustomerOrder) <> 10
 OR (SELECT COUNT(*) FROM dbo.OrderItem) <> 20
    THROW 51000, N'Ошибка проверки импортированных данных.', 1;
IF COL_LENGTH(N'dbo.Product', N'ProductId') IS NULL
BEGIN
    ALTER TABLE dbo.Product ADD ProductId int NULL;
    EXEC(N'
        WITH NumberedProducts AS (
            SELECT ProductId, ROW_NUMBER() OVER (ORDER BY Article) AS NextId
            FROM dbo.Product
        )
        UPDATE NumberedProducts SET ProductId = NextId;
        ALTER TABLE dbo.Product ALTER COLUMN ProductId int NOT NULL;
        ALTER TABLE dbo.Product ADD CONSTRAINT UQ_Product_ProductId UNIQUE (ProductId);
    ');
END;
COMMIT TRANSACTION;

END TRY

BEGIN CATCH

    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;

    THROW;

END CATCH;

GO

-- 4. Контроль результата.

SELECT (SELECT COUNT(*) FROM dbo.Product) AS Models, (SELECT COUNT(*) FROM dbo.ProductStock) AS SizeRows, (SELECT SUM(Quantity) FROM dbo.ProductStock) AS TotalStock, (SELECT COUNT(*) FROM dbo.CustomerOrder) AS Orders, (SELECT COUNT(*) FROM dbo.OrderItem) AS OrderLines;

