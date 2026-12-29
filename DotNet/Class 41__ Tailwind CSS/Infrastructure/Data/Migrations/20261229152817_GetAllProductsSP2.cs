using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261229152817_GetAllProductsSP2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        var sql = """
                

                CREATE OR ALTER PROCEDURE [dbo].[GetProducts] 
                	@PageIndex int,
                	@PageSize int,
                	@OrderBy nvarchar(50),
                	@Name nvarchar(200) = '%',
                	@PriceFrom decimal(18,2) = NULL,
                	@PriceTo decimal(18,2) = NULL,
                	@Total int output,
                	@TotalDisplay int output
                AS
                BEGIN
                	Declare @sql nvarchar(2000);
                	Declare @paramList nvarchar(MAX);

                	Declare @countSql nvarchar(2000);
                	Declare @countParamList nvarchar(MAX);

                	-- Total data count
                	Select @Total = count(*) from Products;

                	-- Preparing main query
                	SET @sql = 'select * from Products where 1 = 1';

                	IF @Name IS NOT NULL
                	SET @sql = @sql + ' AND Name LIKE ''%'' + @xName + ''%'''

                	IF @PriceFrom IS NOT NULL
                	SET @sql = @sql + ' AND Price >= @xPriceFrom'

                	IF @PriceTo IS NOT NULL
                	SET @sql = @sql + ' AND Price <= @xPriceTo'

                	SET @sql = @sql + ' Order by ' + @OrderBy + ' OFFSET @xPageSize * (@xPageIndex - 1)
                	ROWS FETCH NEXT @xPageSize ROWS ONLY';


                	-- Preparing sql parameters
                	SELECT @paramList = '@xName nvarchar(250),
                		@xPriceFrom decimal(18,2),
                		@xPriceTo decimal(18,2),
                		@xPageIndex int,
                		@xPageSize int';

                	-- Executing sql
                	exec sp_executesql @sql, @paramList,
                		@Name,
                		@PriceFrom,
                		@PriceTo,
                		@PageIndex,
                		@PageSize

                	-- Preparing count query
                	SET @countSql = 'select @xTotalDisplay = count(*) from Products 
                					where 1 = 1 ';

                	IF @Name IS NOT NULL
                	SET @countSql = @countSql + ' AND Name LIKE ''%'' + @xName + ''%'''

                	IF @PriceFrom IS NOT NULL
                	SET @countSql = @countSql + ' AND Price >= @xPriceFrom'

                	IF @PriceTo IS NOT NULL
                	SET @countSql = @countSql + ' AND Price <= @xPriceTo'

                	-- Preparing count parameters
                	SELECT @countParamList = '@xName nvarchar(250),
                		@xPriceFrom decimal(18,2),
                		@xPriceTo decimal(18,2),
                		@xTotalDisplay int output';

                	-- Executing count sql
                	exec sp_executesql @countSql, @countParamList,
                		@Name,
                		@PriceFrom,
                		@PriceTo,
                		@xTotalDisplay = @TotalDisplay output;

                	print @countSql;
                	print @sql;
                END

                """;

        migrationBuilder.Sql(sql);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        var sql = """
                DROP PROCEDURE IF EXISTS [dbo].[GetProducts]
                """;

        migrationBuilder.Sql(sql);
    }
}
