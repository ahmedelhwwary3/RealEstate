
Create or ALTER FUNCTION [dbo].[fn_IsDateInRange]
(
    @SelectedDate DATETIME,
    @StartDate DATETIME,
    @EndDate DATETIME
)
RETURNS BIT
AS
BEGIN
    RETURN
        CASE
            WHEN @SelectedDate IS NULL THEN 0

            -- Invalid date range
            WHEN @StartDate IS NOT NULL
                 AND @EndDate IS NOT NULL
                 AND CAST(@StartDate AS DATE) > CAST(@EndDate AS DATE) THEN 0

            -- Start date
            WHEN @StartDate IS NOT NULL
                 AND @SelectedDate < CAST(@StartDate AS DATE) THEN 0

            -- End date (inclusive)
            WHEN @EndDate IS NOT NULL
                 AND @SelectedDate >= DATEADD(DAY, 1, CAST(@EndDate AS DATE)) THEN 0

            ELSE 1
        END;
END;