#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include<vector>
#include<string>
namespace Monica_Evapotranspiration {
struct EvapotranspirationState
{
    double surface_water_storage{0};
    std::vector<double> soil_moisture;
};
}