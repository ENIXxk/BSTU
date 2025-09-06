import time
import sys
def timer(func):
    def start(*args):
        startTime = time.time()
        result = func(*args)
        endTime = time.time()
        print(f"Функция выполнена за {endTime - startTime} c")
        return result
    return start

def log(func):
    def start(*args):
        with open('log.txt', 'a') as f:
            result = func(*args)
            f.write(f"Имя: {func.__name__}\n")
            f.write(f"Аргументы: {args}\n")
            f.write(f"Результат: {result}\n")
        return result
    return start

def memory_usage(func):
    def start(*args):
        result = func(*args)
        size = sys.getsizeof(result)
        print(f"Использовано памяти: {size} B")
        return result
    return start

@timer
#@log
#@memory_usage
def some_function(n):
    return sum(i * i for i in range(n))

some_function(1000)


