class Device:
    def __init__(self, power):
        self._power = None
        self.power = power
        self._is_on = False
    @property
    def power(self):
        return self._power
    @power.setter
    def power(self, value):
        if value < 0:
            raise ValueError("Мощность должна быть положительным числом.")
        self._power = value
    @property
    def is_on(self):
        return self._is_on
    @is_on.setter
    def is_on(self, value):
        if not isinstance(value, bool):
            raise ValueError("Состояние устройства должно быть True/False.")
        self._is_on = value
    def turn_on(self):
        self.is_on = True
    def turn_off(self):
        self.is_on = False
    def status(self):
        if self.is_on:
            return "Включено"
        else:
            return "Выключено"
    def __str__(self):
        return f"Устройство с мощностью: {self.power} Вт, состояние устройства: {self.status()}"
class Bedroom(Device):
    def __init__(self, name, power):
        super().__init__(power)
        self.name = name
    def __str__(self):
        return f"Прибор находится в спальне, название прибора: {self.name}, мощность: {self.power} Вт, состояние: {self.status()}"
class Kitchen(Device):
    def __init__(self, name, power):
        super().__init__(power)
        self.name = name
    def __str__(self):
        return f"Прибор находится на кухне, название прибора: {self.name}, мощность: {self.power} Вт, состояние: {self.status()}"
bd_mini_bar = Bedroom("Мини бар", 145)
bd_tv = Bedroom("Телевизор", 200)
ktch_fridge = Kitchen("Холодильник", 180)
ktch_oven = Kitchen("Духовой шкаф", 220)
all_devices = [bd_mini_bar, bd_tv, ktch_fridge, ktch_oven]
for device in all_devices:
    device.turn_on()
bd_tv.turn_off()
ktch_oven.turn_off()
print("Информация об устройствах в спальне:\n")
for device in all_devices:
    if isinstance(device, Bedroom):
        print(device)
print("Информация об устройствах на кухне:\n")
for device in all_devices:
    if isinstance(device, Kitchen):
        print(device)
print("Все включенные устройства:")
total_power = 0
for device in all_devices:
    if device.is_on:
        print(device)
        total_power += device.power
print(f"Общая потребляемая мощность: {total_power} Вт")