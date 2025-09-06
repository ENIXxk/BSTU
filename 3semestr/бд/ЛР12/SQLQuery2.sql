use Ш_MyBase;
if not exists (select * from sys.tables where name = 'products')
begin
    create table products (
        product_id int primary key,
        product_name varchar(100),
        price decimal(10, 2)
    );
end
if not exists (select * from sys.tables where name = 'orders')
begin
    create table orders (
        order_id int primary key,
        product_id int,
        quantity int,
        foreign key (product_id) references products(product_id)
    );
end
begin try
    begin transaction;
    insert into products (product_id, product_name, price) values (1, 'Product A', 100.00);
    insert into orders (order_id, product_id, quantity) values (1, 1, 5);
    insert into orders (order_id, product_id, quantity) values (2, 999, 2);
    commit transaction;
end try
begin catch
    print 'ошибка при выполнении транзакции. откат.';
    rollback transaction;
    print error_message();
end catch;