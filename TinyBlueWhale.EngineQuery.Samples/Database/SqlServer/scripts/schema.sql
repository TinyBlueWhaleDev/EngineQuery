USE EngineQuerySample
GO
IF OBJECT_ID('dbo.categories', 'U') IS NOT NULL DROP TABLE dbo.categories;
IF OBJECT_ID('dbo.invoice_lines', 'U') IS NOT NULL DROP TABLE dbo.invoice_lines;
IF OBJECT_ID('dbo.invoices', 'U') IS NOT NULL DROP TABLE dbo.invoices;
IF OBJECT_ID('dbo.products', 'U') IS NOT NULL DROP TABLE dbo.products;
IF OBJECT_ID('dbo.customers', 'U') IS NOT NULL DROP TABLE dbo.customers;
GO


CREATE TABLE dbo.categories
(
    category_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    parent_category_id INT NULL,
    name NVARCHAR(200) NOT NULL,
    CONSTRAINT fk_categories_parent
        FOREIGN KEY (parent_category_id)
        REFERENCES dbo.categories(category_id)
);
GO

CREATE TABLE dbo.customers
(
    customer_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    email NVARCHAR(320) NOT NULL,
    full_name NVARCHAR(250) NOT NULL,
    is_active BIT NOT NULL,
    created_at DATETIME2 NOT NULL
);
GO

CREATE TABLE dbo.products
(
    product_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    name NVARCHAR(200) NOT NULL,
    unit_price DECIMAL(18,2) NOT NULL,
    is_active BIT NOT NULL
);
GO

CREATE TABLE dbo.invoices
(
    invoice_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    customer_id INT NOT NULL,
    invoice_number NVARCHAR(50) NOT NULL,
    total DECIMAL(18,2) NOT NULL,
    created_at DATETIME2 NOT NULL,
    CONSTRAINT fk_invoices_customers FOREIGN KEY (customer_id) REFERENCES dbo.customers(customer_id)
);
GO

CREATE TABLE dbo.invoice_lines
(
    invoice_line_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    invoice_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity INT NOT NULL,
    line_total DECIMAL(18,2) NOT NULL,
    CONSTRAINT fk_invoice_lines_invoices FOREIGN KEY (invoice_id) REFERENCES dbo.invoices(invoice_id),
    CONSTRAINT fk_invoice_lines_products FOREIGN KEY (product_id) REFERENCES dbo.products(product_id)
);
GO

-- Console Playground fixtures, in dependency order.
IF OBJECT_ID('dbo.order_items', 'U') IS NOT NULL DROP TABLE dbo.order_items;
IF OBJECT_ID('dbo.orders', 'U') IS NOT NULL DROP TABLE dbo.orders;
IF OBJECT_ID('dbo.users', 'U') IS NOT NULL DROP TABLE dbo.users;
IF OBJECT_ID('dbo.archived_users', 'U') IS NOT NULL DROP TABLE dbo.archived_users;
IF OBJECT_ID('dbo.attribute_users', 'U') IS NOT NULL DROP TABLE dbo.attribute_users;
IF OBJECT_ID('dbo.system_logs', 'U') IS NOT NULL DROP TABLE dbo.system_logs;

CREATE TABLE dbo.users (
    user_id INT IDENTITY(1,1) PRIMARY KEY,
    email NVARCHAR(320) NULL,
    is_active BIT NOT NULL DEFAULT 1
);
CREATE TABLE dbo.orders (
    order_id INT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NOT NULL REFERENCES dbo.users(user_id),
    total DECIMAL(18,2) NOT NULL DEFAULT 0
);
CREATE TABLE dbo.order_items (
    order_item_id INT IDENTITY(1,1) PRIMARY KEY,
    order_id INT NOT NULL REFERENCES dbo.orders(order_id),
    quantity INT NOT NULL
);
CREATE TABLE dbo.archived_users (
    archived_user_id INT PRIMARY KEY,
    email NVARCHAR(320) NOT NULL
);
CREATE TABLE dbo.attribute_users (
    attribute_user_id INT IDENTITY(1,1) PRIMARY KEY,
    email_address NVARCHAR(320) NOT NULL,
    active_flag BIT NOT NULL DEFAULT 1
);
CREATE TABLE dbo.system_logs (
    log_id INT IDENTITY(1,1) PRIMARY KEY,
    message_text NVARCHAR(250) NOT NULL,
    created_at DATETIME2 NOT NULL,
    is_active BIT NOT NULL
);
CREATE INDEX ix_orders_user ON dbo.orders(user_id);
CREATE INDEX ix_items_order ON dbo.order_items(order_id);
GO
