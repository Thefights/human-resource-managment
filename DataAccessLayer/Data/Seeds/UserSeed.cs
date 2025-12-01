using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Users;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class UserSeed
    {
        public static DataBuilder GenerateUserSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<User>
            {
                //All password are hashed with the same password "Admin@1234"
                new User
                {
                    Id = 1,
                    Image="https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    Name = "Manager",
                    Email = "manager@gmail.com",
                    Password = "$2y$12$d7UDldOjSSP2W1ckNsyCMuqpp7Uh/nmiMkBcqAK9hjQIOCquZCJFe",
                    Phone = "0912345678",
                    Gender = GenderEnum.Male,
                    Address = "123 Main St, Can Tho",
                    HireDate = new DateOnly(2020, 01, 15),
                    PositionId = 1,
                },
                new User
                {
                    Id = 2,
                    Image="https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    Name = "Waiter",
                    Email = "waiter@gmail.com",
                    Password = "$2y$12$d7UDldOjSSP2W1ckNsyCMuqpp7Uh/nmiMkBcqAK9hjQIOCquZCJFe",
                    Phone = "0934567890",
                    Gender = GenderEnum.Female,
                    Address = "321 Hoa Binh, Can Tho",
                    HireDate = new DateOnly(2023, 07, 01),
                    PositionId = 2,
                },
                new User
                {
                    Id = 3,
                    Image="https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    Name = "Marketing",
                    Email = "marketing@gmail.com",
                    Password = "$2y$12$d7UDldOjSSP2W1ckNsyCMuqpp7Uh/nmiMkBcqAK9hjQIOCquZCJFe",
                    Phone = "0901234567",
                    Gender = GenderEnum.Male,
                    Address = "789 Nguyen Trai, Can Tho",
                    HireDate = new DateOnly(2022, 03, 10),
                    PositionId = 3,
                },
                new User
                {
                    Id = 4,
                    Image="https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    Name = "Chef",
                    Email = "chef@gmail.com",
                    Password = "$2y$12$d7UDldOjSSP2W1ckNsyCMuqpp7Uh/nmiMkBcqAK9hjQIOCquZCJFe",
                    Phone = "0987654321",
                    Gender = GenderEnum.Female,
                    Address = "456 Le Loi, Can Tho",
                    HireDate = new DateOnly(2021, 05, 20),
                    PositionId = 4,
                },
            };

            return entityBuilder.HasData(entities);
        }
    }
}
