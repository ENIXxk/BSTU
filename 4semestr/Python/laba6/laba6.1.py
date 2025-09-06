import telebot

TOKEN = '7461395026:AAHty37Ei_3rm5Qjl6ZuTSNaRolNPv0r_eo'
bot = telebot.TeleBot(TOKEN)

@bot.message_handler(commands=['start', 'help'])
def send_welcome(message):
    bot.reply_to(message, "Привет! Я реагирую на разные типы сообщений:\n"
                          "/start или /help - показать это сообщение\n"
                          "Попробуй отправить мне фото, стикер, файл или просто текст.")

@bot.message_handler(func=lambda m: m.text and m.text.lower() in ['привет', 'как дела', 'бот'])
def handle_keywords(message):
    bot.reply_to(message, "Ты написал ключевое слово!")

@bot.message_handler(content_types=['photo'])
def handle_photo(message):
    bot.reply_to(message, "Классное фото! 📸")

@bot.message_handler(content_types=['document'])
def handle_document(message):
    bot.reply_to(message, "Получил файл, спасибо! 📄")

@bot.message_handler(content_types=['sticker'])
def handle_sticker(message):
    bot.reply_to(message, "Прикольный стикер!")

@bot.message_handler(func=lambda m: True)
def handle_unknown(message):
    bot.reply_to(message, "Я не понимаю")

bot.polling()
