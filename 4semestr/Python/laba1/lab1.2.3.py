import random
n = int(input("Введите количество случайных чисел (n): "))
A = [random.randint(0, 100) for _ in range(n)]
print(f"Список A: {A}")
B = []
current_sum = 0

for num in A:
    B.append(current_sum)
    current_sum += num

print(f"Список B: {B}")