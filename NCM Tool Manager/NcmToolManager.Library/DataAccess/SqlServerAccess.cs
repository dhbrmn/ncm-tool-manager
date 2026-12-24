using Dapper;
using Microsoft.Data.SqlClient;
using NcmToolManager.Library.Models;
using NcmToolManager.Library.Functions;
using System;

namespace NcmToolManager.Library.DataAccess
{
    public class SqlServerAccess : IDataAccess
    {
        public static void NewSalesPerson(SalesPersonModel newSalesPerson, SellerModel designatedSeller)
        {
            using (var connection = new SqlConnection(GlobalConfig.SqlCnnString()))
            {
                var input = new DynamicParameters();
                input.Add("@Name", newSalesPerson.Name);
                input.Add("@LastName", newSalesPerson.LastName);
                input.Add("@Email", newSalesPerson.Email);
                input.Add("@Phone", newSalesPerson.Phone);
                input.Add("@SellerId", designatedSeller.Id);

                newSalesPerson.Id = connection.QuerySingle<int>("INSERT INTO SalesPeople (Name, LastName, Email, Phone, SellerId) OUTPUT INSERTED.Id VALUES (@Name, @LastName, @Email, @Phone, @SellerId);", input);
                newSalesPerson.SellerId = designatedSeller.Id;
            }
        }

        public static void NewSeller(SellerModel newSeller)
        {
            using (var connection = new SqlConnection(GlobalConfig.SqlCnnString()))
            {
                var input = new DynamicParameters();
                input.Add("@Name", newSeller.Name);
                input.Add("@Address", newSeller.Address);
                input.Add("@City", newSeller.City);
                input.Add("@PostalCode", newSeller.PostalCode);
                input.Add("@Country", newSeller.Country);

                newSeller.Id = connection.QuerySingle<int>("INSERT INTO Sellers (Name, Address, City, PostalCode, Country) OUTPUT INSERTED.Id VALUES (@Name, @Address, @City, @PostalCode, @Country);", input);
            }
        }

        public static void NewManufacturer(ManufacturerModel newManufacturer)
        {
            using (var connection = new SqlConnection(GlobalConfig.SqlCnnString()))
            {
                var input = new DynamicParameters();
                input.Add("@Name", newManufacturer.Name);

                newManufacturer.Id = connection.QuerySingle<int>("INSERT INTO Manufacturers (Name) OUTPUT INSERTED.Id VALUES (@Name);", input);
            }
        }

        public static void NewTool(ToolModel newTool)
        {
            using (var connection = new SqlConnection(GlobalConfig.SqlCnnString()))
            {
                var input = new DynamicParameters();
                input.Add("@Name", newTool.Name);
                input.Add("@Description", newTool.Description);
                input.Add("@ManufacturerId", newTool.ManufacturerId);

                newTool.Id = connection.QuerySingle<int>("INSERT INTO Tools (Name, Description, ManufacturerId) OUTPUT INSERTED.Id VALUES (@Name, @Description, @ManufacturerId);", input);
            }
        }

        public static void NewSerial(SerialModel newSerial)
        {
            using (var connection = new SqlConnection(GlobalConfig.SqlCnnString()))
            {
                var input = new DynamicParameters();
                input.Add("@SerialNumber", newSerial.SerialNumber);
                input.Add("@ToolId", newSerial.ToolId);
                input.Add("@UserId", newSerial.UserId);

                newSerial.Id = connection.QuerySingle<int>("INSERT INTO Serials (SerialNumber, ToolId, UserId) OUTPUT INSERTED.Id VALUES (@SerialNumber, @ToolId, @UserId);", input);
            }
        }

        public static void NewUser(UserModel newUser)
        {
            using (var connection = new SqlConnection(GlobalConfig.SqlCnnString()))
            {
                var input = new DynamicParameters();
                input.Add("@Name", newUser.Name);
                input.Add("@LastName", newUser.LastName);
                input.Add("@LoginId", newUser.LoginId);

                newUser.Id = connection.QuerySingle<int>("INSERT INTO Users (Name, LastName, LoginId) OUTPUT INSERTED.Id VALUES (@Name, @LastName, @LoginId);", input);
            }
        }

        public static void NewLogin(LoginModel newLogin)
        {
            using (var connection = new SqlConnection(GlobalConfig.SqlCnnString()))
            {
                var input = new DynamicParameters();
                input.Add("@UserName", newLogin.UserName);
                input.Add("@Password", newLogin.Password);
                input.Add("@Salt", newLogin.Salt);
                input.Add("@Role", newLogin.Role);

                newLogin.Id = connection.QuerySingle<int>("INSERT INTO Logins (UserName, Password, Salt, Role) OUTPUT INSERTED.Id VALUES (@UserName, @Password, @Salt, @Role);", input);
            }
        }

        /// <summary>
        /// Returns the user linked to the login with the given username, or null if there is none.
        /// </summary>
        public static UserModel? ReadUserByUsername( string? username )
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            var input = new DynamicParameters();
            input.Add("@UserName", username);
            using (var connection = new SqlConnection(GlobalConfig.SqlCnnString()))
            {
                return connection.QuerySingleOrDefault<UserModel>("SELECT u.* FROM Users u INNER JOIN Logins l ON u.LoginId = l.Id WHERE l.UserName = @UserName;", input);
            }
        }

        /// <summary>
        /// Returns the login with the given username, or null if there is none.
        /// </summary>
        public static LoginModel? ReadLoginFromDb( LoginModel credentials )
        {
            if (string.IsNullOrWhiteSpace(credentials.UserName))
            {
                throw new ArgumentException("No username to search the database with.", nameof(credentials));
            }

            var input = new DynamicParameters();
            input.Add("@UserName", credentials.UserName);
            using (var connection = new SqlConnection(GlobalConfig.SqlCnnString()))
            {
                return connection.QuerySingleOrDefault<LoginModel>("SELECT * FROM Logins WHERE UserName = @UserName;", input);
            }
        }

        public static void CreateDb()
        {

            //Creates the Database
            string sqlCreateDb = "DROP DATABASE IF EXISTS [NcmToolManagerDb]; CREATE DATABASE [NcmToolManagerDb]";
            using (var connection = new SqlConnection(GlobalConfig.InitialSqlCnnString()))
            {
                connection.Execute(sqlCreateDb);
            }

            using (var connection = new SqlConnection(GlobalConfig.SqlCnnString()))
            {
                //Creates table Logins
                connection.Execute("CREATE TABLE Logins ( Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY, UserName NVARCHAR(50) UNIQUE NOT NULL, Password NVARCHAR(50) NOT NULL, Salt NVARCHAR(50) NOT NULL, Role INT NOT NULL);");

                //Creates table Users
                connection.Execute("CREATE TABLE Users ( Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY, Name NVARCHAR(50) NOT NULL, LastName NVARCHAR(50) NOT NULL, LoginId INT, FOREIGN KEY (LoginId) REFERENCES Logins (Id));");

                //Creates table Manufacturers
                connection.Execute("CREATE TABLE Manufacturers ( Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY, Name NVARCHAR(50) NOT NULL);");

                //Creates table Sellers
                connection.Execute("CREATE TABLE Sellers (Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY, Name NVARCHAR(50) NOT NULL, Address NVARCHAR(50), City NVARCHAR(50), PostalCode NVARCHAR(50), Country NVARCHAR(50));");

                //Creates table SalesPeople
                connection.Execute("CREATE TABLE SalesPeople (Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY, Name NVARCHAR(50) NOT NULL, LastName NVARCHAR(50) NOT NULL, Email NVARCHAR(50), Phone NVARCHAR(50), SellerId INT NOT NULL, FOREIGN KEY (SellerId) REFERENCES Sellers (Id));");

                //Creates table SellManuLink
                connection.Execute("CREATE TABLE SellManuLink (Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY, SellerId INT NOT NULL, ManufacturerId INT NOT NULL, FOREIGN KEY (SellerId) REFERENCES Sellers (Id), FOREIGN KEY (ManufacturerId) REFERENCES Manufacturers (Id));");

                //Creates table Tools
                connection.Execute("CREATE TABLE Tools (Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY, Name NVARCHAR(50) NOT NULL, Description NVARCHAR(255), ManufacturerId INT, FOREIGN KEY (ManufacturerId) REFERENCES Manufacturers (Id));");

                //Creates table Serials
                connection.Execute("CREATE TABLE Serials (Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY, SerialNumber NVARCHAR(50) UNIQUE NOT NULL, ToolId INT NOT NULL, UserId INT, FOREIGN KEY (ToolId) REFERENCES Tools (Id), FOREIGN KEY (UserId) REFERENCES Users (Id));");
            }

            //Creates a default admin login for first run and links it to an admin user
            PasswordModel password = PasswordHandling.EncryptPassword("admin");
            LoginModel adminLogin = new LoginModel("admin", password.Password, password.Salt, 0);
            NewLogin(adminLogin);

            UserModel adminUser = new UserModel("Administrator", "Administrator") { LoginId = adminLogin.Id };
            NewUser(adminUser);
        }
    }
}
