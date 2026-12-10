#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>

namespace Stics_ET {
struct SticsPenmanOriginalExogenous
{
    double meanTemperature{15.0};
    double vapourPressure{10.0};
    int dayOfYear{1};
    double globalRadiation{10.0};
    double windSpeed{2.0};
};
}