import copy

import pytest

from main import calculate_delivery


@pytest.fixture
def items():
    """Базовый заказ на 500 рублей."""
    return [{"name": "Товар", "price": 500, "quantity": 1}]


def order_for_total(total):
    return [{"name": "Товар", "price": total, "quantity": 1}]


@pytest.mark.parametrize(
    "total, expected",
    [(999, 100), (1000, 0), (1001, 0)],
    ids=["before-threshold", "at-threshold", "after-threshold"],
)
def test_city_free_delivery_boundary(total, expected):
    assert calculate_delivery(order_for_total(total), "city", "regular") == expected


@pytest.mark.parametrize(
    "total, expected",
    [(1999, 200), (2000, 0), (2001, 0)],
    ids=["before-threshold", "at-threshold", "after-threshold"],
)
def test_any_zone_free_delivery_boundary(total, expected):
    assert calculate_delivery(order_for_total(total), "suburb", "regular") == expected


def test_vip_discount_for_order_from_500(items):
    assert calculate_delivery(items, "suburb", "vip") == 150


def test_regular_suburb_delivery(items):
    assert calculate_delivery(items, "suburb", "regular") == 200


def test_empty_order_is_allowed():
    assert calculate_delivery([], "city", "regular") == 100


def test_zero_price_and_quantity_are_allowed():
    assert calculate_delivery([{"name": "Бесплатно", "price": 0, "quantity": 0}], "suburb", "vip") == 200


def test_vip_discount_is_not_applied_below_500():
    assert calculate_delivery(order_for_total(499), "suburb", "vip") == 200


@pytest.mark.parametrize(
    "items_arg, zone, status, error, message",
    [
        (None, "city", "regular", TypeError, "items должен быть списком"),
        ([{"name": "Товар", "price": 10}], "city", "regular", KeyError, "отсутствует поле quantity"),
        (order_for_total(-1), "city", "regular", ValueError, "не могут быть отрицательными"),
        ([], "country", "regular", ValueError, "неизвестная зона"),
        ([], "city", "guest", ValueError, "неизвестный статус"),
        (["не словарь"], "city", "regular", TypeError, "товар должен быть словарём"),
    ],
    ids=["not-list", "missing-quantity", "negative-price", "unknown-zone", "unknown-status", "not-dict"],
)
def test_invalid_input_raises_clear_error(items_arg, zone, status, error, message):
    with pytest.raises(error, match=message):
        calculate_delivery(items_arg, zone, status)


def test_input_collection_is_not_modified(items):
    original = copy.deepcopy(items)
    calculate_delivery(items, "suburb", "vip")
    assert items == original
