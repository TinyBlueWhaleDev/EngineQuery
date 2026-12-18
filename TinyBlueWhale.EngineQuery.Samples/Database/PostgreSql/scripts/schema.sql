DROP TABLE IF EXISTS categories;
DROP TABLE IF EXISTS invoice_lines;
DROP TABLE IF EXISTS invoices;
DROP TABLE IF EXISTS products;
DROP TABLE IF EXISTS customers;

CREATE TABLE categories
(
    category_id SERIAL PRIMARY KEY,
    parent_category_id INTEGER NULL REFERENCES categories(category_id),
    name VARCHAR(200) NOT NULL
);

CREATE TABLE customers
(
    customer_id SERIAL PRIMARY KEY,
    email VARCHAR(320) NOT NULL,
    full_name VARCHAR(250) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at TIMESTAMP NOT NULL
);

CREATE TABLE products
(
    product_id SERIAL PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    unit_price NUMERIC(18,2) NOT NULL,
    is_active BOOLEAN NOT NULL
);

CREATE TABLE invoices
(
    invoice_id SERIAL PRIMARY KEY,
    customer_id INTEGER NOT NULL REFERENCES customers(customer_id),
    invoice_number VARCHAR(50) NOT NULL,
    total NUMERIC(18,2) NOT NULL,
    created_at TIMESTAMP NOT NULL
);

CREATE TABLE invoice_lines
(
    invoice_line_id SERIAL PRIMARY KEY,
    invoice_id INTEGER NOT NULL REFERENCES invoices(invoice_id),
    product_id INTEGER NOT NULL REFERENCES products(product_id),
    quantity INTEGER NOT NULL,
    line_total NUMERIC(18,2) NOT NULL
);

-- Console Playground fixtures, in dependency order.
DROP TABLE IF EXISTS order_items;
DROP TABLE IF EXISTS orders;
DROP TABLE IF EXISTS users;
DROP TABLE IF EXISTS archived_users;
DROP TABLE IF EXISTS attribute_users;
DROP TABLE IF EXISTS system_logs;

CREATE TABLE users (
    user_id SERIAL PRIMARY KEY,
    email VARCHAR(320) NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);
CREATE TABLE orders (
    order_id SERIAL PRIMARY KEY,
    user_id INT NOT NULL REFERENCES users(user_id),
    total DECIMAL(18,2) NOT NULL DEFAULT 0
);
CREATE TABLE order_items (
    order_item_id SERIAL PRIMARY KEY,
    order_id INT NOT NULL REFERENCES orders(order_id),
    quantity INT NOT NULL
);
CREATE TABLE archived_users (
    archived_user_id INT PRIMARY KEY,
    email VARCHAR(320) NOT NULL
);
CREATE TABLE attribute_users (
    attribute_user_id SERIAL PRIMARY KEY,
    email_address VARCHAR(320) NOT NULL,
    active_flag BOOLEAN NOT NULL DEFAULT TRUE
);
CREATE TABLE system_logs (
    log_id SERIAL PRIMARY KEY,
    message_text VARCHAR(250) NOT NULL,
    created_at TIMESTAMP NOT NULL,
    is_active BOOLEAN NOT NULL
);
CREATE INDEX ix_orders_user ON orders(user_id);
CREATE INDEX ix_items_order ON order_items(order_id);
