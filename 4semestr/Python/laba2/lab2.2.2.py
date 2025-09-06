logs = [
("192.168.1.1", "200 OK", 1543),
("192.168.1.2", "404 Not Found", 234),
("192.168.1.1", "500 Internal Server Error", 542),
("192.168.1.3", "200 OK", 876),
("192.168.1.2", "200 OK", 1324),
]
def for_logs(logs):
    counter_ip = {}
    counter_mes = {}
    counter_size = 0
    for ip, mes, size in logs:
        if ip in counter_ip:
            counter_ip[ip] += 1
        else:
            counter_ip[ip] = 1
        if mes in counter_mes:
            counter_mes[mes]+= 1
        else:
            counter_mes[mes] = 1
        counter_size += size
    often_mes = max(counter_mes, key=counter_mes.get)
    return counter_ip, often_mes, counter_size
print(f"Количество запросов от каждого ip: {for_logs(logs)[0]}")
print(f"Самый частый http-статус: {for_logs(logs)[1]}")
print(f"Общий объем переданных данных: {for_logs(logs)[2]}")




