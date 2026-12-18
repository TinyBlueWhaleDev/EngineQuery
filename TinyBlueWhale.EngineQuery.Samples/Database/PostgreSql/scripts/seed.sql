INSERT INTO categories (parent_category_id, name)
VALUES
(NULL, 'Services'),
(1, 'Consulting'),
(2, 'Architecture'),
(1, 'Development');

INSERT INTO customers (email, full_name, is_active, created_at)
VALUES
('admin@test.com', 'Admin User', TRUE, '2024-01-01 10:00:00'),
('reader@test.com', 'Reader User', TRUE, '2024-02-01 10:00:00'),
('inactive@test.com', 'Inactive User', FALSE, '2024-03-01 10:00:00'),
('noinvoices@test.com', 'No Invoices Customer', TRUE, '2024-04-01 10:00:00');

INSERT INTO products (name, unit_price, is_active)
VALUES
('Architecture Review', 500.00, TRUE),
('Database Migration', 1200.00, TRUE),
('Performance Audit', 800.00, TRUE),
('Legacy Support', 300.00, FALSE);

INSERT INTO invoices (customer_id, invoice_number, total, created_at)
VALUES
(1, 'INV-001', 500.00, '2024-05-01 10:00:00'),
(1, 'INV-002', 1500.00, '2024-05-02 10:00:00'),
(2, 'INV-003', 800.00, '2024-05-03 10:00:00'),
(3, 'INV-004', 300.00, '2024-05-04 10:00:00');

INSERT INTO invoice_lines (invoice_id, product_id, quantity, line_total)
VALUES
(1, 1, 1, 500.00),
(2, 2, 1, 1200.00),
(2, 3, 1, 300.00),
(3, 3, 1, 800.00),
(4, 4, 1, 300.00);

-- Stable keys exercise predicates, paging beyond row 20, and overlapping sets.
INSERT INTO users (user_id, email, is_active) VALUES
    (1, 'first@test.com', TRUE),
    (2, 'admin@test.com', TRUE),
    (3, 'support@test.com', FALSE),
    (4, '  admin-test@test.com  ', TRUE),
    (5, NULL, TRUE),
    (6, 'reader@test.com', TRUE),
    (7, 'reader@test.com', TRUE),
    (8, 'a@test.com', TRUE),
    (9, 'user09@test.com', TRUE),
    (10, 'target@test.com', TRUE),
    (11, 'user11@test.com', TRUE),
    (12, 'user12@test.com', TRUE),
    (13, 'user13@test.com', TRUE),
    (14, 'user14@test.com', TRUE),
    (15, 'user15@test.com', TRUE),
    (16, 'user16@test.com', TRUE),
    (17, 'user17@test.com', TRUE),
    (18, 'user18@test.com', TRUE),
    (19, 'user19@test.com', TRUE),
    (20, 'blocked@test.com', FALSE),
    (21, 'user21@test.com', TRUE),
    (22, 'user22@test.com', TRUE),
    (23, 'user23@test.com', TRUE),
    (24, 'user24@test.com', TRUE),
    (25, 'visitor@test.com', TRUE),
    (26, 'user26@test.com', TRUE),
    (27, 'user27@test.com', TRUE),
    (28, 'user28@test.com', TRUE),
    (29, 'user29@test.com', TRUE),
    (30, 'deleted@test.com', FALSE),
    (31, 'user31@test.com', TRUE),
    (101, 'shared@test.com', TRUE);
SELECT setval(pg_get_serial_sequence('users', 'user_id'), (SELECT MAX(user_id) FROM users));

INSERT INTO archived_users (archived_user_id, email) VALUES
    (99, 'admin@test.com'),
    (101, 'shared@test.com'),
    (102, 'visitor@test.com'),
    (103, 'archive@test.com');

INSERT INTO attribute_users (attribute_user_id, email_address, active_flag) VALUES
    (1, 'attribute@test.com', TRUE),
    (2, 'inactive@test.com', FALSE),
    (25, 'mapped@test.com', TRUE);
SELECT setval(pg_get_serial_sequence('attribute_users', 'attribute_user_id'), (SELECT MAX(attribute_user_id) FROM attribute_users));

-- Six orders in one partition. No ties in (user_id, total) for stable ROW_NUMBER.
INSERT INTO orders (order_id, user_id, total) VALUES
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
SELECT setval(pg_get_serial_sequence('orders', 'order_id'), (SELECT MAX(order_id) FROM orders));

-- Include missing items, several lines per order and both sides of the quantity cutoffs.
INSERT INTO order_items (order_id, quantity) VALUES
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

INSERT INTO system_logs (message_text, created_at, is_active) VALUES
    ('read error', '2025-01-01T09:00:00', TRUE),
    ('ignored error', '2025-01-02T09:00:00', FALSE),
    ('ready', '2025-01-03T09:00:00', TRUE),
    ('write error', '2025-01-04T09:00:00', TRUE);
