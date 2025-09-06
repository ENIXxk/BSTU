fio = str(input("Введите Ваше ФИО: "))
words = fio.split()
print(f"Имя и Фамилия с заглавных: {words[1].capitalize()}, {words[0].capitalize()}")
print(f"Инициалы: {words[1][0].capitalize()}.{words[2][0].capitalize()}.")
