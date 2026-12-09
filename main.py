"""Расчёт доставки для заказа с учётом зоны и статуса покупателя.

calculate_delivery(items, zone, customer_status):
- items: список словарей с name, price и quantity; цена и количество — целые числа.
- zone: "city" (база 100 ₽) или "suburb" (база 200 ₽).
- customer_status: "regular" или "vip".
- Пустой список допустим, стоимость доставки тогда базовая.
- При сумме от 2 000 ₽ доставка бесплатная в любой зоне.
- В городе при сумме от 1 000 ₽ доставка бесплатная.
- Иначе VIP получает скидку 50 ₽ на доставку при сумме от 500 ₽.
- ValueError: отрицательная цена/количество, неизвестная зона или статус.
- TypeError: items не является списком или запись заказа не является словарём.
- KeyError: в записи нет name, price или quantity.
Функция не изменяет переданный список или его словари.
"""


def calculate_delivery(items, zone, customer_status):
    """Вернуть стоимость доставки в рублях для списка товаров.

    Сначала проверяются типы и поля записей. Цена и количество должны быть
    неотрицательными целыми числами. Зона: city/suburb, статус: regular/vip.
    Тарифы и пороги описаны в docstring модуля. При неверных значениях
    выбрасываются ValueError, TypeError или KeyError с пояснением причины.
    Исходные данные не изменяются.
    """
    if not isinstance(items, list):
        raise TypeError("items должен быть списком")
    if zone not in ("city", "suburb"):
        raise ValueError("неизвестная зона доставки")
    if customer_status not in ("regular", "vip"):
        raise ValueError("неизвестный статус покупателя")

    subtotal = 0
    for item in items:
        if not isinstance(item, dict):
            raise TypeError("товар должен быть словарём")
        for key in ("name", "price", "quantity"):
            if key not in item:
                raise KeyError(f"отсутствует поле {key}")
        if not isinstance(item["name"], str):
            raise TypeError("название товара должно быть строкой")
        if not isinstance(item["price"], int) or not isinstance(item["quantity"], int):
            raise TypeError("цена и количество должны быть целыми числами")
        if item["price"] < 0 or item["quantity"] < 0:
            raise ValueError("цена и количество не могут быть отрицательными")
        subtotal += item["price"] * item["quantity"]

    delivery = 100 if zone == "city" else 200
    if subtotal >= 2000:
        return 0
    if zone == "city" and subtotal >= 1000:
        return 0
    if customer_status == "vip" and subtotal >= 500:
        return max(0, delivery - 50)
    return delivery
