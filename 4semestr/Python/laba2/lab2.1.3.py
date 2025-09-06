order_1 = 'apple', 'orange', 'banana'
order_2 = 'apple', 'pear', 'orange'
set_order_1 = set(order_1)
set_order_2 = set(order_2)
print(f"Повторяющиеся позиции: {set_order_1.intersection(set_order_2)}")
print(f"Уникальные позиции для первого заказа: {set_order_1.difference(set_order_2)}")
print(f"Уникальные позиции для второго заказа: {set_order_2.difference(set_order_1)}")
print(f"Объединение двух заказов: {set_order_1.union(set_order_2)}")
    