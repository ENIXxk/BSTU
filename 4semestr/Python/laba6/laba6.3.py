import telebot
import json
import os

TOKEN = '8195426184:AAEqH7uRJMfI9gdjWhMjdfTfw5O60BdKQEw'
bot = telebot.TeleBot(TOKEN)
DATA_FILE = 'data.json'

def load_data(user_id):
    if not os.path.exists(DATA_FILE):
        return []
    try:
        with open(DATA_FILE, 'r') as f:
            data = json.load(f)
            return data.get(str(user_id), [])
    except (json.JSONDecodeError, ValueError):
        return []


def save_data(user_id, entry):
    data = {}
    if os.path.exists(DATA_FILE):
        try:
            with open(DATA_FILE, 'r') as f:
                data = json.load(f)
        except (json.JSONDecodeError, ValueError):
            data = {}
    user_data = data.get(str(user_id), [])
    user_data.append(entry)
    data[str(user_id)] = user_data
    with open(DATA_FILE, 'w') as f:
        json.dump(data, f, indent=2)


@bot.message_handler(commands=['start'])
def welcome(message):
    bot.send_message(message.chat.id,
        "Привет! Я бот-финансовый менеджер.\n"
        "Команды:\n"
        "/add — добавить доход/расход\n"
        "/history — посмотреть историю\n"
        "/balance — узнать баланс")

@bot.message_handler(commands=['add'])
def add_entry(message):
    msg = bot.send_message(message.chat.id, "Введи сумму")
    bot.register_next_step_handler(msg, quant_value)

def quant_value(message):
    try:
        value = float(message.text)
        entry = {'value': value}
        save_data(message.chat.id, value)
        bot.send_message(message.chat.id, 'Запись сохранена в файл')
    except ValueError:
        bot.send_message(message.chat.id, 'Введено не число')

@bot.message_handler(commands=['history'])
def load_history(message):
    records = load_data(message.chat.id)
    if not records:
        bot.send_message(message.chat.id, 'История пуста')
    else:
        lines = [f"{i + 1}. {'+' if r > 0 else ''}{r}" for i, r in enumerate(records)]
        bot.send_message(message.chat.id, '\n'.join(lines))

@bot.message_handler(commands=['balance'])
def show_balance(message):
    records = load_data(message.chat.id)
    total = sum(records)
    bot.send_message(message.chat.id, f"Текущий баланс: {total}")

bot.polling()
