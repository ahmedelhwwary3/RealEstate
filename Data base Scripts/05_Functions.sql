 CREATE OR ALTER   FUNCTION dbo.fn_IsDateInRange
(
    @SelectedDate DATE,
    @StartDate DATE,
    @EndDate DATE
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
                 AND @StartDate > @EndDate THEN 0

            -- Start date (inclusive)
            WHEN @StartDate IS NOT NULL
                 AND @SelectedDate < @StartDate THEN 0

            -- End date (inclusive)
            WHEN @EndDate IS NOT NULL
                 AND @SelectedDate > @EndDate THEN 0

            ELSE 1
        END;
END;