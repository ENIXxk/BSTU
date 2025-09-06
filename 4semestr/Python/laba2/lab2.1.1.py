import random
import sys

A = tuple(random.randint(0, 100) for _ in range(10))
print(f"Максимальное число в кортеже: {max(A)}\n Минимальное число в кортеже: {min(A)}\n Сумма всех чиисел в кортеже: {sum(A)}\n Среднее чисел в кортеже {sum(A)/len(A)}")
B = list(A)
print(f"Размер кортежа: {sys.getsizeof(A)}\n Размер списка: {sys.getsizeof(B)}")
tuple_1 = (11,12,13, [10,20,30])
print(f"Первый элемент вложенного списка: {tuple_1[3][0]} и послдений элемент вложенного списка: {tuple_1[3][-1]}")
a, b, c, d = tuple_1;
print(a, '\n', b, '\n', c, '\n', d)