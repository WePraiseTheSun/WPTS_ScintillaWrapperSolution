"""Sample Python file: keywords, strings, decorators, classes, folding."""

import math
from dataclasses import dataclass


@dataclass
class Circle:
    radius: float

    def area(self) -> float:
        """Return the area of the circle."""
        return math.pi * self.radius ** 2

    def scaled(self, factor: float) -> "Circle":
        if factor <= 0:
            raise ValueError("factor must be positive")
        return Circle(self.radius * factor)


def describe(shapes):
    # TODO: support more shape types
    for i, shape in enumerate(shapes):
        label = f"shape #{i}: area = {shape.area():.2f}"
        print(label)


if __name__ == "__main__":
    circles = [Circle(1.0), Circle(2.5), Circle(0.5)]
    describe(circles)

    total = sum(c.area() for c in circles)
    print("total area:", round(total, 3))
