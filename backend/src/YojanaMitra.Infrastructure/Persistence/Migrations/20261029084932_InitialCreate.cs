using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace YojanaMitra.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Details = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Districts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LgdCode = table.Column<int>(type: "int", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameMr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NameMr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NameHi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    HowToGetEn = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    HowToGetMr = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    HowToGetHi = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    HelpUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FactDefinitions",
                columns: table => new
                {
                    Key = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    DataType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    QuestionEn = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    QuestionMr = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    QuestionHi = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    WizardStep = table.Column<int>(type: "int", nullable: false),
                    OptionsJson = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FactDefinitions", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Mobile = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PreferredLanguage = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    FailedLoginCount = table.Column<int>(type: "int", nullable: false),
                    LockoutEndUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Talukas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LgdCode = table.Column<int>(type: "int", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameMr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Talukas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Talukas_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TokenHash = table.Column<string>(type: "varchar(128)", unicode: false, maxLength: 128, nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReplacedByTokenHash = table.Column<string>(type: "varchar(128)", unicode: false, maxLength: 128, nullable: true),
                    CreatedByIp = table.Column<string>(type: "varchar(45)", unicode: false, maxLength: 45, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Schemes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameMr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameHi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Level = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    BenefitEn = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    BenefitMr = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    BenefitHi = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    OfficialUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SourceUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LastVerifiedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    LastVerifiedByUserId = table.Column<int>(type: "int", nullable: true),
                    NeedsVerification = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schemes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Schemes_Users_LastVerifiedByUserId",
                        column: x => x.LastVerifiedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Villages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LgdCode = table.Column<int>(type: "int", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameMr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TalukaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Villages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Villages_Talukas_TalukaId",
                        column: x => x.TalukaId,
                        principalTable: "Talukas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EligibilityRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchemeId = table.Column<int>(type: "int", nullable: false),
                    FactKey = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    Operator = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RuleType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReasonEn = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ReasonMr = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ReasonHi = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EligibilityRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EligibilityRules_FactDefinitions_FactKey",
                        column: x => x.FactKey,
                        principalTable: "FactDefinitions",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EligibilityRules_Schemes_SchemeId",
                        column: x => x.SchemeId,
                        principalTable: "Schemes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SchemeDocuments",
                columns: table => new
                {
                    SchemeId = table.Column<int>(type: "int", nullable: false),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchemeDocuments", x => new { x.SchemeId, x.DocumentTypeId });
                    table.ForeignKey(
                        name: "FK_SchemeDocuments_DocumentTypes_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "DocumentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchemeDocuments_Schemes_SchemeId",
                        column: x => x.SchemeId,
                        principalTable: "Schemes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Households",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VillageId = table.Column<int>(type: "int", nullable: false),
                    YojanaPatraNo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    RationCardType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    HouseType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CookingFuel = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    HasLpgConnection = table.Column<bool>(type: "bit", nullable: false),
                    AnnualIncomeRupees = table.Column<int>(type: "int", nullable: true),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Households", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Households_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_Villages_VillageId",
                        column: x => x.VillageId,
                        principalTable: "Villages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserVillages",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    VillageId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserVillages", x => new { x.UserId, x.VillageId });
                    table.ForeignKey(
                        name: "FK_UserVillages_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserVillages_Villages_VillageId",
                        column: x => x.VillageId,
                        principalTable: "Villages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdFacts",
                columns: table => new
                {
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    FactKey = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdFacts", x => new { x.HouseholdId, x.FactKey });
                    table.ForeignKey(
                        name: "FK_HouseholdFacts_FactDefinitions_FactKey",
                        column: x => x.FactKey,
                        principalTable: "FactDefinitions",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdFacts_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "People",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    IsHead = table.Column<bool>(type: "bit", nullable: false),
                    FullNameEn = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    FullNameMr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    RelationToHead = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MaritalStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Occupation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AadhaarLast4 = table.Column<string>(type: "char(4)", unicode: false, fixedLength: true, maxLength: 4, nullable: true),
                    Mobile = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    IsStudent = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.Id);
                    table.CheckConstraint("CK_People_AadhaarLast4", "[AadhaarLast4] IS NULL OR (LEN([AadhaarLast4]) = 4 AND [AadhaarLast4] NOT LIKE '%[^0-9]%')");
                    table.ForeignKey(
                        name: "FK_People_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Applications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    SchemeId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    OfficialReferenceNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Applications_People_PersonId",
                        column: x => x.PersonId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Applications_Schemes_SchemeId",
                        column: x => x.SchemeId,
                        principalTable: "Schemes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Applications_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConsentRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    GivenAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CollectedByUserId = table.Column<int>(type: "int", nullable: false),
                    Method = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsentRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsentRecords_People_PersonId",
                        column: x => x.PersonId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsentRecords_Users_CollectedByUserId",
                        column: x => x.CollectedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EligibilityChecks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    CheckedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckedByUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EligibilityChecks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EligibilityChecks_People_PersonId",
                        column: x => x.PersonId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EligibilityChecks_Users_CheckedByUserId",
                        column: x => x.CheckedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PersonDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: false),
                    StoredFileKey = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: false),
                    ContentType = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    UploadedByUserId = table.Column<int>(type: "int", nullable: false),
                    VerifiedByUserId = table.Column<int>(type: "int", nullable: true),
                    VerifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonDocuments_DocumentTypes_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "DocumentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonDocuments_People_PersonId",
                        column: x => x.PersonId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonDocuments_Users_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonDocuments_Users_VerifiedByUserId",
                        column: x => x.VerifiedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PersonFacts",
                columns: table => new
                {
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    FactKey = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonFacts", x => new { x.PersonId, x.FactKey });
                    table.ForeignKey(
                        name: "FK_PersonFacts_FactDefinitions_FactKey",
                        column: x => x.FactKey,
                        principalTable: "FactDefinitions",
                        principalColumn: "Key",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonFacts_People_PersonId",
                        column: x => x.PersonId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationStatusHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationId = table.Column<int>(type: "int", nullable: false),
                    FromStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ToStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ChangedByUserId = table.Column<int>(type: "int", nullable: false),
                    ChangedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationStatusHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationStatusHistory_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicationStatusHistory_Users_ChangedByUserId",
                        column: x => x.ChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FollowUpTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignedToUserId = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    ApplicationId = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsDone = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FollowUpTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FollowUpTasks_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FollowUpTasks_People_PersonId",
                        column: x => x.PersonId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FollowUpTasks_Users_AssignedToUserId",
                        column: x => x.AssignedToUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EligibilityResults",
                columns: table => new
                {
                    CheckId = table.Column<int>(type: "int", nullable: false),
                    SchemeId = table.Column<int>(type: "int", nullable: false),
                    Outcome = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReasonsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MissingFactsJson = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EligibilityResults", x => new { x.CheckId, x.SchemeId });
                    table.ForeignKey(
                        name: "FK_EligibilityResults_EligibilityChecks_CheckId",
                        column: x => x.CheckId,
                        principalTable: "EligibilityChecks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EligibilityResults_Schemes_SchemeId",
                        column: x => x.SchemeId,
                        principalTable: "Schemes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Districts",
                columns: new[] { "Id", "LgdCode", "NameEn", "NameMr" },
                values: new object[] { 1, null, "[Pilot district]", "[पायलट जिल्हा]" });

            migrationBuilder.InsertData(
                table: "DocumentTypes",
                columns: new[] { "Id", "Code", "HelpUrl", "HowToGetEn", "HowToGetHi", "HowToGetMr", "NameEn", "NameHi", "NameMr" },
                values: new object[,]
                {
                    { 1, "AADHAAR", "https://uidai.gov.in", "Enrol or update at an Aadhaar Seva Kendra", "आधार सेवा केंद्र पर नामांकन या सुधार कराएं", "आधार सेवा केंद्रात नोंदणी किंवा दुरुस्ती करा", "Aadhaar card", "आधार कार्ड", "आधार कार्ड" },
                    { 2, "LAND_7_12", "https://bhulekh.mahabhumi.gov.in", "Download from Mahabhumi or get it from the Talathi office", "महाभूमि वेबसाइट से डाउनलोड करें या तलाठी कार्यालय से लें", "महाभूमी संकेतस्थळावरून डाउनलोड करा किंवा तलाठी कार्यालयातून घ्या", "Land record: 7/12 extract (सातबारा)", "भूमि अभिलेख: 7/12 उतारा (सातबारा)", "७/१२ उतारा (सातबारा)" },
                    { 3, "BANK_PASSBOOK", null, "Ask the bank branch to link Aadhaar to the account", "बैंक शाखा में जाकर खाते से आधार लिंक कराएं", "बँक शाखेत जाऊन खात्याला आधार लिंक करून घ्या", "Bank passbook (first page, Aadhaar-linked account)", "बैंक पासबुक (पहला पन्ना, आधार से जुड़ा खाता)", "बँक पासबुक (पहिले पान, आधार-लिंक खाते)" },
                    { 4, "RATION_CARD", null, "Apply at the Tehsil supply office", "तहसील आपूर्ति कार्यालय में आवेदन करें", "तहसील पुरवठा कार्यालयात अर्ज करा", "Ration card", "राशन कार्ड", "रेशन कार्ड" },
                    { 5, "INCOME_CERT", "https://aaplesarkar.mahaonline.gov.in", "Apply on Aaple Sarkar or at a Maha e-Seva Kendra", "आपले सरकार पोर्टल पर या महा ई-सेवा केंद्र में आवेदन करें", "आपले सरकार पोर्टलवर किंवा महा ई-सेवा केंद्रात अर्ज करा", "Income certificate", "आय प्रमाण पत्र", "उत्पन्नाचा दाखला" }
                });

            migrationBuilder.InsertData(
                table: "FactDefinitions",
                columns: new[] { "Key", "DataType", "DisplayOrder", "OptionsJson", "QuestionEn", "QuestionHi", "QuestionMr", "Scope", "WizardStep" },
                values: new object[,]
                {
                    { "ConstitutionalPostHolderInFamily", "Bool", 8, null, "Does or did anyone in the family hold a constitutional post, or serve as a minister, MP, MLA/MLC, mayor or Zilla Parishad chairperson?", "क्या परिवार में कोई संवैधानिक पद पर है / था, या मंत्री, सांसद, विधायक, महापौर या जिला परिषद अध्यक्ष है / था?", "कुटुंबातील कोणी घटनात्मक पदावर आहे / होते, किंवा मंत्री, खासदार, आमदार, महापौर किंवा जिल्हा परिषद अध्यक्ष आहे / होते का?", "Household", 4 },
                    { "FamilyPaidIncomeTax", "Bool", 4, null, "Did anyone in the family pay income tax in the last assessment year?", "क्या परिवार में किसी ने पिछले कर निर्धारण वर्ष में आयकर (Income Tax) भरा?", "कुटुंबातील कोणी मागील कर निर्धारण वर्षात आयकर (Income Tax) भरला का?", "Household", 4 },
                    { "GovtEmployeeInFamilyNonGroupD", "Bool", 5, null, "Is anyone in the family a serving or retired government / PSU employee? (Do not count Group D / Class IV / Multi Tasking Staff.)", "क्या परिवार में कोई सरकारी / सार्वजनिक उपक्रम का कर्मचारी (सेवारत या सेवानिवृत्त) है? (समूह घ / चतुर्थ श्रेणी / मल्टी टास्किंग स्टाफ को न गिनें।)", "कुटुंबातील कोणी सरकारी / सार्वजनिक उपक्रमातील कर्मचारी (सेवेत किंवा निवृत्त) आहे का? (गट ड / चतुर्थ श्रेणी / मल्टी टास्किंग स्टाफ धरू नका.)", "Household", 4 },
                    { "InstitutionalLandholder", "Bool", 3, null, "Is the land held by an institution (trust, company, society) rather than the family?", "क्या यह जमीन परिवार के बजाय किसी संस्था (ट्रस्ट, कंपनी, सोसाइटी) के नाम पर है?", "ही जमीन कुटुंबाऐवजी एखाद्या संस्थेच्या (ट्रस्ट, कंपनी, संस्था) नावावर आहे का?", "Person", 4 },
                    { "LandAcres", "Number", 2, null, "How much land (in acres)?", "कितनी जमीन है (एकड़ में)?", "किती जमीन आहे (एकरमध्ये)?", "Person", 4 },
                    { "MonthlyPensionNonGroupD", "Number", 6, null, "Highest monthly pension anyone in the family receives (₹)? Do not count Group D / Class IV / Multi Tasking Staff pensions. Enter 0 if none.", "परिवार में किसी को मिलने वाली सबसे अधिक मासिक पेंशन कितनी है (₹)? समूह घ / चतुर्थ श्रेणी / मल्टी टास्किंग स्टाफ की पेंशन न गिनें। न हो तो 0 लिखें।", "कुटुंबात कोणाला मिळणारे सर्वाधिक मासिक निवृत्तीवेतन किती (₹)? गट ड / चतुर्थ श्रेणी / मल्टी टास्किंग स्टाफचे निवृत्तीवेतन धरू नका. नसल्यास ० लिहा.", "Household", 4 },
                    { "OwnsLandInOwnName", "Bool", 1, null, "Does this person own farm land in their own name?", "क्या इस व्यक्ति के अपने नाम पर खेती की जमीन है?", "या व्यक्तीच्या स्वतःच्या नावावर शेतजमीन आहे का?", "Person", 4 },
                    { "PractisingProfessionalInFamily", "Bool", 7, null, "Is anyone in the family a registered, practising doctor, engineer, lawyer, chartered accountant or architect?", "क्या परिवार में कोई पंजीकृत और प्रैक्टिस करने वाला डॉक्टर, इंजीनियर, वकील, चार्टर्ड अकाउंटेंट या आर्किटेक्ट है?", "कुटुंबातील कोणी नोंदणीकृत व व्यवसाय करणारे डॉक्टर, अभियंता, वकील, सनदी लेखापाल (CA) किंवा वास्तुविशारद आहे का?", "Household", 4 }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Code", "Description" },
                values: new object[,]
                {
                    { 1, "Villagers.View", "View villagers and households" },
                    { 2, "Villagers.Create", "Register households and members" },
                    { 3, "Villagers.Edit", "Edit households and members" },
                    { 4, "Villagers.Delete", "Delete households and members" },
                    { 5, "Eligibility.Run", "Run eligibility checks" },
                    { 6, "Applications.Create", "Start applications" },
                    { 7, "Applications.Update", "Update applications" },
                    { 8, "Applications.Verify", "Verify applications" },
                    { 9, "Documents.Upload", "Upload documents" },
                    { 10, "Documents.Verify", "Verify documents" },
                    { 11, "Reports.ViewOwn", "View own reports" },
                    { 12, "Reports.ViewAll", "View all reports" },
                    { 13, "Reports.Export", "Export reports to Excel / PDF" },
                    { 14, "Schemes.Manage", "Manage schemes and eligibility rules" },
                    { 15, "Users.Manage", "Manage users, roles and permissions" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Supervisor" },
                    { 3, "Sahayak" }
                });

            migrationBuilder.InsertData(
                table: "Schemes",
                columns: new[] { "Id", "BenefitEn", "BenefitHi", "BenefitMr", "Category", "Code", "CreatedAtUtc", "IsActive", "LastVerifiedByUserId", "LastVerifiedOn", "Level", "NameEn", "NameHi", "NameMr", "NeedsVerification", "OfficialUrl", "SourceUrl", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, "₹6,000 per year in 3 instalments of ₹2,000", "हर साल ₹6,000 (₹2,000 की 3 किस्तें)", "दरवर्षी ₹६,००० (₹२,००० चे ३ हप्ते)", "Farmers", "PM_KISAN", new DateTime(2026, 10, 29, 0, 0, 0, 0, DateTimeKind.Utc), true, null, new DateOnly(2026, 10, 29), "Central", "Pradhan Mantri Kisan Samman Nidhi (PM-KISAN)", "प्रधानमंत्री किसान सम्मान निधि (पीएम-किसान)", "प्रधानमंत्री किसान सन्मान निधी (पीएम-किसान)", false, "https://pmkisan.gov.in", "https://www.myscheme.gov.in/schemes/pm-kisan", null },
                    { 2, "", "", "", "Pensions", "NSAP_IGNOAPS", new DateTime(2026, 10, 29, 0, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Central", "Indira Gandhi National Old Age Pension Scheme (NSAP)", "इंदिरा गांधी राष्ट्रीय वृद्धावस्था पेंशन योजना", "इंदिरा गांधी राष्ट्रीय वृद्धापकाळ निवृत्तीवेतन योजना", true, null, null, null },
                    { 3, "", "", "", "Women", "PM_UJJWALA", new DateTime(2026, 10, 29, 0, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Central", "Pradhan Mantri Ujjwala Yojana", "प्रधानमंत्री उज्ज्वला योजना", "प्रधानमंत्री उज्ज्वला योजना", true, null, null, null },
                    { 4, "", "", "", "Pensions", "SANJAY_GANDHI_NIRADHAR", new DateTime(2026, 10, 29, 0, 0, 0, 0, DateTimeKind.Utc), false, null, null, "State", "Sanjay Gandhi Niradhar Anudan Yojana", "संजय गांधी निराधार अनुदान योजना", "संजय गांधी निराधार अनुदान योजना", true, null, null, null },
                    { 5, "", "", "", "Health", "PM_JAY", new DateTime(2026, 10, 29, 0, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Central", "Ayushman Bharat PM-JAY", "आयुष्मान भारत प्रधानमंत्री जन आरोग्य योजना", "आयुष्मान भारत प्रधानमंत्री जन आरोग्य योजना", true, null, null, null },
                    { 6, "", "", "", "Housing", "PMAY_G", new DateTime(2026, 10, 29, 0, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Central", "Pradhan Mantri Awas Yojana – Gramin (PMAY-G)", "प्रधानमंत्री आवास योजना – ग्रामीण", "प्रधानमंत्री आवास योजना – ग्रामीण", true, null, null, null },
                    { 7, "", "", "", "Pensions", "ATAL_PENSION", new DateTime(2026, 10, 29, 0, 0, 0, 0, DateTimeKind.Utc), false, null, null, "Central", "Atal Pension Yojana", "अटल पेंशन योजना", "अटल पेन्शन योजना", true, null, null, null },
                    { 8, "", "", "", "Students", "MAHADBT_SCHOLARSHIPS", new DateTime(2026, 10, 29, 0, 0, 0, 0, DateTimeKind.Utc), false, null, null, "State", "MahaDBT scholarships", "महाडीबीटी छात्रवृत्ति", "महाडीबीटी शिष्यवृत्ती", true, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "EligibilityRules",
                columns: new[] { "Id", "FactKey", "Operator", "ReasonEn", "ReasonHi", "ReasonMr", "RuleType", "SchemeId", "Value" },
                values: new object[,]
                {
                    { 1, "OwnsLandInOwnName", "Equals", "Owns farm land in own name", "अपने नाम पर खेती की जमीन है", "स्वतःच्या नावावर शेतजमीन आहे", "Include", 1, "true" },
                    { 2, "LandAcres", "GreaterThan", "Has farm land (more than 0 acres)", "खेती की जमीन 0 एकड़ से अधिक है", "शेतजमीन ० एकरपेक्षा जास्त आहे", "Include", 1, "0" },
                    { 3, "InstitutionalLandholder", "Equals", "Land is held by an institution", "जमीन संस्था के नाम पर है", "जमीन संस्थेच्या नावावर आहे", "Exclude", 1, "true" },
                    { 4, "FamilyPaidIncomeTax", "Equals", "Someone in the family paid income tax in the last assessment year", "परिवार में किसी ने पिछले कर निर्धारण वर्ष में आयकर भरा है", "कुटुंबातील कोणी मागील कर निर्धारण वर्षात आयकर भरला आहे", "Exclude", 1, "true" },
                    { 5, "GovtEmployeeInFamilyNonGroupD", "Equals", "Serving or retired government / PSU employee in the family (not Group D)", "परिवार में सेवारत या सेवानिवृत्त सरकारी / सार्वजनिक उपक्रम कर्मचारी है (समूह घ नहीं)", "कुटुंबात सेवेतील किंवा निवृत्त सरकारी / सार्वजनिक उपक्रम कर्मचारी आहे (गट ड नाही)", "Exclude", 1, "true" },
                    { 6, "MonthlyPensionNonGroupD", "GreaterOrEqual", "Monthly pension of ₹10,000 or more (not Group D)", "मासिक पेंशन ₹10,000 या अधिक (समूह घ नहीं)", "मासिक निवृत्तीवेतन ₹१०,००० किंवा जास्त (गट ड नाही)", "Exclude", 1, "10000" },
                    { 7, "PractisingProfessionalInFamily", "Equals", "Practising professional (doctor, engineer, lawyer, CA, architect) in the family", "परिवार में प्रैक्टिस करने वाला पेशेवर (डॉक्टर, इंजीनियर, वकील, CA, आर्किटेक्ट) है", "कुटुंबात व्यवसाय करणारे व्यावसायिक (डॉक्टर, अभियंता, वकील, CA, वास्तुविशारद) आहेत", "Exclude", 1, "true" },
                    { 8, "ConstitutionalPostHolderInFamily", "Equals", "Constitutional post or elected office holder in the family", "परिवार में संवैधानिक पद या निर्वाचित पदधारक है", "कुटुंबात घटनात्मक पद किंवा लोकप्रतिनिधी पदधारक आहे", "Exclude", 1, "true" }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 1 },
                    { 4, 1 },
                    { 5, 1 },
                    { 6, 1 },
                    { 7, 1 },
                    { 8, 1 },
                    { 9, 1 },
                    { 10, 1 },
                    { 11, 1 },
                    { 12, 1 },
                    { 13, 1 },
                    { 14, 1 },
                    { 15, 1 },
                    { 1, 2 },
                    { 2, 2 },
                    { 3, 2 },
                    { 5, 2 },
                    { 6, 2 },
                    { 7, 2 },
                    { 8, 2 },
                    { 9, 2 },
                    { 10, 2 },
                    { 11, 2 },
                    { 12, 2 },
                    { 13, 2 },
                    { 1, 3 },
                    { 2, 3 },
                    { 3, 3 },
                    { 5, 3 },
                    { 6, 3 },
                    { 7, 3 },
                    { 9, 3 },
                    { 11, 3 }
                });

            migrationBuilder.InsertData(
                table: "SchemeDocuments",
                columns: new[] { "DocumentTypeId", "SchemeId", "IsMandatory" },
                values: new object[,]
                {
                    { 1, 1, true },
                    { 2, 1, true },
                    { 3, 1, true }
                });

            migrationBuilder.InsertData(
                table: "Talukas",
                columns: new[] { "Id", "DistrictId", "LgdCode", "NameEn", "NameMr" },
                values: new object[] { 1, 1, null, "[Pilot taluka]", "[पायलट तालुका]" });

            migrationBuilder.InsertData(
                table: "Villages",
                columns: new[] { "Id", "LgdCode", "NameEn", "NameMr", "TalukaId" },
                values: new object[,]
                {
                    { 1, null, "Shivapur", "शिवापूर", 1 },
                    { 2, null, "Pimpalgaon", "पिंपळगाव", 1 },
                    { 3, null, "Sonwadi", "सोनवाडी", 1 },
                    { 4, null, "Wadgaon", "वडगाव", 1 },
                    { 5, null, "Rajur", "राजूर", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Applications_CreatedByUserId",
                table: "Applications",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_Number",
                table: "Applications",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Applications_PersonId",
                table: "Applications",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_SchemeId",
                table: "Applications",
                column: "SchemeId");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_Status_CreatedAtUtc",
                table: "Applications",
                columns: new[] { "Status", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStatusHistory_ApplicationId",
                table: "ApplicationStatusHistory",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStatusHistory_ChangedByUserId",
                table: "ApplicationStatusHistory",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_AtUtc",
                table: "AuditLogs",
                column: "AtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_ConsentRecords_CollectedByUserId",
                table: "ConsentRecords",
                column: "CollectedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsentRecords_PersonId",
                table: "ConsentRecords",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTypes_Code",
                table: "DocumentTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EligibilityChecks_CheckedByUserId",
                table: "EligibilityChecks",
                column: "CheckedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EligibilityChecks_PersonId",
                table: "EligibilityChecks",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_EligibilityResults_SchemeId",
                table: "EligibilityResults",
                column: "SchemeId");

            migrationBuilder.CreateIndex(
                name: "IX_EligibilityRules_FactKey",
                table: "EligibilityRules",
                column: "FactKey");

            migrationBuilder.CreateIndex(
                name: "IX_EligibilityRules_SchemeId",
                table: "EligibilityRules",
                column: "SchemeId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowUpTasks_ApplicationId",
                table: "FollowUpTasks",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_FollowUpTasks_AssignedToUserId_IsDone_DueDate",
                table: "FollowUpTasks",
                columns: new[] { "AssignedToUserId", "IsDone", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_FollowUpTasks_PersonId",
                table: "FollowUpTasks",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdFacts_FactKey",
                table: "HouseholdFacts",
                column: "FactKey");

            migrationBuilder.CreateIndex(
                name: "IX_Households_CreatedByUserId",
                table: "Households",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_VillageId",
                table: "Households",
                column: "VillageId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_YojanaPatraNo",
                table: "Households",
                column: "YojanaPatraNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_People_FullNameEn",
                table: "People",
                column: "FullNameEn");

            migrationBuilder.CreateIndex(
                name: "UX_People_OneHeadPerHousehold",
                table: "People",
                column: "HouseholdId",
                unique: true,
                filter: "[IsHead] = 1 AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Code",
                table: "Permissions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonDocuments_DocumentTypeId",
                table: "PersonDocuments",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonDocuments_PersonId",
                table: "PersonDocuments",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonDocuments_UploadedByUserId",
                table: "PersonDocuments",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonDocuments_VerifiedByUserId",
                table: "PersonDocuments",
                column: "VerifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonFacts_FactKey",
                table: "PersonFacts",
                column: "FactKey");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchemeDocuments_DocumentTypeId",
                table: "SchemeDocuments",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Schemes_Code",
                table: "Schemes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Schemes_LastVerifiedByUserId",
                table: "Schemes",
                column: "LastVerifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Talukas_DistrictId",
                table: "Talukas",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Mobile",
                table: "Users",
                column: "Mobile",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserVillages_VillageId",
                table: "UserVillages",
                column: "VillageId");

            migrationBuilder.CreateIndex(
                name: "IX_Villages_TalukaId",
                table: "Villages",
                column: "TalukaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationStatusHistory");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "ConsentRecords");

            migrationBuilder.DropTable(
                name: "EligibilityResults");

            migrationBuilder.DropTable(
                name: "EligibilityRules");

            migrationBuilder.DropTable(
                name: "FollowUpTasks");

            migrationBuilder.DropTable(
                name: "HouseholdFacts");

            migrationBuilder.DropTable(
                name: "PersonDocuments");

            migrationBuilder.DropTable(
                name: "PersonFacts");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "SchemeDocuments");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "UserVillages");

            migrationBuilder.DropTable(
                name: "EligibilityChecks");

            migrationBuilder.DropTable(
                name: "Applications");

            migrationBuilder.DropTable(
                name: "FactDefinitions");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "DocumentTypes");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "People");

            migrationBuilder.DropTable(
                name: "Schemes");

            migrationBuilder.DropTable(
                name: "Households");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Villages");

            migrationBuilder.DropTable(
                name: "Talukas");

            migrationBuilder.DropTable(
                name: "Districts");
        }
    }
}
