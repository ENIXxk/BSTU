import telebot
from telebot import types
import math

TOKEN = '7601632489:AAGeyj8KY3Lyw1a8BLBF_cxxXZRo65BmWzw'
bot = telebot.TeleBot(TOKEN)

user_data = {}

@bot.message_handler(commands=['start'])
def start_handler(message):
    bot.send_message(message.chat.id, "Введите строку или число:")

@bot.message_handler(func=lambda message: True)
def input_handler(message):
    chat_id = message.chat.id
    text = message.text
    try:
        num = int(text)
        user_data[chat_id] = num
        show_number_options(chat_id)
    except ValueError:
        user_data[chat_id] = text
        show_string_options(chat_id)

def show_string_options(chat_id):
    markup = types.InlineKeyboardMarkup()
    markup.add(types.InlineKeyboardButton("Количество символов", callback_data="len"))
    markup.add(types.InlineKeyboardButton("Верхний регистр", callback_data="upper"))
    markup.add(types.InlineKeyboardButton("Убрать пробелы", callback_data="strip"))
    bot.send_message(chat_id, "Вы ввели строку, выберите действие:", reply_markup=markup)

def show_number_options(chat_id):
    markup = types.InlineKeyboardMarkup()
    markup.add(types.InlineKeyboardButton("Двоичный код", callback_data="binary"))
    markup.add(types.InlineKeyboardButton("Чётное/нечётное", callback_data="parity"))
    markup.add(types.InlineKeyboardButton("Факториал", callback_data="factorial"))
    bot.send_message(chat_id, "Вы ввели число, выберите действие:", reply_markup=markup)

@bot.callback_query_handler(func=lambda call: True)
def callback_handler(call):
    chat_id = call.message.chat.id
    data = user_data.get(chat_id)

    result = "Ошибка: данные не найдены."

    if isinstance(data, int):
        if call.data == "binary":
            result = f"Двоичный код: {bin(data)[2:]}"
        elif call.data == "parity":
            result = "Чётное" if data % 2 == 0 else "Нечётное"
        elif call.data == "factorial":
            result = f"Факториал: {math.factorial(data)}" if data >= 0 else "Факториал определён только для неотрицательных чисел"
    elif isinstance(data, str):
        if call.data == "len":
            result = f"Количество символов: {len(data)}"
        elif call.data == "upper":
            result = f"Верхний регистр: {data.upper()}"
        elif call.data == "strip":
            result = f"Без пробелов: {data.replace(' ', '')}"

    bot.send_message(chat_id, result)

bot.polling()
