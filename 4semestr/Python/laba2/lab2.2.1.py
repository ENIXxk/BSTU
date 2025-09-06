def words_in_message(text):
    text = text.lower()
    words = text.split()
    frequency = {}
    for word in words:
        word = ''.join(char for char in word if char.isalnum())
        if word:
            frequency[word] = frequency.get(word, 0) + 1
    return frequency
text_in = input("Введите предложение: ")
result = words_in_message(text_in)
print(result)