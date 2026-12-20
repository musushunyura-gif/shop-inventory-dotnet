| # | File and line | Problem | Category | Fix |
|---|---|---|---|---|
| 1 | Models/Product.cs, Price Range | Ціна 0 відхиляється, хоча правило варіанта 13 — кількість і ціна не від’ємні | Правильність | Змінено Range на 0..max |
| 2 | Controllers/ProductsController.cs, DeleteConfirmed | Видалення неіснуючого товару тихо перенаправляє на Index | Обробка помилок | Повертати NotFound() |
| 3 | Controllers/ProductsController.cs, Create POST | Bind включає Id, клієнт може підставити Id | Безпека | Прибрано Id з Bind |
| 4 | Controllers/ProductsController.cs, Edit POST | При невалідній моделі не перевіряється існування запису | Обробка помилок | Перевірка ProductValidator і повернення View/NotFound |
| 5 | Controllers/ProductsController.cs, Index | Список не сортується за кількістю, хоча варіант вимагає тест сортування | Правильність | Додано ProductSorter.SortByQuantity |
| 6 | Controllers/ProductsController.cs, Create/Edit | Перевірка кількості/ціни розмазана по атрибутах і контролері, немає єдиного методу | Зрозумілість | Виділено ProductValidator.IsValid |