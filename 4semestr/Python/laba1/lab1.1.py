user_input = input("Введите строку: ")
length = len(user_input)
upper_case = user_input.upper()
contains_digits = any(char.isdigit() for char in user_input)
half_index = len(user_input) // 2
second_half = user_input[half_index:]
print(f"Длина строки: {length}")
print(f"Строка в верхнем регистре: {upper_case}")
print(f"Содержит ли строка цифры: {'Да' if contains_digits else 'Нет'}")
print(f"Вторая половина строки: {second_half}")