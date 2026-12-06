using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261206181154_AddStudentsSP : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        var sql = """
             
            /****** Object:  StoredProcedure [dbo].[GetStudents]    Script Date: 12/7/2026 12:03:46 AM ******/
            SET ANSI_NULLS ON
            GO
            SET QUOTED_IDENTIFIER ON
            GO



            CREATE OR ALTER PROCEDURE [dbo].[GetStudents]

            	@PageIndex int,
            	@PageSize int,
            	@OrderBy nvarchar(50),
            	@Name nvarchar(200) = '%',
            	@AgeFrom int = null,
            	@AgeTo int = null,
            	@Total int output,
            	@TotalDisplay int output
            AS
            BEGIN
            	Declare @sql nvarchar(2000);
            	Declare @paramList nvarchar(Max);

            	Declare @CountSql nvarchar(2000);
            	Declare @CountParamList nvarchar(Max);

            	--Total Student count
            	select @Total =  Count(*) from Students;

            	--Preparing main query
            	set @sql = 'select * from Students where 1 = 1';

            	if @Name is not null
            	set @sql = @sql + ' AND Name LIKE ''%'' + @xName + ''%''';

            	if @AgeFrom is not null
            	set @sql = @sql + ' AND Age >= @xAgeFrom';

            	if @AgeTo is not null
            	set @sql = @sql + ' AND Age <= @xAgeTo';

            	SET @sql = @sql + ' ORDER BY ' + @OrderBy + ' OFFSET @xPageSize * (@xPageIndex - 1)
            ROWS FETCH NEXT @xPageSize ROWS ONLY';


            	--Preparing sql params
            	select @paramList = '@xName nvarchar(200),
            		@xAgeFrom int,
            		@xAgeTo int,
            		@xPageIndex int,
            		@xPageSize int';

            	--Executing Sql
            	exec sp_executesql @sql, @paramList,
            		@Name,
            		@AgeFrom,
            		@AgeTo,
            		@PageIndex,
            		@PageSize;


            		-- Preparing count query
            SET @countSql = 'select @xTotalDisplay = count(*) from Students
                             where 1 = 1 ';

            IF @Name IS NOT NULL
            SET @countSql = @countSql + ' AND Name LIKE ''%'' + @xName + ''%'''

            IF @AgeFrom IS NOT NULL
            SET @countSql = @countSql + ' AND Age >= @xAgeFrom'

            IF @AgeTo IS NOT NULL
            SET @countSql = @countSql + ' AND Age <= @xAgeTo'

            -- Preparing count parameters
            SELECT @countParamList = '@xName nvarchar(200),
                @xAgeFrom int,
                @xAgeTo int,
                @xTotalDisplay int output';

            -- Executing count sql
            exec sp_executesql @countSql, @countParamList,
                @Name,
                @AgeFrom,
                @AgeTo,
                @xTotalDisplay = @TotalDisplay output;

            	print @countsql;
            	print @sql;
            END

            """;
		migrationBuilder.Sql(sql);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        var sql = """
        DROP PROCEDURE IF EXISTS [dbo].[GetStudents]
        """;

        migrationBuilder.Sql(sql);
    }
}
