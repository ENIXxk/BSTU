while True:
    try:
        int_number = int(input("Введите целое число: "))
        break
    except ValueError:
        print("Некорректный ввод. Пожалуйста, введите целое число.")

while True:
    try:
        float_number = float(input("Введите вещественное число: "))
        break
    except ValueError:
        print("Некорректный ввод. Пожалуйста, введите вещественное число.")
summation = int_number + float_number
difference = int_number - float_number
product = int_number * float_number
quotient = round(int_number / float_number, 2) if float_number != 0 else "деление на ноль невозможно"
if int_number % 2 == 0:
    parity = "четное"
else:
    parity = "нечетное"

print("\nРезультаты:")
print(f"Сумма: {summation}")
print(f"Разность: {difference}")
print(f"Произведение: {product}")
print(f"Частное: {quotient}")
print(f"Первое число ({int_number}) является {parity}.")