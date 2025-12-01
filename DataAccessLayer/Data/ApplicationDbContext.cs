using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Data.Seeds;
using DataAccessLayer.Models;
using DataAccessLayer.Models.Bookings;
using DataAccessLayer.Models.Chats;
using DataAccessLayer.Models.Dishes;
using DataAccessLayer.Models.Ingredients;
using DataAccessLayer.Models.UserAttendances;
using DataAccessLayer.Models.Users;
using DataAccessLayer.Models.UserSalaries;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAccessLayer.Data
{
    public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Allowance> Allowance { get; set; }
        public DbSet<Attendance> Attendance { get; set; }
        public DbSet<Blog> Blog { get; set; }
        public DbSet<Booking> Booking { get; set; }
        public DbSet<BookingDetail> BookingDetail { get; set; }
        public DbSet<Conversation> Conversation { get; set; }
        public DbSet<Deduction> Deduction { get; set; }
        public DbSet<Dish> Dish { get; set; }
        public DbSet<DishCategory> DishCategory { get; set; }
        public DbSet<Import> Import { get; set; }
        public DbSet<ImportDetail> ImportDetail { get; set; }
        public DbSet<Ingredient> Ingredient { get; set; }
        public DbSet<IngredientCategory> IngredientCategory { get; set; }
        public DbSet<Message> Message { get; set; }
        public DbSet<Notification> Notification { get; set; }
        public DbSet<Payroll> Payroll { get; set; }
        public DbSet<Position> Position { get; set; }
        public DbSet<PositionPermission> PositionPermission { get; set; }
        public DbSet<RecipeIngredient> RecipeIngredient { get; set; }
        public DbSet<Table> Table { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<UserConversation> UserConversation { get; set; }
        public DbSet<WorkSchedule> WorkSchedule { get; set; }
        public DbSet<OvertimeRequest> OvertimeRequest { get; set; }
        public DbSet<Shift> Shift { get; set; }
        public DbSet<WorkScheduleAssignment> WorkScheduleAssignment { get; set; }
        public DbSet<WorkScheduleTemplate> WorkScheduleTemplate { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(AuditableEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = Expression.Parameter(entityType.ClrType, "e");
                    var prop = Expression.Property(parameter, nameof(AuditableEntity.IsDeleted));
                    var condition = Expression.Equal(prop, Expression.Constant(false));
                    var lambda = Expression.Lambda(condition, parameter);

                    // Lambda for (e => !e.IsDeleted)
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
                }
            }

            modelBuilder.Entity<Position>().GeneratePositionSeed();
            modelBuilder.Entity<PositionPermission>().GeneratePositionPermissionSeed();
            modelBuilder.Entity<User>().GenerateUserSeed();
            modelBuilder.Entity<Table>().GenerateTableSeed();
            modelBuilder.Entity<Booking>().GenerateBookingSeed();
            modelBuilder.Entity<BookingDetail>().GenerateBookingDetailSeed();
            modelBuilder.Entity<DishCategory>().GenerateDishCategorySeed();
            modelBuilder.Entity<Dish>().GenerateDishSeed();
            modelBuilder.Entity<IngredientCategory>().GenerateIngredientCategorySeed();
            modelBuilder.Entity<Ingredient>().GenerateIngredientSeed();
            modelBuilder.Entity<RecipeIngredient>().GenerateRecipeIngredientSeed();
            modelBuilder.Entity<Import>().GenerateImportSeed();
            modelBuilder.Entity<ImportDetail>().GenerateImportDetailSeed();
            modelBuilder.Entity<Blog>().GenerateBlogSeed();
            modelBuilder.Entity<WorkSchedule>().GenerateWorkScheduleSeed();
            modelBuilder.Entity<Attendance>().GenerateAttendanceSeed();
            modelBuilder.Entity<Payroll>().GeneratePayrollSeed();
            modelBuilder.Entity<Deduction>().GenerateDeductionSeed();
            modelBuilder.Entity<Allowance>().GenerateAllowanceSeed();
            modelBuilder.Entity<Conversation>().GenerateConversationSeed();
            modelBuilder.Entity<UserConversation>().GenerateUserConversationSeed();
            modelBuilder.Entity<OvertimeRequest>().GenerateOvertimeRequestSeed();
            modelBuilder.Entity<Shift>().GenerateShiftSeed();
            modelBuilder.Entity<WorkScheduleAssignment>().GenerateWorkScheduleAssignmentSeed();
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            configurationBuilder.Properties<double>().HaveColumnType("numeric(10, 2)");
        }
    }
}
