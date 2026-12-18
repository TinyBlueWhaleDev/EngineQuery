USE EngineQuerySample;
GO

INSERT INTO dbo.categories (parent_category_id, name)
VALUES
(NULL, 'Services'),
(1, 'Consulting'),
(2, 'Architecture'),
(1, 'Development');
GO

INSERT INTO dbo.customers (email, full_name, is_active, created_at)
VALUES
('admin@test.com', 'Admin User', 1, '2024-01-01T10:00:00'),
('reader@test.com', 'Reader User', 1, '2024-02-01T10:00:00'),
('inactive@test.com', 'Inactive User', 0, '2024-03-01T10:00:00'),
('noinvoices@test.com', 'No Invoices Customer', 1, '2024-04-01T10:00:00');
GO

INSERT INTO dbo.products (name, unit_price, is_active)
VALUES
('Architecture Review', 500.00, 1),
('Database Migration', 1200.00, 1),
('Performance Audit', 800.00, 1),
('Legacy Support', 300.00, 0);
GO

INSERT INTO dbo.invoices (customer_id, invoice_number, total, created_at)
VALUES
(1, 'INV-001', 500.00, '2024-05-01T10:00:00'),
(1, 'INV-002', 1500.00, '2024-05-02T10:00:00'),
(2, 'INV-003', 800.00, '2024-05-03T10:00:00'),
(3, 'INV-004', 300.00, '2024-05-04T10:00:00');
GO

INSERT INTO dbo.invoice_lines (invoice_id, product_id, quantity, line_total)
VALUES
(1, 1, 1, 500.00),
(2, 2, 1, 1200.00),
(2, 3, 1, 300.00),
(3, 3, 1, 800.00),
(4, 4, 1, 300.00);
GO

-- Stable keys exercise predicates, paging beyond row 20, and overlapping sets.
SET IDENTITY_INSERT dbo.users ON;
INSERT INTO dbo.users (user_id, email, is_active) VALUES
    (1, 'first@test.com', 1),
    (2, 'admin@test.com', 1),
    (3, 'support@test.com', 0),
    (4, '  admin-test@test.com  ', 1),
    (5, NULL, 1),
    (6, 'reader@test.com', 1),
    (7, 'reader@test.com', 1),
    (8, 'a@test.com', 1),
    (9, 'user09@test.com', 1),
    (10, 'target@test.com', 1),
    (11, 'user11@test.com', 1),
    (12, 'user12@test.com', 1),
    (13, 'user13@test.com', 1),
    (14, 'user14@test.com', 1),
    (15, 'user15@test.com', 1),
    (16, 'user16@test.com', 1),
    (17, 'user17@test.com', 1),
    (18, 'user18@test.com', 1),
    (19, 'user19@test.com', 1),
    (20, 'blocked@test.com', 0),
    (21, 'user21@test.com', 1),
    (22, 'user22@test.com', 1),
    (23, 'user23@test.com', 1),
    (24, 'user24@test.com', 1),
    (25, 'visitor@test.com', 1),
    (26, 'user26@test.com', 1),
    (27, 'user27@test.com', 1),
    (28, 'user28@test.com', 1),
    (29, 'user29@test.com', 1),
    (30, 'deleted@test.com', 0),
    (31, 'user31@test.com', 1),
    (101, 'shared@test.com', 1);
SET IDENTITY_INSERT dbo.users OFF;

INSERT INTO dbo.archived_users (archived_user_id, email) VALUES
    (99, 'admin@test.com'),
    (101, 'shared@test.com'),
    (102, 'visitor@test.com'),
    (103, 'archive@test.com');

SET IDENTITY_INSERT dbo.attribute_users ON;
INSERT INTO dbo.attribute_users (attribute_user_id, email_address, active_flag) VALUES
    (1, 'attribute@test.com', 1),
    (2, 'inactive@test.com', 0),
    (25, 'mapped@test.com', 1);
SET IDENTITY_INSERT dbo.attribute_users OFF;

-- Six orders in one partition. No ties in (user_id, total) for stable ROW_NUMBER.
SET IDENTITY_INSERT dbo.orders ON;
INSERT INTO dbo.orders (order_id, user_id, total) VALUES
    (1, 1, 1100),
    (2, 1, 3200),
    (3, 1, 100),
    (4, 1, 0),
    (5, 1, 5000),
    (6, 1, 49.95),
    (7, 2, 120),
    (8, 2, 980),
    (9, 2, 234.5),
    (10, 3, 100),
    (11, 4, -15),
    (12, 6, 10300),
    (13, 7, 10),
    (14, 10, 600),
    (15, 10, 390),
    (16, 20, 89),
    (17, 30, 500),
    (18, 101, 1001);
SET IDENTITY_INSERT dbo.orders OFF;

-- Include missing items, several lines per order and both sides of the quantity cutoffs.
INSERT INTO dbo.order_items (order_id, quantity) VALUES
    (1, 1),
    (1, 4),
    (2, 120),
    (3, 2),
    (4, 1),
    (5, 5),
    (6, 3),
    (7, 4),
    (7, 2),
    (8, 8),
    (9, 100),
    (10, 1),
    (12, 10),
    (13, 2),
    (14, 3),
    (15, 1),
    (18, 5);

INSERT INTO dbo.system_logs (message_text, created_at, is_active) VALUES
    ('read error', '2025-01-01T09:00:00', 1),
    ('ignored error', '2025-01-02T09:00:00', 0),
    ('ready', '2025-01-03T09:00:00', 1),
    ('write error', '2025-01-04T09:00:00', 1);
GO
