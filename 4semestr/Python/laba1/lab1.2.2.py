array_num = [x**2 for x in range(10, 20)]
print(array_num)
total_sum = sum(array_num)
print(f"Сумма элементов списка: {total_sum}")
array_num = [x for x in array_num if x % 2 != 0]
print(f"Список без четных элементов: {array_num}")
remaining_count = len(array_num)
print(f"Количество оставшихся элементов: {remaining_count}")