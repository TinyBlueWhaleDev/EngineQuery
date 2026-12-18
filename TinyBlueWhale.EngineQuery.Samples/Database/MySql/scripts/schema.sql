USE EngineQuerySample;

DROP TABLE IF EXISTS categories;
DROP TABLE IF EXISTS invoice_lines;
DROP TABLE IF EXISTS invoices;
DROP TABLE IF EXISTS products;
DROP TABLE IF EXISTS customers;

CREATE TABLE categories
(
    category_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    parent_category_id INT NULL,
    name VARCHAR(200) NOT NULL,
    CONSTRAINT fk_categories_parent
        FOREIGN KEY (parent_category_id)
        REFERENCES categories(category_id)
);

CREATE TABLE customers
(
    customer_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    email VARCHAR(320) NOT NULL,
    full_name VARCHAR(250) NOT NULL,
    is_active BOOLEAN NOT NULL,
    created_at DATETIME NOT NULL
);

CREATE TABLE products
(
    product_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    unit_price DECIMAL(18,2) NOT NULL,
    is_active BOOLEAN NOT NULL
);

CREATE TABLE invoices
(
    invoice_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    customer_id INT NOT NULL,
    invoice_number VARCHAR(50) NOT NULL,
    total DECIMAL(18,2) NOT NULL,
    created_at DATETIME NOT NULL,
    CONSTRAINT fk_invoices_customers FOREIGN KEY (customer_id) REFERENCES customers(customer_id)
);

CREATE TABLE invoice_lines
(
    invoice_line_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    invoice_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity INT NOT NULL,
    line_total DECIMAL(18,2) NOT NULL,
    CONSTRAINT fk_invoice_lines_invoices FOREIGN KEY (invoice_id) REFERENCES invoices(invoice_id),
    CONSTRAINT fk_invoice_lines_products FOREIGN KEY (product_id) REFERENCES products(product_id)
);

-- Console Playground fixtures, in dependency order.
DROP TABLE IF EXISTS order_items;
DROP TABLE IF EXISTS orders;
DROP TABLE IF EXISTS users;
DROP TABLE IF EXISTS archived_users;
DROP TABLE IF EXISTS attribute_users;
DROP TABLE IF EXISTS system_logs;

CREATE TABLE users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    email VARCHAR(320) NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);
CREATE TABLE orders (
    order_id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    total DECIMAL(18,2) NOT NULL DEFAULT 0,
    FOREIGN KEY (user_id) REFERENCES users(user_id)
);
CREATE TABLE order_items (
    order_item_id INT AUTO_INCREMENT PRIMARY KEY,
    order_id INT NOT NULL,
    quantity INT NOT NULL,
    FOREIGN KEY (order_id) REFERENCES orders(order_id)
);
CREATE TABLE archived_users (
    archived_user_id INT PRIMARY KEY,
    email VARCHAR(320) NOT NULL
);
CREATE TABLE attribute_users (
    attribute_user_id INT AUTO_INCREMENT PRIMARY KEY,
    email_address VARCHAR(320) NOT NULL,
    active_flag BOOLEAN NOT NULL DEFAULT TRUE
);
CREATE TABLE system_logs (
    log_id INT AUTO_INCREMENT PRIMARY KEY,
    message_text VARCHAR(250) NOT NULL,
    created_at DATETIME NOT NULL,
    is_active BOOLEAN NOT NULL
);
CREATE INDEX ix_orders_user ON orders(user_id);
CREATE INDEX ix_items_order ON order_items(order_id);
