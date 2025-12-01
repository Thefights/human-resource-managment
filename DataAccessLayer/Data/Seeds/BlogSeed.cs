using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class BlogSeed
    {
        public static DataBuilder GenerateBlogSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Blog>()
            {
                new Blog
                {
                    Id = 1,
                    Title = "Getting Started with C#",
                    Content = "<p>This is an <strong>introductory</strong> blog about C# programming. It includes syntax examples, tips, and resources.</p>",
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    UserId = 3,
                    PublicationDate = new DateTime(2023, 06, 25),
                },
                new Blog
                {
                    Id = 2,
                    Title = "Mastering ASP.NET Core",
                    Content = "<p><em>ASP.NET Core</em> is a powerful framework for building modern web apps. In this article, we cover routing, middleware, and dependency injection.</p>",
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    UserId = 3,
                    PublicationDate = new DateTime(2023, 07, 01),
                },
                new Blog
                {
                    Id = 3,
                    Title = "Top 5 EF Core Tips",
                    Content = "<ul>" +
                              "<li>Use AsNoTracking for read-only queries</li>" +
                              "<li>Apply eager loading with .Include()</li>" +
                              "<li>Keep DbContext short-lived</li>" +
                              "</ul>",
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    UserId = 3,
                    PublicationDate = new DateTime(2023, 07, 10),
                },
                new Blog
                {
                    Id = 4,
                    Title = "Securing APIs with JWT",
                    Content = "<p>Learn how to use <strong>JWT authentication</strong> in ASP.NET Core Web APIs, including token creation and validation strategies.</p>",
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    UserId = 3,
                    PublicationDate = new DateTime(2023, 07, 15),
                },
                new Blog
                {
                    Id = 5,
                    Title = "My Developer Journey",
                    Content = "<p>I started learning to code in 2020. Since then, I’ve built over 15 projects and contributed to open-source. Here's what I’ve learned.</p>",
                    Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif",
                    UserId = 3,
                    PublicationDate = new DateTime(2023, 07, 20),
                }
            };

            return entityBuilder.HasData(entities);
        }
    }
}
