import requests
from bs4 import BeautifulSoup
import csv
import pandas as pnd
import numpy
import matplotlib
matplotlib.use('TkAgg')
import matplotlib.pyplot as plt
import seaborn as sns
url = "https://www.asos.com/men/ctas/fashion-online-13/cat/?cid=13522"
headers = {
    "User-Agent": "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/58.0.3029.110 Safari/537.3"
}
response = requests.get(url, headers=headers)
soup = BeautifulSoup(response.content, 'html.parser')
products = soup.find_all('div', class_='productInfo_rwyH5')
with open('asos_products.csv', mode='w', newline='', encoding='utf-8') as file:
    writer = csv.writer(file)
    writer.writerow(['Name', 'Price'])
    for product in products:
        name = product.find('h2', class_='productDescription_sryaw')
        price = product.find('span', class_='price__B9LP')
        if name and price:
            name = name.text.strip()
            price = price.text.strip().replace('£', '')
            writer.writerow([name, price])

readF = pnd.read_csv('asos_products.csv')
readFSort = readF.sort_values(by='Price')
print(readFSort.head(5))
print(readFSort.describe())
plt.figure(figsize=(10, 6))
sns.histplot(readF['Price'], kde=True)
plt.title('Распределение цен на товары')
plt.xlabel('Цена')
plt.ylabel('Частота')
plt.show()

plt.figure(figsize=(10, 6))
sns.boxplot(x=readF['Price'])
plt.title('Box-plot цен на товары')
plt.xlabel('Цена')
plt.show()