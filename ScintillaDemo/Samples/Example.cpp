#include <iostream>
#include <vector>
#include <string>
#include <memory>

// Sample C++ file: preprocessor, templates, keywords, folding.
namespace geometry {

template <typename T>
class Point {
public:
    Point(T x, T y) : x_(x), y_(y) {}

    T distance_squared(const Point& other) const {
        T dx = x_ - other.x_;
        T dy = y_ - other.y_;
        return dx * dx + dy * dy;
    }

private:
    T x_;
    T y_;
};

} // namespace geometry

int main() {
    using geometry::Point;

    std::vector<std::unique_ptr<Point<double>>> points;
    points.push_back(std::make_unique<Point<double>>(0.0, 0.0));
    points.push_back(std::make_unique<Point<double>>(3.0, 4.0));

    /* Multi-line comment:
       demonstrates block-comment styling and comment folding. */
    double d2 = points[0]->distance_squared(*points[1]);
    std::cout << "Distance^2 = " << d2 << '\n';   // expect 25

    return 0;
}
