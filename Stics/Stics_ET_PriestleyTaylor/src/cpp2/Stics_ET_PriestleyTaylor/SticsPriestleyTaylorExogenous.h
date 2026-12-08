#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>

namespace Stics_ET_PriestleyTaylor {
struct SticsPriestleyTaylorExogenous
{
    double meanTemperature{15.0};
    double globalRadiation{10.0};
};
}