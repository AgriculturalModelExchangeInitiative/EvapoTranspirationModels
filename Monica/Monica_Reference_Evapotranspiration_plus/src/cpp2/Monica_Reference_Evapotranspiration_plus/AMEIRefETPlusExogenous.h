#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>

namespace Monica_Reference_Evapotranspiration_plus {
struct AMEIRefETPlusExogenous
{
    double global_radiation{0};
    int julian_day{1};
    double sunshine_hours{0};
    double max_air_temperature{0};
    double min_air_temperature{0};
    double relative_humidity{0};
    double mean_air_temperature{0};
    double wind_speed{0};
    double wind_speed_height{2};
};
}