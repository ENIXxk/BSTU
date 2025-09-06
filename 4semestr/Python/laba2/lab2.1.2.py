dictionary_salary = {"Шмат": 9000, "Петров": 8700, "Иванов": 9200, "Сидоров": 7000}
print(dictionary_salary.get("Шмат"))
print(dictionary_salary.get("Пустой"))
dictionary_salary["Сидоренко"] = 6400
print(f"Длина словаря: {len(dictionary_salary)}")
print(f"Список фамилий: {list(dictionary_salary.keys())}")
print(f"Средняя зарплата: {sum(dictionary_salary.values())/len(dictionary_salary)}")