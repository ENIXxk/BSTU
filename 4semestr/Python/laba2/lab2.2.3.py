service_a = {"Анна", "Иван", "Мария", "Сергей", "Алексей"}
service_b = {"Мария", "Иван", "Дмитрий", "Ольга", "Светлана"}
service_c = {"Сергей", "Ольга", "Александр", "Иван", "Анна"}
common_users = service_a.intersection(service_b, service_c)
only_a_users = service_a - service_b - service_c
only_b_users = service_b - service_a - service_c
only_c_users = service_c - service_a - service_b
unique_users = only_a_users.union(only_b_users).union(only_c_users)
max_service = max((len(only_a_users), 'service_a'), (len(only_b_users), 'service_b'), (len(only_c_users), 'service_c'))
print(f"Пользователи, зарегистрированные во всех трех сервисах: {common_users}")
print(f"Пользователи, присутствующие только в одном из сервисов: {unique_users}")
print(f"Сервис с самой большой уникальной базой пользователей: {max_service[1]}")