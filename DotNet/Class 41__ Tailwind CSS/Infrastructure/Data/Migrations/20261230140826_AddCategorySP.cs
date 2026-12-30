using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261230140826_AddCategorySP : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        var sql = """
                SET ANSI_NULLS ON
                GO
                SET QUOTED_IDENTIFIER ON
                GO

                CREATE OR ALTER PROCEDURE [dbo].[GetCategories]
                	@PageIndex int,
                	@PageSize int,
                	@OrderBy nvarchar(100),
                	@Name nvarchar(200) = NULL,
                	@IsVisible bit = NULL,
                	@Total int output,
                	@TotalDisplay int output,
                	@VisibleCount int output,
                	@ProductsTotal int output
                AS
                BEGIN
                	SET NOCOUNT ON;

                	Declare @sql nvarchar(2000);
                	Declare @paramList nvarchar(MAX);

                	Declare @countSql nvarchar(2000);
                	Declare @countParamList nvarchar(MAX);

                	-- Total counts (for the stat cards)
                	Select @Total = count(*) from Categories;
                	Select @VisibleCount = count(*) from Categories where IsVisible = 1;
                	Select @ProductsTotal = count(*) from Products;

                	-- Preparing main query
                	SET @sql = 'select Id, Name, Slug, Description, ImagePath, IsVisible,
                		CAST(0 AS int) AS Products, CreatedAt, UpdatedAt
                		from Categories where 1 = 1';

                	IF @Name IS NOT NULL
                	SET @sql = @sql + ' AND (Name LIKE ''%'' + @xName + ''%'' OR Slug LIKE ''%'' + @xName + ''%'')'

                	IF @IsVisible IS NOT NULL
                	SET @sql = @sql + ' AND IsVisible = @xIsVisible'

                	SET @sql = @sql + ' Order by ' + @OrderBy + ' OFFSET @xPageSize * (@xPageIndex - 1)
                	ROWS FETCH NEXT @xPageSize ROWS ONLY';

                	-- Preparing sql parameters
                	SELECT @paramList = '@xName nvarchar(250),
                		@xIsVisible bit,
                		@xPageIndex int,
                		@xPageSize int';

                	-- Executing sql
                	exec sp_executesql @sql, @paramList,
                		@Name,
                		@IsVisible,
                		@PageIndex,
                		@PageSize

                	-- Preparing count query (filtered rows, no paging)
                	SET @countSql = 'select @xTotalDisplay = count(*) from Categories
                					where 1 = 1 ';

                	IF @Name IS NOT NULL
                	SET @countSql = @countSql + ' AND (Name LIKE ''%'' + @xName + ''%'' OR Slug LIKE ''%'' + @xName + ''%'')'

                	IF @IsVisible IS NOT NULL
                	SET @countSql = @countSql + ' AND IsVisible = @xIsVisible'

                	-- Preparing count parameters
                	SELECT @countParamList = '@xName nvarchar(250),
                		@xIsVisible bit,
                		@xTotalDisplay int output';

                	-- Executing count sql
                	exec sp_executesql @countSql, @countParamList,
                		@Name,
                		@IsVisible,
                		@xTotalDisplay = @TotalDisplay output;
                END

                """;

        migrationBuilder.Sql(sql);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[GetCategories]");

        migrationBuilder.DropTable(
            name: "Categories");
    }
}
