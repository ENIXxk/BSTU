using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace OOPLab2
{
    public class Computer : IValidatableObject
    {
        [Required(ErrorMessage = "Тип компьютера обязателен.")]
        [RegularExpression(@"^(Ноутбук|Рабочая станция|Сервер)$",
            ErrorMessage = "Тип компьютера должен быть: Ноутбук, Рабочая станция или Сервер")]
        public string TypeComp { get; set; }

        [Required(ErrorMessage = "Графическая карта обязательна")]
        [RegularExpression(@"^(Nvidia RTX 3060|Intel Arc A750|AMD Radeon RX 6600 XT|AMD Radeon RX 6600|Nvidia GeForce GTX 1660 Super|Nvidia GeForce RTX 3070|AMD Radeon RX 6700 XT)$",
            ErrorMessage = "Неверная модель графической карты")]
        public string GraphCard { get; set; }

        [Required(ErrorMessage = "Тип RAM обязателен")]
        [RegularExpression(@"^(DDR2|DDR3|DDR4)$",
            ErrorMessage = "Тип RAM должен быть: DDR2, DDR3 или DDR4")]
        public string RAMType { get; set; }

        [Required(ErrorMessage = "Объем RAM обязателен")]
        [Range(1, 128, ErrorMessage = "Размер RAM должен быть от 1 до 128 ГБ")]
        public int RAMSize { get; set; }

        [Required(ErrorMessage = "Дата покупки обязательна")]
        public DateTime buyDate { get; set; }

        [Required(ErrorMessage = "Тип ROM обязателен")]
        [RegularExpression(@"^(HDD|SSD)$",
            ErrorMessage = "Тип ROM должен быть: HDD или SSD")]
        public string ROMType { get; set; }

        [Required(ErrorMessage = "Объем ROM обязателен")]
        [Range(32, 8192, ErrorMessage = "Размер ROM должен быть от 32 до 8192 ГБ")]
        public int ROMSize { get; set; }

        [Required(ErrorMessage = "Процессор обязателен")]
        public Processor Processor { get; set; }
        public decimal Cost { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var results = new List<ValidationResult>();
            if (buyDate > DateTime.Now)
                results.Add(new ValidationResult("Дата покупки не может быть будущей."));

            return results;
        }
        public decimal CalculatePrice()
        {
            decimal price = 0;
            switch (TypeComp)
            {
                case "Ноутбук":
                    price += 500;
                    break;
                case "Рабочая станция":
                    price += 1000;
                    break;
                case "Сервер":
                    price += 1500;
                    break;
            }
            price += GetGraphCardPrice(GraphCard);
            price += RAMSize * GetRAMPrice(RAMType);
            price += ROMSize * GetROMPrice(ROMType);

            return price;
        }

        private decimal GetGraphCardPrice(string graphCard)
        {
            switch (graphCard)
            {
                case "Nvidia RTX 3060":
                    return 350;
                case "Intel Arc A750":
                    return 300;
                case "AMD Radeon RX 6600 XT":
                    return 400;
                case "AMD Radeon RX 6600":
                    return 250;
                case "Nvidia GeForce GTX 1660 Super":
                    return 200;
                case "Nvidia GeForce RTX 3070":
                    return 500;
                case "AMD Radeon RX 6700 XT":
                    return 450;
                default:
                    return 0;
            }
        }

        private decimal GetRAMPrice(string ramType)
        {
            switch (ramType)
            {
                case "DDR2":
                    return 50;
                case "DDR3":
                    return 100;
                case "DDR4":
                    return 150;
                default:
                    return 0;
            }
        }

        private decimal GetROMPrice(string romType)
        {
            switch (romType)
            {
                case "HDD":
                    return 0.1m;
                case "SSD":
                    return 0.2m;
                default:
                    return 0;
            }

        }

    }
    public class Processor
    {
        public string Manufacturer { get; set; }
        public string Series { get; set; }
        public int CoreCount { get; set; }
        public string BaseFrequency { get; set; }
        public string MaxFrequency { get; set; }
        public string ArchitectureBitness { get; set; }
        public string CacheL1 { get; set; }
        public string CacheL2 { get; set; }
        public string CacheL3 { get; set; }
        public Processor(string manufacturer, string series, int coreCount,
                         string baseFrequency, string maxFrequency, string architectureBitness,
                         string cacheL1, string cacheL2, string cacheL3)
        {
            MaxFrequency = maxFrequency;
            Manufacturer = manufacturer;
            Series = series;
            CoreCount = coreCount;
            BaseFrequency = baseFrequency;
            ArchitectureBitness = architectureBitness;
            CacheL1 = cacheL1;
            CacheL2 = cacheL2;
            CacheL3 = cacheL3;
        }
    }
}
