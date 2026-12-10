# Блок-схема — задание 1.1, вариант 16

```mermaid
flowchart TD
    A([Start]) --> B[Set constants a=1, b=2, c=3]
    B --> C[/Enter x/]
    C --> D[GetNumber: validate x]
    D --> E[GetResult: calculate y]
    E --> F[/Display x and y/]
    F --> G([End])
```

Формула варианта 16: `y = a*x^2*cos(x) + (5/2)*b*cbrt(abs(x)) + c*ln(abs(x)+1)`.
