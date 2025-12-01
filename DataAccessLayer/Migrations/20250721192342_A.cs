using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class A : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Conversation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Image = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DishCategory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DishCategory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IngredientCategory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngredientCategory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Position",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    HourlyRate = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    RollbackRoute = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Position", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Shift",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shift", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Table",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModificationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Table", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dish",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Image = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DishCategoryId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModificationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dish", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dish_DishCategory_DishCategoryId",
                        column: x => x.DishCategoryId,
                        principalTable: "DishCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ingredient",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Image = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    UnitOfMeasure = table.Column<int>(type: "int", nullable: false),
                    ExpiryHours = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    IngredientCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredient", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ingredient_IngredientCategory_IngredientCategoryId",
                        column: x => x.IngredientCategoryId,
                        principalTable: "IngredientCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PositionPermission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PermittedRoute = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CanWrite = table.Column<bool>(type: "bit", nullable: false),
                    PositionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PositionPermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PositionPermission_Position_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Position",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Image = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    HireDate = table.Column<DateOnly>(type: "date", nullable: false),
                    UserStatus = table.Column<int>(type: "int", nullable: false),
                    PositionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_Position_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Position",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RecipeIngredient",
                columns: table => new
                {
                    DishId = table.Column<int>(type: "int", nullable: false),
                    IngredientId = table.Column<int>(type: "int", nullable: false),
                    IngredientQuantity = table.Column<decimal>(type: "numeric(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeIngredient", x => new { x.DishId, x.IngredientId });
                    table.ForeignKey(
                        name: "FK_RecipeIngredient_Dish_DishId",
                        column: x => x.DishId,
                        principalTable: "Dish",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecipeIngredient_Ingredient_IngredientId",
                        column: x => x.IngredientId,
                        principalTable: "Ingredient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Attendance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LogType = table.Column<int>(type: "int", nullable: false),
                    LogTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attendance_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Blog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Image = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlogType = table.Column<int>(type: "int", nullable: false),
                    PublicationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Blog_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Booking",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    BookingStatus = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TableId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Booking", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Booking_Table_TableId",
                        column: x => x.TableId,
                        principalTable: "Table",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Booking_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Import",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImportDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Import", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Import_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Message",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Content = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Images = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ConversationId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModificationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Message", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Message_Conversation_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Message_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notification_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OvertimeRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OverTimeDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OvertimeStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OvertimeRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OvertimeRequest_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payroll",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DateFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    DateTo = table.Column<DateOnly>(type: "date", nullable: false),
                    PayRollStatus = table.Column<int>(type: "int", nullable: false),
                    SalaryPerHour = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    TotalTax = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    OvertimeAmount = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    HoursOfWork = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payroll", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payroll_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkSchedule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ShiftId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkSchedule", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkSchedule_Shift_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "Shift",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkSchedule_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkScheduleTemplate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkScheduleDay = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ShiftId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkScheduleTemplate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkScheduleTemplate_Shift_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "Shift",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkScheduleTemplate_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BookingDetail",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    DishId = table.Column<int>(type: "int", nullable: false),
                    BookingDetailStatus = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingDetail", x => new { x.BookingId, x.DishId });
                    table.ForeignKey(
                        name: "FK_BookingDetail_Booking_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Booking",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingDetail_Dish_DishId",
                        column: x => x.DishId,
                        principalTable: "Dish",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ImportDetail",
                columns: table => new
                {
                    ImportId = table.Column<int>(type: "int", nullable: false),
                    IngredientId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportDetail", x => new { x.ImportId, x.IngredientId });
                    table.ForeignKey(
                        name: "FK_ImportDetail_Import_ImportId",
                        column: x => x.ImportId,
                        principalTable: "Import",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ImportDetail_Ingredient_IngredientId",
                        column: x => x.IngredientId,
                        principalTable: "Ingredient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserConversation",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ConversationId = table.Column<int>(type: "int", nullable: false),
                    IsLead = table.Column<bool>(type: "bit", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastMessageId = table.Column<int>(type: "int", nullable: true),
                    LastReadAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserConversation", x => new { x.UserId, x.ConversationId });
                    table.ForeignKey(
                        name: "FK_UserConversation_Conversation_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserConversation_Message_LastMessageId",
                        column: x => x.LastMessageId,
                        principalTable: "Message",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserConversation_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Allowance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AllowanceType = table.Column<int>(type: "int", nullable: false),
                    AllowanceAmount = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    PayrollId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Allowance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Allowance_Payroll_PayrollId",
                        column: x => x.PayrollId,
                        principalTable: "Payroll",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Deduction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeductionType = table.Column<int>(type: "int", nullable: false),
                    DeductionAmount = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    PayrollId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deduction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Deduction_Payroll_PayrollId",
                        column: x => x.PayrollId,
                        principalTable: "Payroll",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkScheduleAssignment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssignById = table.Column<int>(type: "int", nullable: true),
                    WorkScheduleId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkScheduleAssignment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkScheduleAssignment_User_AssignById",
                        column: x => x.AssignById,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WorkScheduleAssignment_WorkSchedule_WorkScheduleId",
                        column: x => x.WorkScheduleId,
                        principalTable: "WorkSchedule",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Conversation",
                columns: new[] { "Id", "Image", "Name" },
                values: new object[,]
                {
                    { 1, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", "Leader Group" },
                    { 2, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", "Waiters Group" },
                    { 3, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", "Marketings Group" },
                    { 4, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", "Chefs Group" }
                });

            migrationBuilder.InsertData(
                table: "DishCategory",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Main Dishes" },
                    { 2, "Vegetarian" },
                    { 3, "Appetizers" },
                    { 4, "Desserts" },
                    { 5, "Beverages" }
                });

            migrationBuilder.InsertData(
                table: "IngredientCategory",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Vegetables" },
                    { 2, "Meats" },
                    { 3, "Spices" },
                    { 4, "Seafood" },
                    { 5, "Condiments" }
                });

            migrationBuilder.InsertData(
                table: "Position",
                columns: new[] { "Id", "Description", "HourlyRate", "Name", "RollbackRoute" },
                values: new object[,]
                {
                    { 1, "All permission", 5.5m, "Manager", "/EmployeeManagement" },
                    { 2, "Waiter permission", 3.5m, "Waiter", "/BookingManagement" },
                    { 3, "Marketing permission", 4.5m, "Marketing", "/BlogManagement" },
                    { 4, "Chef permission", 4.5m, "Chef", "/BookingManagement" }
                });

            migrationBuilder.InsertData(
                table: "Shift",
                columns: new[] { "Id", "Description", "EndTime", "Name", "StartTime" },
                values: new object[,]
                {
                    { 1, "Standard morning working hours", new TimeOnly(14, 0, 0), "Morning Shift", new TimeOnly(6, 0, 0) },
                    { 2, "Standard afternoon working hours", new TimeOnly(22, 0, 0), "Afternoon Shift", new TimeOnly(14, 0, 0) },
                    { 3, "Late night working hours", new TimeOnly(6, 0, 0), "Night Shift", new TimeOnly(22, 0, 0) },
                    { 4, "Extended working hours for special events", new TimeOnly(20, 0, 0), "Full Day", new TimeOnly(8, 0, 0) }
                });

            migrationBuilder.InsertData(
                table: "Table",
                columns: new[] { "Id", "CreationDate", "DeletionDate", "IsDeleted", "ModificationDate", "Number" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 1 },
                    { 2, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 2 },
                    { 3, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 3 },
                    { 4, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 4 },
                    { 5, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 5 },
                    { 6, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 6 },
                    { 7, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 7 },
                    { 8, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 8 },
                    { 9, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 9 },
                    { 10, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 10 },
                    { 11, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 11 },
                    { 12, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 12 },
                    { 13, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 13 },
                    { 14, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 14 },
                    { 15, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 15 },
                    { 16, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 16 },
                    { 17, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 17 },
                    { 18, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 18 },
                    { 19, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 19 },
                    { 20, new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, 20 }
                });

            migrationBuilder.InsertData(
                table: "Dish",
                columns: new[] { "Id", "CreationDate", "DeletionDate", "Description", "DishCategoryId", "Image", "IsDeleted", "ModificationDate", "Name", "Price" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Delicious grilled chicken served with vegetables.", 1, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", false, null, "Grilled Chicken", 75m },
                    { 2, new DateTime(2024, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Vietnamese beef noodle soup.", 1, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", false, null, "Pho Bo", 80m },
                    { 3, new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Crispy spring rolls with vegetables and tofu.", 2, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", false, null, "Vegetarian Spring Rolls", 45m },
                    { 4, new DateTime(2024, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Vietnamese sandwich with pork and pickled vegetables.", 1, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", false, null, "Banh Mi", 60m },
                    { 5, new DateTime(2024, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Stir-fried tofu with mixed vegetables in soy sauce.", 2, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", false, null, "Tofu Stir-Fry", 50m }
                });

            migrationBuilder.InsertData(
                table: "Ingredient",
                columns: new[] { "Id", "Description", "ExpiryHours", "Image", "IngredientCategoryId", "Name", "Quantity", "UnitOfMeasure" },
                values: new object[,]
                {
                    { 1, "Fresh orange carrot, high in beta-carotene.", 72m, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", 1, "Carrot", 20m, 1 },
                    { 2, "Boneless chicken breast, suitable for grilling.", 48m, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", 2, "Chicken Breast", 15m, 1 },
                    { 3, "Ground black pepper for seasoning.", 720m, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", 3, "Black Pepper", 5m, 0 },
                    { 4, "Fresh medium-sized shrimp from local farms.", 36m, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", 4, "Shrimp", 10m, 1 },
                    { 5, "Traditional fermented soy sauce.", 720m, "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", 5, "Soy Sauce", 25m, 3 }
                });

            migrationBuilder.InsertData(
                table: "PositionPermission",
                columns: new[] { "Id", "CanWrite", "PermittedRoute", "PositionId" },
                values: new object[,]
                {
                    { 1, true, "/EmployeeManagement", 1 },
                    { 2, true, "/EmployeeAttendanceManagement", 1 },
                    { 3, true, "/EmployeeSalaryManagement", 1 },
                    { 4, true, "/PositionManagement", 1 },
                    { 5, true, "/WorkScheduleManagement", 1 },
                    { 6, true, "/IngredientManagement", 1 },
                    { 7, true, "/IngredientCategoryManagement", 1 },
                    { 8, true, "/ImportManagement", 1 },
                    { 9, true, "/DishManagement", 1 },
                    { 10, true, "/DishCategoryManagement", 1 }
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "Address", "Email", "Gender", "HireDate", "Image", "Name", "Password", "Phone", "PositionId", "UserStatus" },
                values: new object[,]
                {
                    { 1, "123 Main St, Can Tho", "manager@gmail.com", 1, new DateOnly(2020, 1, 15), "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", "Manager", "$2a$12$HGmWzPE6cKrB1RXcqy6W7u3bIEEj5DA7tDKvxVJD3YUOp3prn0yAm", "0912345678", 1, 0 },
                    { 2, "321 Hoa Binh, Can Tho", "waiter@gmail.com", 2, new DateOnly(2023, 7, 1), "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", "Waiter", "$2a$12$HGmWzPE6cKrB1RXcqy6W7u3bIEEj5DA7tDKvxVJD3YUOp3prn0yAm", "0934567890", 2, 0 },
                    { 3, "789 Nguyen Trai, Can Tho", "marketing@gmail.com", 1, new DateOnly(2022, 3, 10), "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", "Marketing", "$2a$12$HGmWzPE6cKrB1RXcqy6W7u3bIEEj5DA7tDKvxVJD3YUOp3prn0yAm", "0901234567", 3, 0 },
                    { 4, "456 Le Loi, Can Tho", "chef@gmail.com", 2, new DateOnly(2021, 5, 20), "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", "Chef", "$2a$12$HGmWzPE6cKrB1RXcqy6W7u3bIEEj5DA7tDKvxVJD3YUOp3prn0yAm", "0987654321", 4, 0 }
                });

            migrationBuilder.InsertData(
                table: "Attendance",
                columns: new[] { "Id", "LogTime", "LogType", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 1, 20, 8, 0, 0, 0, DateTimeKind.Unspecified), 0, 1 },
                    { 2, new DateTime(2023, 1, 20, 8, 10, 0, 0, DateTimeKind.Unspecified), 0, 2 },
                    { 3, new DateTime(2023, 1, 20, 8, 20, 0, 0, DateTimeKind.Unspecified), 1, 3 },
                    { 4, new DateTime(2023, 1, 20, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 4 }
                });

            migrationBuilder.InsertData(
                table: "Blog",
                columns: new[] { "Id", "BlogType", "Content", "Image", "PublicationDate", "Title", "UserId" },
                values: new object[,]
                {
                    { 1, 0, "<p>This is an <strong>introductory</strong> blog about C# programming. It includes syntax examples, tips, and resources.</p>", "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", new DateTime(2023, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Getting Started with C#", 3 },
                    { 2, 0, "<p><em>ASP.NET Core</em> is a powerful framework for building modern web apps. In this article, we cover routing, middleware, and dependency injection.</p>", "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", new DateTime(2023, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mastering ASP.NET Core", 3 },
                    { 3, 0, "<ul><li>Use AsNoTracking for read-only queries</li><li>Apply eager loading with .Include()</li><li>Keep DbContext short-lived</li></ul>", "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", new DateTime(2023, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Top 5 EF Core Tips", 3 },
                    { 4, 0, "<p>Learn how to use <strong>JWT authentication</strong> in ASP.NET Core Web APIs, including token creation and validation strategies.</p>", "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", new DateTime(2023, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Securing APIs with JWT", 3 },
                    { 5, 0, "<p>I started learning to code in 2020. Since then, I’ve built over 15 projects and contributed to open-source. Here's what I’ve learned.</p>", "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif", new DateTime(2023, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "My Developer Journey", 3 }
                });

            migrationBuilder.InsertData(
                table: "Booking",
                columns: new[] { "Id", "BookingStatus", "EndTime", "OrderDate", "StartTime", "TableId", "UserId" },
                values: new object[,]
                {
                    { 1, 0, new TimeOnly(21, 0, 0), new DateOnly(2024, 5, 1), new TimeOnly(20, 0, 0), 1, 1 },
                    { 2, 0, new TimeOnly(21, 0, 0), new DateOnly(2024, 5, 2), new TimeOnly(20, 0, 0), 2, 1 },
                    { 3, 0, new TimeOnly(21, 0, 0), new DateOnly(2024, 5, 3), new TimeOnly(20, 0, 0), 3, 1 },
                    { 4, 0, new TimeOnly(21, 0, 0), new DateOnly(2024, 5, 4), new TimeOnly(20, 0, 0), 4, 1 },
                    { 5, 0, new TimeOnly(21, 0, 0), new DateOnly(2024, 5, 5), new TimeOnly(20, 0, 0), 5, 1 }
                });

            migrationBuilder.InsertData(
                table: "Import",
                columns: new[] { "Id", "ImportDate", "Note", "SupplierName", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "First batch of fresh produce.", "FreshFarm Co.", 1 },
                    { 2, new DateTime(2024, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chicken and shrimp delivery.", "MeatMaster Ltd.", 2 },
                    { 3, new DateTime(2024, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Seasoning ingredients.", "SpiceWorks", 1 }
                });

            migrationBuilder.InsertData(
                table: "OvertimeRequest",
                columns: new[] { "Id", "EndTime", "OverTimeDate", "OvertimeStatus", "Reason", "StartTime", "UserId" },
                values: new object[,]
                {
                    { 1, new TimeOnly(22, 0, 0), new DateOnly(2024, 6, 15), 1, "Complete urgent project deadline", new TimeOnly(18, 0, 0), 1 },
                    { 2, new TimeOnly(21, 0, 0), new DateOnly(2024, 6, 15), 0, "Handle customer service emergency", new TimeOnly(19, 0, 0), 2 },
                    { 3, new TimeOnly(20, 30, 0), new DateOnly(2024, 6, 15), 2, "Marketing campaign preparation", new TimeOnly(17, 30, 0), 3 },
                    { 4, new TimeOnly(23, 0, 0), new DateOnly(2024, 6, 15), 1, "Special event catering preparation", new TimeOnly(20, 0, 0), 4 }
                });

            migrationBuilder.InsertData(
                table: "Payroll",
                columns: new[] { "Id", "CreatedAt", "DateFrom", "DateTo", "HoursOfWork", "OvertimeAmount", "PayRollStatus", "RefNumber", "SalaryPerHour", "TotalTax", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30), 160m, 0m, 0, "PR-20240501", 15.5m, 0m, 1 },
                    { 2, new DateTime(2024, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30), 150m, 0m, 0, "PR-20240502", 20m, 0m, 2 },
                    { 3, new DateTime(2024, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30), 140m, 0m, 0, "PR-20240503", 18.75m, 0m, 3 },
                    { 4, new DateTime(2024, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30), 170m, 0m, 0, "PR-20240504", 22m, 0m, 4 }
                });

            migrationBuilder.InsertData(
                table: "RecipeIngredient",
                columns: new[] { "DishId", "IngredientId", "IngredientQuantity" },
                values: new object[,]
                {
                    { 1, 1, 0.5m },
                    { 1, 3, 2m },
                    { 1, 5, 0.05m },
                    { 2, 2, 1m },
                    { 2, 3, 3m },
                    { 2, 5, 0.1m },
                    { 3, 3, 2m },
                    { 3, 4, 0.8m },
                    { 3, 5, 0.05m },
                    { 4, 1, 0.3m },
                    { 4, 3, 1.5m },
                    { 5, 3, 2.5m },
                    { 5, 4, 0.6m },
                    { 5, 5, 0.07m }
                });

            migrationBuilder.InsertData(
                table: "UserConversation",
                columns: new[] { "ConversationId", "UserId", "IsLead", "JoinedAt", "LastMessageId", "LastReadAt" },
                values: new object[,]
                {
                    { 1, 1, true, new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 1, 2, false, new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 2, 2, true, new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 1, 3, false, new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 3, 3, true, new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 1, 4, false, new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 4, 4, true, new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null }
                });

            migrationBuilder.InsertData(
                table: "WorkSchedule",
                columns: new[] { "Id", "CreatedAt", "ShiftId", "UserId", "WorkDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, new DateOnly(2023, 6, 1) },
                    { 2, new DateTime(2023, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, new DateOnly(2023, 6, 1) },
                    { 3, new DateTime(2023, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, new DateOnly(2023, 6, 1) },
                    { 4, new DateTime(2023, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, new DateOnly(2023, 6, 2) }
                });

            migrationBuilder.InsertData(
                table: "WorkScheduleAssignment",
                columns: new[] { "Id", "AssignById", "CreatedAt", "WorkScheduleId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 2, 2, new DateTime(2024, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 3, 3, new DateTime(2024, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 4, 4, new DateTime(2024, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "Allowance",
                columns: new[] { "Id", "AllowanceAmount", "AllowanceType", "PayrollId" },
                values: new object[,]
                {
                    { 1, 200m, 0, 1 },
                    { 2, 150m, 0, 2 },
                    { 3, 100m, 0, 3 },
                    { 4, 250m, 0, 4 }
                });

            migrationBuilder.InsertData(
                table: "BookingDetail",
                columns: new[] { "BookingId", "DishId", "BookingDetailStatus", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 2, 50m },
                    { 2, 2, 1, 1, 80m },
                    { 3, 3, 1, 3, 40m },
                    { 4, 4, 1, 1, 65m },
                    { 5, 5, 1, 2, 50m }
                });

            migrationBuilder.InsertData(
                table: "Deduction",
                columns: new[] { "Id", "DeductionAmount", "DeductionType", "PayrollId" },
                values: new object[,]
                {
                    { 1, 50m, 0, 1 },
                    { 2, 30m, 0, 2 },
                    { 3, 20m, 0, 3 },
                    { 4, 40m, 0, 4 }
                });

            migrationBuilder.InsertData(
                table: "ImportDetail",
                columns: new[] { "ImportId", "IngredientId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 10m, 1.5m },
                    { 1, 5, 5m, 2m },
                    { 2, 2, 8m, 4.5m },
                    { 2, 4, 6m, 6m },
                    { 3, 3, 2m, 3.75m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Allowance_PayrollId",
                table: "Allowance",
                column: "PayrollId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_UserId",
                table: "Attendance",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Blog_UserId",
                table: "Blog",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_TableId",
                table: "Booking",
                column: "TableId");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_UserId",
                table: "Booking",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingDetail_DishId",
                table: "BookingDetail",
                column: "DishId");

            migrationBuilder.CreateIndex(
                name: "IX_Deduction_PayrollId",
                table: "Deduction",
                column: "PayrollId");

            migrationBuilder.CreateIndex(
                name: "IX_Dish_DishCategoryId",
                table: "Dish",
                column: "DishCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Import_UserId",
                table: "Import",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ImportDetail_IngredientId",
                table: "ImportDetail",
                column: "IngredientId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingredient_IngredientCategoryId",
                table: "Ingredient",
                column: "IngredientCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Message_ConversationId",
                table: "Message",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_Message_UserId",
                table: "Message",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_UserId",
                table: "Notification",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeRequest_UserId",
                table: "OvertimeRequest",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payroll_RefNumber",
                table: "Payroll",
                column: "RefNumber",
                unique: true,
                filter: "[RefNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Payroll_UserId",
                table: "Payroll",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Position_Name",
                table: "Position",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PositionPermission_PositionId",
                table: "PositionPermission",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredient_IngredientId",
                table: "RecipeIngredient",
                column: "IngredientId");

            migrationBuilder.CreateIndex(
                name: "IX_Table_Number",
                table: "Table",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_Email_Phone",
                table: "User",
                columns: new[] { "Email", "Phone" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_PositionId",
                table: "User",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserConversation_ConversationId",
                table: "UserConversation",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserConversation_LastMessageId",
                table: "UserConversation",
                column: "LastMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkSchedule_ShiftId",
                table: "WorkSchedule",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkSchedule_UserId",
                table: "WorkSchedule",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkScheduleAssignment_AssignById",
                table: "WorkScheduleAssignment",
                column: "AssignById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkScheduleAssignment_WorkScheduleId",
                table: "WorkScheduleAssignment",
                column: "WorkScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkScheduleTemplate_ShiftId",
                table: "WorkScheduleTemplate",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkScheduleTemplate_UserId",
                table: "WorkScheduleTemplate",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Allowance");

            migrationBuilder.DropTable(
                name: "Attendance");

            migrationBuilder.DropTable(
                name: "Blog");

            migrationBuilder.DropTable(
                name: "BookingDetail");

            migrationBuilder.DropTable(
                name: "Deduction");

            migrationBuilder.DropTable(
                name: "ImportDetail");

            migrationBuilder.DropTable(
                name: "Notification");

            migrationBuilder.DropTable(
                name: "OvertimeRequest");

            migrationBuilder.DropTable(
                name: "PositionPermission");

            migrationBuilder.DropTable(
                name: "RecipeIngredient");

            migrationBuilder.DropTable(
                name: "UserConversation");

            migrationBuilder.DropTable(
                name: "WorkScheduleAssignment");

            migrationBuilder.DropTable(
                name: "WorkScheduleTemplate");

            migrationBuilder.DropTable(
                name: "Booking");

            migrationBuilder.DropTable(
                name: "Payroll");

            migrationBuilder.DropTable(
                name: "Import");

            migrationBuilder.DropTable(
                name: "Dish");

            migrationBuilder.DropTable(
                name: "Ingredient");

            migrationBuilder.DropTable(
                name: "Message");

            migrationBuilder.DropTable(
                name: "WorkSchedule");

            migrationBuilder.DropTable(
                name: "Table");

            migrationBuilder.DropTable(
                name: "DishCategory");

            migrationBuilder.DropTable(
                name: "IngredientCategory");

            migrationBuilder.DropTable(
                name: "Conversation");

            migrationBuilder.DropTable(
                name: "Shift");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Position");
        }
    }
}
