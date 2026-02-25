DROP TABLE IF EXISTS Products;

CREATE TABLE Products (
    ProductId INTEGER PRIMARY KEY,
    ProductName TEXT NOT NULL,
    Brand TEXT NOT NULL,
    Price REAL,
    Description TEXT NOT NULL,
    Stock INTEGER
);

--initial
INSERT INTO Products (ProductId, ProductName, Brand, Price, Description, Stock)
VALUES 
(2767264, 'Iphone 6 64GB', 'Apple', 680, "Lorem ipsum", 5),
(192474, 'ProBook 460 ', 'HP', 615, "Humpty Dumpty", 2);