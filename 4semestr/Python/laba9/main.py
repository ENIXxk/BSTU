import re
from wordcloud import WordCloud
import matplotlib
matplotlib.use('TkAgg')
import numpy as np
import matplotlib.pyplot as plt
from stop_words import get_stop_words
from PIL import Image, ImageOps

# img = Image.open("star.png")
# alpha = img.split()[-1]
# inverted_alpha = ImageOps.invert(alpha)
# mask = np.array(inverted_alpha)
# plt.imshow(mask, cmap='gray')
# plt.title("Маска из картинки")
# plt.axis("off")
# plt.show()


stop_words = get_stop_words('russian')

with open("text.txt", "r", encoding="utf-8") as file:
    text = file.read()

text = text.lower()
text = re.sub(r'==.*?==+', '', text)
text = text.replace('\n', '')

clean_text = text

img = Image.open("star.png")
finalImg = ImageOps.invert(img.split()[-1])
mask = np.array(finalImg)

wordcloud = WordCloud(width = 2000,
                      height = 1500,
                      random_state=1,
                      background_color='white',
                      collocations=False,
                      stopwords = stop_words,
                      mask=mask).generate(text)

def cloud(wordcloud):
    plt.figure(figsize=(40, 30))
    plt.imshow(wordcloud)
    plt.axis("off")

cloud(wordcloud)
plt.show()