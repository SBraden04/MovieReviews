using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DotNetMovieReviews.Migrations
{
    /// <inheritdoc />
    public partial class imageMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PosterImagePath",
                table: "Movie",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PosterImagePath",
                table: "Movie");
        }
    }
}
