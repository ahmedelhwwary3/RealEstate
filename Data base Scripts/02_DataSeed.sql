




INSERT INTO dbo.Users
(
    Username,
    PasswordHash,
    FullName,
    UserType,
    IsActive,
    CreatedAt,
    ModifiedAt
)
VALUES
-- 1. Active Admin
('admin_active',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Active Administrator',
 1, 1, DATEADD(DAY, -180, SYSDATETIME()), NULL),

-- 2. Inactive Admin
('admin_inactive',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Inactive Administrator',
 1, 0, DATEADD(DAY, -150, SYSDATETIME()), NULL),

-- 3. Newly Created Admin
('admin_new',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'New Administrator',
 1, 1, DATEADD(DAY, -1, SYSDATETIME()), NULL),

-- 4. Modified Admin
('admin_modified',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Modified Administrator',
 1, 1, DATEADD(DAY, -120, SYSDATETIME()), DATEADD(DAY, -5, SYSDATETIME())),

-- 5. Old Inactive Admin
('admin_old_inactive',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Old Inactive Administrator',
 1, 0, DATEADD(YEAR, -2, SYSDATETIME()), DATEADD(MONTH, -6, SYSDATETIME())),

-- 6. Active Employee
('employee_active',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Active Employee',
 2, 1, DATEADD(DAY, -100, SYSDATETIME()), NULL),

-- 7. Inactive Employee
('employee_inactive',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Inactive Employee',
 2, 0, DATEADD(DAY, -90, SYSDATETIME()), NULL),

-- 8. Newly Created Employee
('employee_new',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'New Employee',
 2, 1, DATEADD(HOUR, -2, SYSDATETIME()), NULL),

-- 9. Modified Employee
('employee_modified',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Modified Employee',
 2, 1, DATEADD(DAY, -80, SYSDATETIME()), DATEADD(DAY, -2, SYSDATETIME())),

-- 10. Old Employee
('employee_old',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Old Employee',
 2, 1, DATEADD(YEAR, -3, SYSDATETIME()), NULL),

-- 11. Recently Deactivated Employee
('employee_deactivated',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Recently Deactivated Employee',
 2, 0, DATEADD(DAY, -60, SYSDATETIME()), DATEADD(DAY, -1, SYSDATETIME())),

-- 12. Recently Reactivated Employee
('employee_reactivated',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Recently Reactivated Employee',
 2, 1, DATEADD(DAY, -200, SYSDATETIME()), DATEADD(HOUR, -3, SYSDATETIME())),

-- 13. Employee Modified Today
('employee_updated_today',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Employee Updated Today',
 2, 1, DATEADD(DAY, -30, SYSDATETIME()), SYSDATETIME()),

-- 14. Employee Never Modified
('employee_never_modified',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Employee Never Modified',
 2, 1, DATEADD(DAY, -365, SYSDATETIME()), NULL),

-- 15. Long Inactive Employee
('employee_long_inactive',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Long Inactive Employee',
 2, 0, DATEADD(YEAR, -2, SYSDATETIME()), DATEADD(YEAR, -1, SYSDATETIME())),

-- 16. Second Active Admin
('admin_second_active',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Second Active Administrator',
 1, 1, DATEADD(DAY, -45, SYSDATETIME()), NULL),

-- 17. Second Active Employee
('employee_second_active',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Second Active Employee',
 2, 1, DATEADD(DAY, -15, SYSDATETIME()), NULL),

-- 18. Recently Created Inactive Employee
('employee_new_inactive',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'New Inactive Employee',
 2, 0, DATEADD(HOUR, -5, SYSDATETIME()), NULL),

-- 19. Frequently Updated Employee
('employee_frequently_updated',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Frequently Updated Employee',
 2, 1, DATEADD(YEAR, -1, SYSDATETIME()), DATEADD(MINUTE, -10, SYSDATETIME())),

-- 20. Recently Modified Inactive Admin
('admin_recently_disabled',
 '$2a$11$yNz6wqKeHQUC1XslwRk.ZOlB/M5ZvU0kzrbe0FB1/RqdUC4isj6em',
 'Recently Disabled Administrator',
 1, 0, DATEADD(DAY, -300, SYSDATETIME()), DATEADD(MINUTE, -30, SYSDATETIME()));
GO
