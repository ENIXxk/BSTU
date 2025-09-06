import math
side_in = int(input("Введите длину стороны квадрата: "))
def square(side):
    perimeter = 4 * side
    area = side ** 2
    diagonal = math.sqrt(2) * side
    return perimeter, area, diagonal
perimeter, area, diagonal = square(side_in)
print(f"Периметр: {perimeter}, Площадь: {area}, Диагональ: {diagonal}")
# //////////////////////////////////////////////////////////
year_in = int(input("Введите год: "))
def is_year_leap(year):
    if (year % 4 == 0 and year % 100 != 0) or (year % 400 == 0):
        return True
    else:
        return False
print(f"Год {year_in} является високосным: {is_year_leap(year_in)}")