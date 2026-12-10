#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>

namespace Stics_ET {
struct SticsPriestleyTaylorOriginalExogenous
{
    double meanTemperature{15.0};
    double globalRadiation{10.0};
};
}