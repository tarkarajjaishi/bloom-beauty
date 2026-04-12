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

                // Update category images from picsum to proper beauty images
                string updateImages = @"
                    UPDATE Categories SET ImageUrl='https://images.pexels.com/photos/3735619/pexels-photo-3735619.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Skincare' AND ImageUrl LIKE '%picsum%';
                    UPDATE Categories SET ImageUrl='https://images.pexels.com/photos/7428102/pexels-photo-7428102.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Haircare' AND ImageUrl LIKE '%picsum%';
                    UPDATE Categories SET ImageUrl='https://images.pexels.com/photos/3018845/pexels-photo-3018845.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Makeup' AND ImageUrl LIKE '%picsum%';
                    UPDATE Categories SET ImageUrl='https://images.pexels.com/photos/5240623/pexels-photo-5240623.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Body Care' AND ImageUrl LIKE '%picsum%';
                    UPDATE Categories SET ImageUrl='https://images.pexels.com/photos/29228985/pexels-photo-29228985.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Nail Care' AND ImageUrl LIKE '%picsum%';
                    UPDATE Categories SET ImageUrl='https://images.pexels.com/photos/965989/pexels-photo-965989.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Fragrance' AND ImageUrl LIKE '%picsum%';

                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/29675497/pexels-photo-29675497.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Vitamin C Serum' AND ImageUrl LIKE '%picsum%';
                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/34939747/pexels-photo-34939747.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Hydrating Moisturizer' AND ImageUrl LIKE '%picsum%';
                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/29044029/pexels-photo-29044029.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Gentle Cleanser' AND ImageUrl LIKE '%picsum%';
                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/4841353/pexels-photo-4841353.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Argan Oil Shampoo' AND ImageUrl LIKE '%picsum%';
                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/17545641/pexels-photo-17545641.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Hair Repair Mask' AND ImageUrl LIKE '%picsum%';
                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/234220/pexels-photo-234220.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Matte Lipstick Set' AND ImageUrl LIKE '%picsum%';
                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/1830447/pexels-photo-1830447.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Foundation SPF 30' AND ImageUrl LIKE '%picsum%';
                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/1339340/pexels-photo-1339340.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Eye Shadow Palette' AND ImageUrl LIKE '%picsum%';
                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/11935638/pexels-photo-11935638.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Body Butter Cream' AND ImageUrl LIKE '%picsum%';
                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/34939732/pexels-photo-34939732.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Exfoliating Scrub' AND ImageUrl LIKE '%picsum%';
                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/3609620/pexels-photo-3609620.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Gel Nail Polish Set' AND ImageUrl LIKE '%picsum%';
                    UPDATE Products SET ImageUrl='https://images.pexels.com/photos/3989394/pexels-photo-3989394.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop' WHERE Name='Rose Perfume' AND ImageUrl LIKE '%picsum%';
                ";
                DbHelper.ExecuteNonQuery(updateImages);

                // Rename order statuses to match assignment requirements
                string updateStatuses = @"
                    UPDATE Orders SET Status='Delivery' WHERE Status='Shipped';
                    UPDATE Orders SET Status='Cancel' WHERE Status='Cancelled';
                ";
                DbHelper.ExecuteNonQuery(updateStatuses);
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
                "https://images.pexels.com/photos/3735619/pexels-photo-3735619.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop",
                "https://images.pexels.com/photos/7428102/pexels-photo-7428102.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop",
                "https://images.pexels.com/photos/3018845/pexels-photo-3018845.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop",
                "https://images.pexels.com/photos/5240623/pexels-photo-5240623.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop",
                "https://images.pexels.com/photos/29228985/pexels-photo-29228985.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop",
                "https://images.pexels.com/photos/965989/pexels-photo-965989.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop"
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
                { "Vitamin C Serum", "Brightening vitamin C serum with hyaluronic acid for radiant skin", "1250.00", "1", "https://images.pexels.com/photos/29675497/pexels-photo-29675497.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" },
                { "Hydrating Moisturizer", "Deep hydrating moisturizer with natural ingredients for all skin types", "890.00", "1", "https://images.pexels.com/photos/34939747/pexels-photo-34939747.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" },
                { "Gentle Cleanser", "Mild foaming cleanser that removes impurities without stripping moisture", "650.00", "1", "https://images.pexels.com/photos/29044029/pexels-photo-29044029.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" },
                { "Argan Oil Shampoo", "Nourishing shampoo enriched with argan oil for smooth silky hair", "780.00", "2", "https://images.pexels.com/photos/4841353/pexels-photo-4841353.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" },
                { "Hair Repair Mask", "Intensive repair mask for damaged and color-treated hair", "1100.00", "2", "https://images.pexels.com/photos/17545641/pexels-photo-17545641.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" },
                { "Matte Lipstick Set", "Long-lasting matte lipstick collection in six stunning shades", "1450.00", "3", "https://images.pexels.com/photos/234220/pexels-photo-234220.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" },
                { "Foundation SPF 30", "Full coverage foundation with sun protection for flawless look", "1680.00", "3", "https://images.pexels.com/photos/1830447/pexels-photo-1830447.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" },
                { "Eye Shadow Palette", "Professional 12-shade eye shadow palette with shimmer and matte finishes", "1320.00", "3", "https://images.pexels.com/photos/1339340/pexels-photo-1339340.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" },
                { "Body Butter Cream", "Rich shea butter body cream for deep moisturizing and soft skin", "750.00", "4", "https://images.pexels.com/photos/11935638/pexels-photo-11935638.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" },
                { "Exfoliating Scrub", "Natural exfoliating body scrub with coffee and coconut oil", "680.00", "4", "https://images.pexels.com/photos/34939732/pexels-photo-34939732.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" },
                { "Gel Nail Polish Set", "Professional gel nail polish kit with 8 vibrant colors and UV lamp", "2200.00", "5", "https://images.pexels.com/photos/3609620/pexels-photo-3609620.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" },
                { "Rose Perfume", "Elegant rose-scented perfume with long-lasting fragrance notes", "2800.00", "6", "https://images.pexels.com/photos/3989394/pexels-photo-3989394.jpeg?auto=compress&cs=tinysrgb&w=600&h=400&fit=crop" }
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
