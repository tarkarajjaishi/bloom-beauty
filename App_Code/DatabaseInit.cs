using System;
using System.Data.SqlClient;
using System.IO;
using System.Web;

namespace BloomBeauty
{
    public static class DatabaseInit
    {
        public static void Initialize()
        {
            string dbPath = HttpContext.Current.Server.MapPath("~/App_Data/BloomBeauty.mdf");
            if (File.Exists(dbPath))
                return;

            // Ensure App_Data directory exists
            string appDataDir = Path.GetDirectoryName(dbPath);
            if (!Directory.Exists(appDataDir))
                Directory.CreateDirectory(appDataDir);

            // Create the database file first using master connection
            string masterConn = @"Server=(localdb)\MSSQLLocalDB;Trusted_Connection=True;";
            using (SqlConnection conn = new SqlConnection(masterConn))
            {
                conn.Open();
                string createDbSql = string.Format(
                    "CREATE DATABASE [BloomBeautyFinal] ON PRIMARY (NAME=N'BloomBeauty', FILENAME=N'{0}') LOG ON (NAME=N'BloomBeauty_log', FILENAME=N'{1}')",
                    dbPath, dbPath.Replace(".mdf", "_log.ldf"));
                using (SqlCommand cmd = new SqlCommand(createDbSql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            // Wait a moment for DB to be ready
            System.Threading.Thread.Sleep(1000);

            CreateTables();
            SeedData();
            return;
        }

        public static void MigrateDatabase()
        {
            try
            {
                // Add PaymentMethod and PaymentStatus columns if they don't exist
                string migrateSql = @"
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Orders') AND name = 'PaymentMethod')
                    ALTER TABLE Orders ADD PaymentMethod NVARCHAR(50) NOT NULL DEFAULT 'Cash on Delivery';

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Orders') AND name = 'PaymentStatus')
                    ALTER TABLE Orders ADD PaymentStatus NVARCHAR(20) NOT NULL DEFAULT 'Pending';
                ";
                DbHelper.ExecuteNonQuery(migrateSql);
            }
            catch (Exception)
            {
                // Migration is best-effort on existing databases
            }
        }

        private static void CreateTables()
        {
            string sql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Username NVARCHAR(50) NOT NULL UNIQUE,
                    Email NVARCHAR(100) NOT NULL UNIQUE,
                    PasswordHash NVARCHAR(256) NOT NULL,
                    FullName NVARCHAR(100) NOT NULL,
                    Phone NVARCHAR(20),
                    Address NVARCHAR(500),
                    Role NVARCHAR(20) NOT NULL DEFAULT 'User',
                    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
                    IsDeleted BIT NOT NULL DEFAULT 0
                );

                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categories' AND xtype='U')
                CREATE TABLE Categories (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(100) NOT NULL,
                    Description NVARCHAR(500),
                    ImageUrl NVARCHAR(500),
                    IsDeleted BIT NOT NULL DEFAULT 0,
                    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
                );

                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
                CREATE TABLE Products (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(200) NOT NULL,
                    Description NVARCHAR(2000),
                    Price DECIMAL(18,2) NOT NULL,
                    ImageUrl NVARCHAR(500),
                    CategoryId INT NOT NULL FOREIGN KEY REFERENCES Categories(Id),
                    IsDeleted BIT NOT NULL DEFAULT 0,
                    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
                );

                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CartItems' AND xtype='U')
                CREATE TABLE CartItems (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id),
                    ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(Id),
                    Quantity INT NOT NULL DEFAULT 1,
                    AddedDate DATETIME NOT NULL DEFAULT GETDATE()
                );

                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Orders' AND xtype='U')
                CREATE TABLE Orders (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id),
                    TotalAmount DECIMAL(18,2) NOT NULL,
                    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
                    ShippingAddress NVARCHAR(500),
                    PaymentMethod NVARCHAR(50) NOT NULL DEFAULT 'Cash on Delivery',
                    PaymentStatus NVARCHAR(20) NOT NULL DEFAULT 'Pending',
                    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
                );

                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='OrderItems' AND xtype='U')
                CREATE TABLE OrderItems (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    OrderId INT NOT NULL FOREIGN KEY REFERENCES Orders(Id),
                    ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(Id),
                    ProductName NVARCHAR(200) NOT NULL,
                    Price DECIMAL(18,2) NOT NULL,
                    Quantity INT NOT NULL
                );

                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Reviews' AND xtype='U')
                CREATE TABLE Reviews (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(Id),
                    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id),
                    Rating INT NOT NULL CHECK (Rating >= 1 AND Rating <= 5),
                    Comment NVARCHAR(1000),
                    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
                );

                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Feedback' AND xtype='U')
                CREATE TABLE Feedback (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(100) NOT NULL,
                    Email NVARCHAR(100) NOT NULL,
                    Subject NVARCHAR(200) NOT NULL,
                    Message NVARCHAR(2000) NOT NULL,
                    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
                );
            ";
            DbHelper.ExecuteNonQuery(sql);
        }

        private static void SeedData()
        {
            // Seed Admin user (password: Admin123!)
            string adminHash = PasswordHelper.HashPassword("Admin123!");
            DbHelper.ExecuteNonQuery(
                "INSERT INTO Users (Username, Email, PasswordHash, FullName, Role) VALUES (@u, @e, @p, @f, @r)",
                new SqlParameter("@u", "admin"),
                new SqlParameter("@e", "admin@bloombeauty.com"),
                new SqlParameter("@p", adminHash),
                new SqlParameter("@f", "Administrator"),
                new SqlParameter("@r", "Admin"));

            // Seed Manager user (password: Manager123!)
            string managerHash = PasswordHelper.HashPassword("Manager123!");
            DbHelper.ExecuteNonQuery(
                "INSERT INTO Users (Username, Email, PasswordHash, FullName, Role) VALUES (@u, @e, @p, @f, @r)",
                new SqlParameter("@u", "manager"),
                new SqlParameter("@e", "manager@bloombeauty.com"),
                new SqlParameter("@p", managerHash),
                new SqlParameter("@f", "Manager"),
                new SqlParameter("@r", "Manager"));

            // Seed Categories
            string[] catNames = { "Skincare", "Haircare", "Makeup", "Body Care", "Nail Care", "Fragrance" };
            string[] catDescs = {
                "Premium skincare products for healthy, glowing skin including cleansers, moisturizers, serums and more.",
                "Professional haircare products for all hair types including shampoos, conditioners and treatments.",
                "High-quality makeup products from foundations to lipsticks for every occasion and style.",
                "Luxurious body care products including lotions, scrubs, bath bombs and body oils.",
                "Complete nail care range including polishes, treatments, tools and nail art accessories.",
                "Exquisite fragrances and perfumes for every mood and occasion from top brands."
            };
            string[] catImages = {
                "https://picsum.photos/seed/skincare/400/200",
                "https://picsum.photos/seed/haircare/400/200",
                "https://picsum.photos/seed/makeup/400/200",
                "https://picsum.photos/seed/bodycare/400/200",
                "https://picsum.photos/seed/nailcare/400/200",
                "https://picsum.photos/seed/fragrance/400/200"
            };

            for (int i = 0; i < catNames.Length; i++)
            {
                DbHelper.ExecuteNonQuery(
                    "INSERT INTO Categories (Name, Description, ImageUrl) VALUES (@n, @d, @img)",
                    new SqlParameter("@n", catNames[i]),
                    new SqlParameter("@d", catDescs[i]),
                    new SqlParameter("@img", catImages[i]));
            }

            // Seed Products
            string[,] products = {
                { "Vitamin C Serum", "Brightening vitamin C serum with hyaluronic acid for radiant skin", "1250.00", "1", "https://picsum.photos/seed/serum/400/200" },
                { "Hydrating Moisturizer", "Deep hydrating moisturizer with natural ingredients for all skin types", "890.00", "1", "https://picsum.photos/seed/moisturizer/400/200" },
                { "Gentle Cleanser", "Mild foaming cleanser that removes impurities without stripping moisture", "650.00", "1", "https://picsum.photos/seed/cleanser/400/200" },
                { "Argan Oil Shampoo", "Nourishing shampoo enriched with argan oil for smooth silky hair", "780.00", "2", "https://picsum.photos/seed/shampoo/400/200" },
                { "Hair Repair Mask", "Intensive repair mask for damaged and color-treated hair", "1100.00", "2", "https://picsum.photos/seed/hairmask/400/200" },
                { "Matte Lipstick Set", "Long-lasting matte lipstick collection in six stunning shades", "1450.00", "3", "https://picsum.photos/seed/lipstick/400/200" },
                { "Foundation SPF 30", "Full coverage foundation with sun protection for flawless look", "1680.00", "3", "https://picsum.photos/seed/foundation/400/200" },
                { "Eye Shadow Palette", "Professional 12-shade eye shadow palette with shimmer and matte finishes", "1320.00", "3", "https://picsum.photos/seed/eyeshadow/400/200" },
                { "Body Butter Cream", "Rich shea butter body cream for deep moisturizing and soft skin", "750.00", "4", "https://picsum.photos/seed/bodybutter/400/200" },
                { "Exfoliating Scrub", "Natural exfoliating body scrub with coffee and coconut oil", "680.00", "4", "https://picsum.photos/seed/scrub/400/200" },
                { "Gel Nail Polish Set", "Professional gel nail polish kit with 8 vibrant colors and UV lamp", "2200.00", "5", "https://picsum.photos/seed/nailpolish/400/200" },
                { "Rose Perfume", "Elegant rose-scented perfume with long-lasting fragrance notes", "2800.00", "6", "https://picsum.photos/seed/perfume/400/200" }
            };

            for (int i = 0; i < products.GetLength(0); i++)
            {
                DbHelper.ExecuteNonQuery(
                    "INSERT INTO Products (Name, Description, Price, CategoryId, ImageUrl) VALUES (@n, @d, @p, @c, @img)",
                    new SqlParameter("@n", products[i, 0]),
                    new SqlParameter("@d", products[i, 1]),
                    new SqlParameter("@p", decimal.Parse(products[i, 2])),
                    new SqlParameter("@c", int.Parse(products[i, 3])),
                    new SqlParameter("@img", products[i, 4]));
            }
        }
    }
}
