using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UniTools.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTrainingSemester : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[TrainingSemesters]', N'U') IS NULL
BEGIN
    CREATE TABLE [TrainingSemesters] (
        [Id] int NOT NULL IDENTITY(1,1),
        [UserId] nvarchar(max) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_TrainingSemesters] PRIMARY KEY ([Id])
    );
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[TrainingSemesters]', N'U') IS NOT NULL
BEGIN
    DROP TABLE [TrainingSemesters];
END
");
        }
    }
}
